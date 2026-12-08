using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using GraphLab.App.ViewModels;
using GraphLab.Core.Model;
using GraphLab.Core.Steps;
using GraphLab.Core.Util;

namespace GraphLab.App.Controls;

/// <summary>
/// Canvas vẽ đồ thị. Chỉ vẽ: đọc <see cref="Graph"/>, <see cref="Layout"/> và
/// <see cref="Snapshot"/>, không chạy thuật toán, không sửa đồ thị, không giữ timeline.
/// Nhờ vậy thay cách vẽ không đụng nghiệp vụ và ngược lại.
/// </summary>
public sealed class GraphCanvas : Control
{
    public static readonly StyledProperty<GraphViewModel?> ViewModelProperty =
        AvaloniaProperty.Register<GraphCanvas, GraphViewModel?>(nameof(ViewModel));

    private const double CanvasMargin = 32;
    private const double VertexRadius = 17;

    private static readonly IBrush VertexFill = new SolidColorBrush(Color.FromRgb(0xEE, 0xF2, 0xF7));
    private static readonly IBrush SettledFill = new SolidColorBrush(Color.FromRgb(0xC8, 0xE6, 0xC9));
    private static readonly IBrush ActiveFill = new SolidColorBrush(Color.FromRgb(0xFF, 0xF1, 0x76));
    private static readonly IBrush PathFill = new SolidColorBrush(Color.FromRgb(0xBB, 0xDE, 0xFB));
    private static readonly IBrush EdgeBrush = new SolidColorBrush(Color.FromRgb(0x90, 0xA4, 0xAE));
    private static readonly IBrush HotEdgeBrush = new SolidColorBrush(Color.FromRgb(0xE5, 0x39, 0x35));
    private static readonly IBrush TextBrush = Brushes.Black;
    private static readonly IBrush HaloBrush = new SolidColorBrush(Color.FromArgb(0x90, 0x21, 0x96, 0xF3));

    public GraphCanvas()
    {
        ViewModelProperty.Changed.AddClassHandler<GraphCanvas>((canvas, _) => canvas.OnViewModelChanged());
    }

    public GraphViewModel? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    private void OnViewModelChanged()
    {
        if (ViewModel is { } vm)
        {
            vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(GraphViewModel.Snapshot) or nameof(GraphViewModel.Layout)
                    or nameof(GraphViewModel.Graph))
                {
                    InvalidateVisual();
                }
            };
        }

        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        var vm = ViewModel;
        var w = Bounds.Width;
        var h = Bounds.Height;
        if (w <= 0 || h <= 0)
        {
            return;
        }

        context.FillRectangle(Brushes.White, new Rect(0, 0, w, h));
        if (vm is null || vm.Graph.Vertices.Count == 0)
        {
            DrawText(context, "Chưa nạp đồ thị — dùng Tệp → Mở (Ctrl+O).", new Point(20, 20), 14, Brushes.Gray);
            return;
        }

        var snapshot = vm.Snapshot;
        var points = new Dictionary<string, Point>(StringComparer.Ordinal);
        foreach (var vertex in vm.Graph.Vertices)
        {
            var (nx, ny) = vm.Layout.PositionOf(vertex.Id);
            points[vertex.Id] = new Point(
                CanvasMargin + (nx * (w - (2 * CanvasMargin))),
                CanvasMargin + (ny * (h - (2 * CanvasMargin))));
        }

        DrawEdges(context, vm.Graph, snapshot, points);
        DrawHighlightedPath(context, snapshot, points);
        DrawVertices(context, vm.Graph, snapshot, points);
    }

    private static void DrawEdges(
        DrawingContext context,
        Graph graph,
        TimelineSnapshot snapshot,
        IReadOnlyDictionary<string, Point> points)
    {
        foreach (var edge in graph.Edges)
        {
            if (!points.TryGetValue(edge.From.Id, out var a) || !points.TryGetValue(edge.To.Id, out var b))
            {
                continue;
            }

            var state = snapshot.Edges.TryGetValue(edge.Id, out var s) ? s : new EdgeVisualState();
            var brush = state.IsHighlighted ? HotEdgeBrush : EdgeBrush;
            var pen = new Pen(brush, state.IsHighlighted ? 3 : 1.5);
            context.DrawLine(pen, a, b);

            if (graph.IsDirected)
            {
                var arrow = b - a;
                var length = Math.Max(Math.Sqrt((arrow.X * arrow.X) + (arrow.Y * arrow.Y)), 1e-6);
                var unit = new Point(arrow.X / length, arrow.Y / length);
                var tip = b - (unit * VertexRadius);
                var left = new Point(tip.X - (unit.X * 10) + (unit.Y * 5), tip.Y - (unit.Y * 10) - (unit.X * 5));
                var right = new Point(tip.X - (unit.X * 10) - (unit.Y * 5), tip.Y - (unit.Y * 10) + (unit.X * 5));
                context.DrawLine(pen, tip, left);
                context.DrawLine(pen, tip, right);
            }

            var label = !string.IsNullOrEmpty(state.Label)
                ? state.Label!
                : Fmt.Number(edge.Weight);

            if (!string.IsNullOrEmpty(label))
            {
                var midpoint = new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2);
                DrawText(context, label, new Point(midpoint.X + 4, midpoint.Y - 16), 11, brush);
            }
        }
    }

    private static void DrawHighlightedPath(
        DrawingContext context,
        TimelineSnapshot snapshot,
        IReadOnlyDictionary<string, Point> points)
    {
        if (snapshot.HighlightedPath.Count < 2)
        {
            return;
        }

        var pen = new Pen(HaloBrush, 7, new DashStyle(new double[] { 3, 2 }, 0));
        for (var i = 0; i < snapshot.HighlightedPath.Count - 1; i++)
        {
            if (points.TryGetValue(snapshot.HighlightedPath[i], out var a) &&
                points.TryGetValue(snapshot.HighlightedPath[i + 1], out var b))
            {
                context.DrawLine(pen, a, b);
            }
        }
    }

    private static void DrawVertices(
        DrawingContext context,
        Graph graph,
        TimelineSnapshot snapshot,
        IReadOnlyDictionary<string, Point> points)
    {
        foreach (var vertex in graph.Vertices)
        {
            var center = points[vertex.Id];
            var state = snapshot.Vertices.TryGetValue(vertex.Id, out var s) ? s : new VertexVisualState();

            var fill = state.IsSettled ? SettledFill : state.IsHighlighted ? ActiveFill : VertexFill;
            if (snapshot.HighlightedPath.Contains(vertex.Id))
            {
                fill = PathFill;
            }

            context.DrawEllipse(fill, new Pen(Brushes.Black, 1.2), center, VertexRadius, VertexRadius);
            DrawText(context, vertex.Label, new Point(center.X - 5, center.Y - 8), 12, TextBrush);

            if (!string.IsNullOrEmpty(state.Label))
            {
                DrawText(context, state.Label!, new Point(center.X - 6, center.Y + VertexRadius + 2), 11, Brushes.DarkSlateBlue);
            }
        }
    }

    private static void DrawText(DrawingContext context, string text, Point origin, double size, IBrush brush)
    {
        var formatted = new FormattedText(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            size,
            brush);
        context.DrawText(formatted, origin);
    }
}
