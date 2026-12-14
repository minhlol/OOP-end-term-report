using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Rendering;

/// <summary>
/// Dựng hình học cho mọi cạnh của đồ thị. Ba quy tắc:
/// <list type="bullet">
/// <item>Cạnh duy nhất giữa hai đỉnh: đoạn thẳng, cắt đúng ở biên hai hình tròn.</item>
/// <item>Cạnh song song: chùm cung uốn đối xứng hai phía, mỗi cạnh một độ cong riêng.</item>
/// <item>Cạnh tự thân (from = to): vòng khép kín phía trên đỉnh, mỗi vòng xoay một nhịp.</item>
/// </list>
/// Mọi kích thước ở đây tính bằng <b>pixel màn hình</b>, không phải toạ độ chuẩn hoá: nhờ vậy
/// zoom chỉ đổi vị trí đỉnh còn độ cong và cỡ chữ giữ nguyên.
/// </summary>
public static class EdgeCurveBuilder
{
    public const double DefaultParallelSpacing = 18;
    public const double DefaultSelfLoopSize = 44;

    public static IReadOnlyDictionary<string, EdgeCurve> Build(
        Graph graph,
        Func<Vertex, Vector2> positionOf,
        double vertexRadius,
        double parallelSpacing = DefaultParallelSpacing,
        double selfLoopSize = DefaultSelfLoopSize)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(positionOf);

        var result = new Dictionary<string, EdgeCurve>(StringComparer.Ordinal);
        var bundles = new Dictionary<string, List<WeightedEdge>>(StringComparer.Ordinal);
        var loops = new Dictionary<string, List<WeightedEdge>>(StringComparer.Ordinal);

        foreach (var edge in graph.Edges)
        {
            if (string.Equals(edge.From.Id, edge.To.Id, StringComparison.Ordinal))
            {
                Push(loops, edge.From.Id, edge);
            }
            else
            {
                Push(bundles, BundleKey(graph, edge), edge);
            }
        }

        foreach (var (_, edges) in bundles)
        {
            for (var i = 0; i < edges.Count; i++)
            {
                var curve = BuildStraightOrCurved(
                    edges[i],
                    positionOf(edges[i].From),
                    positionOf(edges[i].To),
                    vertexRadius,
                    Offset(i, edges.Count, parallelSpacing));
                result[curve.EdgeId] = curve;
            }
        }

        foreach (var (_, edges) in loops)
        {
            var center = positionOf(edges[0].From);
            for (var i = 0; i < edges.Count; i++)
            {
                var curve = BuildSelfLoop(edges[i], center, vertexRadius, selfLoopSize + (i * 18), i * 0.22);
                result[curve.EdgeId] = curve;
            }
        }

        return result;
    }

    private static void Push(Dictionary<string, List<WeightedEdge>> groups, string key, WeightedEdge edge)
    {
        if (!groups.TryGetValue(key, out var list))
        {
            list = new List<WeightedEdge>();
            groups[key] = list;
        }

        list.Add(edge);
    }

    /// <summary>
    /// Khoá nhóm: đồ thị có hướng phân biệt A→B với B→A; đồ thị vô hướng thì không, và
    /// hai chiều của cùng một cặp phải nằm chung một chùm để không đè lên nhau.
    /// </summary>
    private static string BundleKey(Graph graph, WeightedEdge edge)
    {
        if (graph.IsDirected)
        {
            return $"{edge.From.Id}>{edge.To.Id}";
        }

        var ids = new[] { edge.From.Id, edge.To.Id };
        Array.Sort(ids, StringComparer.Ordinal);
        return $"{ids[0]}~{ids[1]}";
    }

    /// <summary>Độ lệch của cạnh thứ <paramref name="index"/> trong chùm <paramref name="count"/> cạnh.</summary>
    private static double Offset(int index, int count, double spacing) =>
        (index - ((count - 1) / 2.0)) * spacing;

    private static EdgeCurve BuildStraightOrCurved(
        WeightedEdge edge,
        Vector2 from,
        Vector2 to,
        double vertexRadius,
        double offset)
    {
        var direction = (to - from).Normalized();
        if (direction.Length < 1e-9)
        {
            // Hai đỉnh trùng toạ độ: giữ một đoạn ngắn để không sinh NaN.
            direction = new Vector2(1, 0);
        }

        var start = from + (direction * vertexRadius);
        var end = to - (direction * vertexRadius);

        if (Math.Abs(offset) < 1e-9)
        {
            return new EdgeCurve(
                edge.Id,
                CurveKind.Line,
                start,
                Vector2.Lerp(start, end, 1.0 / 3),
                Vector2.Lerp(start, end, 2.0 / 3),
                end);
        }

        // Cung bậc hai có đỉnh lệch đúng `offset`; nâng thành bậc ba để dùng chung công thức.
        var control = Vector2.Lerp(start, end, 0.5) + (direction.Perpendicular * (offset * 2));

        return new EdgeCurve(
            edge.Id,
            CurveKind.Curved,
            start,
            start + ((control - start) * (2.0 / 3)),
            end + ((control - end) * (2.0 / 3)),
            end);
    }

    private static EdgeCurve BuildSelfLoop(
        WeightedEdge edge,
        Vector2 center,
        double vertexRadius,
        double size,
        double rotation)
    {
        // Hướng "lên" là -Y vì trục y của màn hình hướng xuống.
        var up = new Vector2(0, -1);
        var startDirection = Rotate(up, -0.75 + rotation);
        var endDirection = Rotate(up, 0.75 + rotation);

        var start = center + (startDirection * vertexRadius);
        var end = center + (endDirection * vertexRadius);

        var lift = up * (size * 1.35);
        var spread = new Vector2(Math.Cos(rotation), Math.Sin(rotation));

        return new EdgeCurve(
            edge.Id,
            CurveKind.SelfLoop,
            start,
            start + lift - (spread * (size * 0.85)),
            end + lift + (spread * (size * 0.85)),
            end);
    }

    private static Vector2 Rotate(Vector2 vector, double radians)
    {
        var cos = Math.Cos(radians);
        var sin = Math.Sin(radians);
        return new Vector2(
            (vector.X * cos) - (vector.Y * sin),
            (vector.X * sin) + (vector.Y * cos));
    }
}
