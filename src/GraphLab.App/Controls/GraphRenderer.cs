using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using GraphLab.Core.Layout;
using GraphLab.Core.Model;
using GraphLab.Core.Rendering;
using GraphLab.Core.Steps;
using GraphLab.Core.Util;

namespace GraphLab.App.Controls;

/// <summary>
/// Vẽ đồ thị ra <see cref="DrawingContext"/>. Không giữ trạng thái, không đọc tệp, không chạy
/// thuật toán: đầu vào chỉ là đồ thị, bố trí, ảnh chụp timeline và hệ toạ độ. Thứ tự vẽ được
/// cố định là <b>cạnh → cung thặng dư → đường kết quả → đỉnh → nhãn cạnh → nhãn đỉnh</b>, nên
/// nhãn luôn nằm trên cùng và không bị nét cạnh cắt qua.
/// </summary>
internal sealed class GraphRenderer
{
    public const double VertexRadius = 17;

    private const double EdgeLabelFontSize = 10.5;
    private const double AnnotationFontSize = 9.5;
    private const double VertexFontSize = 12.5;
    private const double ArrowLength = 10;
    private const double ArrowHalfWidth = 5;
    private const double EdgeLabelOffset = 6;
    private const double LabelGap = 2;
    private const double ChipPadX = 3.5;
    private const double ChipPadY = 1.5;
    private const double Epsilon = 1e-9;

    private static readonly Typeface Face = Typeface.Default;

    // Bảng màu theo hướng tối giản của các ví dụ tham chiếu (Graphviz gallery, D3 force
    // gallery): đỉnh tô mềm với viền mảnh một nét, cạnh xám nhạt, nhãn trọng số là chữ
    // màu trung tính trên nền trắng mờ không viền — không dùng viền đen dày hay khung nhãn
    // nặng, vì chúng lấn át chính đồ thị.
    private static readonly IBrush VertexFill = new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));
    private static readonly IBrush SettledFill = new SolidColorBrush(Color.FromRgb(0xDC, 0xFC, 0xE7));
    private static readonly IBrush ActiveFill = new SolidColorBrush(Color.FromRgb(0xFE, 0xF0, 0x8A));
    private static readonly IBrush PathFill = new SolidColorBrush(Color.FromRgb(0xDB, 0xEA, 0xFE));
    private static readonly IBrush VertexStroke = new SolidColorBrush(Color.FromRgb(0x64, 0x74, 0x8B));
    private static readonly IBrush SettledStroke = new SolidColorBrush(Color.FromRgb(0x15, 0x80, 0x3D));
    private static readonly IBrush ActiveStroke = new SolidColorBrush(Color.FromRgb(0xA1, 0x62, 0x07));
    private static readonly IBrush PathStroke = new SolidColorBrush(Color.FromRgb(0x25, 0x63, 0xEB));
    private static readonly IBrush EdgeBrush = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
    private static readonly IBrush HotEdgeBrush = new SolidColorBrush(Color.FromRgb(0xDC, 0x26, 0x26));
    // Chữ đỏ trên nền trắng phải đậm hơn nét vẽ: #E53935 chỉ đạt 4,23:1, dưới ngưỡng 4,5:1.
    private static readonly IBrush HotEdgeInk = new SolidColorBrush(Color.FromRgb(0xB9, 0x1C, 0x1C));
    private static readonly IBrush ResidualBrush = new SolidColorBrush(Color.FromRgb(0x6A, 0x1B, 0x9A));
    private static readonly IBrush TextBrush = new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A));
    private static readonly IBrush LabelInk = new SolidColorBrush(Color.FromRgb(0x47, 0x55, 0x69));
    private static readonly IBrush VertexInk = new SolidColorBrush(Color.FromRgb(0x1D, 0x4E, 0xD8));
    private static readonly IBrush LabelBackdrop = new SolidColorBrush(Color.FromArgb(0xEB, 0xFF, 0xFF, 0xFF));
    private static readonly IBrush HaloBrush = new SolidColorBrush(Color.FromArgb(0x99, 0x60, 0xA5, 0xFA));

    private static readonly Pen HaloPen = new(HaloBrush, 6, new DashStyle(new double[] { 3, 2 }, 0));

    public void Draw(
        DrawingContext context,
        Graph graph,
        LayoutResult layout,
        TimelineSnapshot snapshot,
        ViewportTransform view,
        double width,
        double height,
        double pulse)
    {
        context.FillRectangle(Brushes.White, new Rect(0, 0, width, height));

        if (graph.Vertices.Count == 0)
        {
            DrawText(context, "Chưa nạp đồ thị — dùng Tệp → Mở (Ctrl+O).", new Point(20, 20), 14, LabelInk);
            return;
        }

        var centers = ScreenCenters(graph, layout, view, width, height);
        var curves = EdgeCurveBuilder.Build(graph, v => centers[v.Id], VertexRadius);

        var occupied = new List<LabelBox>(graph.Vertices.Count * 2);
        foreach (var center in centers.Values)
        {
            occupied.Add(new LabelBox(
                center.X - VertexRadius - LabelGap,
                center.Y - VertexRadius - LabelGap,
                (2 * VertexRadius) + (2 * LabelGap),
                (2 * VertexRadius) + (2 * LabelGap)));
        }

        DrawEdges(context, graph, snapshot, curves, pulse);
        DrawResidualArcs(context, graph, snapshot, curves, occupied);
        DrawHighlightedPath(context, graph, snapshot, curves);

        var vertexLabels = new List<(Vector2 Center, string Id, string Text)>(graph.Vertices.Count);
        foreach (var vertex in graph.Vertices)
        {
            vertexLabels.Add((centers[vertex.Id], vertex.Id, vertex.Label));
            DrawVertex(context, vertex, snapshot, centers[vertex.Id]);
        }

        DrawEdgeLabels(context, graph, snapshot, curves, occupied);
        DrawVertexLabels(context, vertexLabels, snapshot, occupied);
    }

    private static Dictionary<string, Vector2> ScreenCenters(
        Graph graph,
        LayoutResult layout,
        ViewportTransform view,
        double width,
        double height)
    {
        var centers = new Dictionary<string, Vector2>(graph.Vertices.Count, StringComparer.Ordinal);
        foreach (var vertex in graph.Vertices)
        {
            var (nx, ny) = layout.PositionOf(vertex.Id);
            centers[vertex.Id] = view.ToScreen(nx, ny, width, height);
        }

        return centers;
    }

    private static void DrawEdges(
        DrawingContext context,
        Graph graph,
        TimelineSnapshot snapshot,
        IReadOnlyDictionary<string, EdgeCurve> curves,
        double pulse)
    {
        foreach (var edge in graph.Edges)
        {
            if (!curves.TryGetValue(edge.Id, out var curve))
            {
                continue;
            }

            var state = StateOf(snapshot, edge.Id);
            var brush = state.IsHighlighted ? HotEdgeBrush : EdgeBrush;
            var pen = new Pen(brush, state.IsHighlighted ? 2.4 : 1.3);

            DrawCurve(context, curve, pen);

            if (state.IsHighlighted && pulse > 0)
            {
                // Nhịp sáng ngắn sau mỗi bước: cạnh vừa được nới/đẩy luồng được chú ý mà
                // không cần đọc chữ, và tắt dần để không gây nhiễu ở bước sau.
                var glow = new Pen(
                    new SolidColorBrush(Color.FromArgb((byte)(120 * Math.Clamp(pulse, 0, 1)), 0xDC, 0x26, 0x26)),
                    7);
                DrawCurve(context, curve, glow);
                DrawCurve(context, curve, pen);
            }

            if (graph.IsDirected)
            {
                DrawArrowHead(context, curve.End, curve.TangentAt(1), brush);
            }
        }
    }

    private static void DrawResidualArcs(
        DrawingContext context,
        Graph graph,
        TimelineSnapshot snapshot,
        IReadOnlyDictionary<string, EdgeCurve> curves,
        IList<LabelBox> occupied)
    {
        var pen = new Pen(ResidualBrush, 1.4, new DashStyle(new double[] { 3, 2 }, 0));

        foreach (var edge in graph.Edges)
        {
            var state = StateOf(snapshot, edge.Id);
            if (state.ReverseResidual is not { } reverseResidual || reverseResidual <= Epsilon)
            {
                continue;
            }

            if (!curves.TryGetValue(edge.Id, out var curve))
            {
                continue;
            }

            // Cung ngược chỉ cần một mũi tên ngắn nằm cạnh cạnh gốc: vẽ cả một cung thứ hai
            // cho mọi cạnh sẽ làm rối hình, trong khi thông tin cần thấy chỉ là "còn huỷ được
            // luồng theo chiều này". Đặt nó ở phía ĐỐI DIỆN nhãn trọng số để không bị hộp nhãn che.
            var normal = curve.TangentAt(0.5).Perpendicular;
            var basePoint = curve.PointAt(0.5) - (normal * (EdgeLabelOffset + 12));
            var direction = curve.TangentAt(0.5) * -1;
            var tail = basePoint - (direction * 13);
            var tip = basePoint + (direction * 13);

            context.DrawLine(pen, ToPoint(tail), ToPoint(tip));
            DrawArrowHead(context, tip, direction, ResidualBrush);

            if (!state.IsHighlighted)
            {
                continue;
            }

            var text = $"dư {Fmt.Number(reverseResidual)}";
            var size = ChipSize(text, AnnotationFontSize);
            var anchor = tip + (direction * (size.Width / 2 + 8));
            LabelLayout.Place(new[] { anchor }, size.Width, size.Height, occupied);
            DrawChip(context, text, anchor, AnnotationFontSize, ResidualBrush, occupied[^1]);
        }
    }

    private static void DrawHighlightedPath(
        DrawingContext context,
        Graph graph,
        TimelineSnapshot snapshot,
        IReadOnlyDictionary<string, EdgeCurve> curves)
    {
        if (snapshot.HighlightedPath.Count < 2)
        {
            return;
        }

        for (var i = 0; i < snapshot.HighlightedPath.Count - 1; i++)
        {
            var from = snapshot.HighlightedPath[i];
            var to = snapshot.HighlightedPath[i + 1];

            foreach (var edge in graph.Edges)
            {
                var matches = (edge.From.Id == from && edge.To.Id == to)
                           || (!graph.IsDirected && edge.From.Id == to && edge.To.Id == from);

                if (matches && curves.TryGetValue(edge.Id, out var curve))
                {
                    DrawCurve(context, curve, HaloPen);
                    break;
                }
            }
        }
    }

    private static void DrawVertex(DrawingContext context, Vertex vertex, TimelineSnapshot snapshot, Vector2 center)
    {
        var state = snapshot.Vertices.TryGetValue(vertex.Id, out var s) ? s : new VertexVisualState();
        var onPath = snapshot.HighlightedPath.Contains(vertex.Id);

        var fill = onPath ? PathFill : state.IsSettled ? SettledFill : state.IsHighlighted ? ActiveFill : VertexFill;
        var stroke = onPath ? PathStroke : state.IsSettled ? SettledStroke : state.IsHighlighted ? ActiveStroke : VertexStroke;
        var thickness = onPath ? 2.2 : state.IsSettled || state.IsHighlighted ? 1.8 : 1.3;

        context.DrawEllipse(fill, new Pen(stroke, thickness), ToPoint(center), VertexRadius, VertexRadius);

        if (state.IsSettled && !onPath)
        {
            // Vòng trong mảnh cùng màu với viền: phân biệt "đã chốt" bằng hình dạng, không chỉ
            // bằng màu, nhưng không dùng nét đen dày như trước để khỏi lấn át đồ thị.
            context.DrawEllipse(null, new Pen(stroke, 0.9), ToPoint(center), VertexRadius - 4, VertexRadius - 4);
        }
    }

    private static void DrawEdgeLabels(
        DrawingContext context,
        Graph graph,
        TimelineSnapshot snapshot,
        IReadOnlyDictionary<string, EdgeCurve> curves,
        IList<LabelBox> occupied)
    {
        foreach (var edge in graph.Edges)
        {
            if (!curves.TryGetValue(edge.Id, out var curve))
            {
                continue;
            }

            var state = StateOf(snapshot, edge.Id);
            var text = string.IsNullOrEmpty(state.Label) ? DefaultEdgeLabel(edge) : state.Label!;
            var size = ChipSize(text, EdgeLabelFontSize);

            var candidates = curve.LabelAnchors()
                .Select(anchor => anchor.Point + (anchor.Normal * (size.Height / 2 + 6)))
                .ToArray();

            var chosen = LabelLayout.TryPlace(candidates, size.Width, size.Height, occupied);
            if (chosen < 0)
            {
                // Hết chỗ cho nhãn trọng số ở mức phóng hiện tại: bỏ nhãn thay vì đè chồng.
                // Phóng to làm các ứng viên xa nhau ra nên nhãn xuất hiện lại.
                continue;
            }

            var ink = state.IsHighlighted ? HotEdgeInk : LabelInk;
            DrawChip(context, text, candidates[chosen], EdgeLabelFontSize, ink, occupied[^1]);

            if (state.Annotations is { Count: > 0 } notes)
            {
                var noteAnchor = new Vector2(candidates[chosen].X, occupied[^1].Bottom + 9);
                var note = string.Join("  ", notes);
                var noteSize = ChipSize(note, AnnotationFontSize);
                var noteChosen = LabelLayout.TryPlace(new[] { noteAnchor }, noteSize.Width, noteSize.Height, occupied);
                if (noteChosen >= 0)
                {
                    DrawChip(context, note, noteAnchor, AnnotationFontSize, HotEdgeInk, occupied[^1]);
                }
            }
        }
    }

    private static void DrawVertexLabels(
        DrawingContext context,
        IReadOnlyList<(Vector2 Center, string Id, string Text)> labels,
        TimelineSnapshot snapshot,
        IList<LabelBox> occupied)
    {
        foreach (var (center, id, text) in labels)
        {
            var size = Measure(text, VertexFontSize);
            context.DrawText(
                Format(text, VertexFontSize, TextBrush),
                new Point(center.X - (size.Width / 2), center.Y - (size.Height / 2)));

            var state = snapshot.Vertices.TryGetValue(id, out var s) ? s : null;
            if (string.IsNullOrEmpty(state?.Label))
            {
                continue;
            }

            var chipSize = ChipSize(state!.Label!, AnnotationFontSize);
            var anchor = new Vector2(center.X, center.Y + VertexRadius + (chipSize.Height / 2) + 3);
            LabelLayout.Place(new[] { anchor }, chipSize.Width, chipSize.Height, occupied);
            DrawChip(context, state.Label!, anchor, AnnotationFontSize, VertexInk, occupied[^1]);
        }
    }

    /// <summary>Nhãn mặc định khi thuật toán chưa ghi gì: trọng số, hoặc <c>0/sức chứa</c> với mạng luồng.</summary>
    private static string DefaultEdgeLabel(WeightedEdge edge) => edge is FlowEdge flow
        ? $"0/{Fmt.Number(flow.Capacity)}"
        : Fmt.Number(edge.Weight);

    private static EdgeVisualState StateOf(TimelineSnapshot snapshot, string edgeId) =>
        snapshot.Edges.TryGetValue(edgeId, out var state) ? state : new EdgeVisualState();

    private static void DrawCurve(DrawingContext context, EdgeCurve curve, IPen pen)
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(ToPoint(curve.Start), false);
            ctx.CubicBezierTo(ToPoint(curve.Control1), ToPoint(curve.Control2), ToPoint(curve.End));
            ctx.EndFigure(false);
        }

        context.DrawGeometry(null, pen, geometry);
    }

    private static void DrawArrowHead(DrawingContext context, Vector2 tip, Vector2 direction, IBrush brush)
    {
        var unit = direction.Normalized();
        if (unit.Length < Epsilon)
        {
            return;
        }

        var back = tip - (unit * ArrowLength);
        var side = unit.Perpendicular * ArrowHalfWidth;

        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(ToPoint(tip), true);
            ctx.LineTo(ToPoint(back + side));
            ctx.LineTo(ToPoint(back - side));
            ctx.EndFigure(true);
        }

        context.DrawGeometry(brush, null, geometry);
    }

    private static void DrawChip(
        DrawingContext context,
        string text,
        Vector2 center,
        double fontSize,
        IBrush ink,
        LabelBox box)
    {
        var rect = new Rect(box.X, box.Y, box.Width, box.Height);
        context.DrawRectangle(LabelBackdrop, null, rect, 4, 4);

        var size = Measure(text, fontSize);
        context.DrawText(
            Format(text, fontSize, ink),
            new Point(center.X - (size.Width / 2), center.Y - (size.Height / 2)));
    }

    private static void DrawText(DrawingContext context, string text, Point origin, double size, IBrush brush) =>
        context.DrawText(Format(text, size, brush), origin);

    private static FormattedText Format(string text, double size, IBrush brush) => new(
        text,
        CultureInfo.CurrentCulture,
        FlowDirection.LeftToRight,
        Face,
        size,
        brush);

    private static (double Width, double Height) Measure(string text, double size)
    {
        var formatted = Format(text, size, TextBrush);
        return (formatted.Width, formatted.Height);
    }

    /// <summary>Kích thước hộp chứa nhãn, đã cộng lề để chữ không chạm viền.</summary>
    private static (double Width, double Height) ChipSize(string text, double size)
    {
        var (width, height) = Measure(text, size);
        return (width + (2 * ChipPadX), height + (2 * ChipPadY));
    }

    private static Point ToPoint(Vector2 v) => new(v.X, v.Y);
}
