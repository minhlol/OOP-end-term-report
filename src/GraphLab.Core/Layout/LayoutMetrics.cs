using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Bộ chấm điểm chất lượng hình vẽ — hai thước đo cổ điển của lý thuyết graph drawing:
/// <b>số giao cắt</b> (crossing number) và <b>độ dài cạnh trung bình</b>. Cả hai chỉ đọc
/// <see cref="LayoutResult"/> và <see cref="Graph"/>, nên kiểm thử và so sánh bố trí bằng
/// số thuần, không cần dựng giao diện.
/// <para>
/// Dùng chung cho kiểm thử và cho bảng đo trong báo cáo: bộ chấm là nguồn sự thật duy nhất,
/// báo cáo không chép lại công thức.
/// </para>
/// </summary>
public static class LayoutMetrics
{
    /// <summary>Số cặp cạnh cắt nhau (không tính hai cạnh chung đầu mút, không tính chạm biên).</summary>
    public static int CrossingCount(Graph graph, LayoutResult layout)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(layout);

        var edges = graph.Edges.ToArray();
        var count = 0;

        for (var i = 0; i < edges.Length; i++)
        {
            for (var j = i + 1; j < edges.Length; j++)
            {
                if (string.Equals(edges[i].From.Id, edges[j].From.Id, StringComparison.Ordinal)
                    || string.Equals(edges[i].From.Id, edges[j].To.Id, StringComparison.Ordinal)
                    || string.Equals(edges[i].To.Id, edges[j].From.Id, StringComparison.Ordinal)
                    || string.Equals(edges[i].To.Id, edges[j].To.Id, StringComparison.Ordinal))
                {
                    continue;
                }

                var (a1, a2) = (layout.PositionOf(edges[i].From.Id), layout.PositionOf(edges[i].To.Id));
                var (b1, b2) = (layout.PositionOf(edges[j].From.Id), layout.PositionOf(edges[j].To.Id));

                if (SegmentsCross(a1, a2, b1, b2))
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>Độ dài cạnh trung bình trong hệ toạ độ world; đồ thị không có cạnh trả 0.</summary>
    public static double MeanEdgeLength(Graph graph, LayoutResult layout)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(layout);

        if (graph.EdgeCount == 0)
        {
            return 0;
        }

        return graph.Edges.Average(edge => Distance(layout, edge.From.Id, edge.To.Id));
    }

    /// <summary>Khoảng cách giữa hai đỉnh trong bố trí.</summary>
    public static double Distance(LayoutResult layout, string from, string to)
    {
        var (a, b) = (layout.PositionOf(from), layout.PositionOf(to));
        return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }

    /// <summary>Khoảng cách nhỏ nhất giữa hai đỉnh — dùng để kiểm điều kiện không chồng lấn.</summary>
    public static double MinimumVertexDistance(LayoutResult layout)
    {
        ArgumentNullException.ThrowIfNull(layout);

        var points = layout.Positions.Values.ToArray();
        var min = double.MaxValue;

        for (var i = 0; i < points.Length; i++)
        {
            for (var j = i + 1; j < points.Length; j++)
            {
                var dx = points[i].X - points[j].X;
                var dy = points[i].Y - points[j].Y;
                min = Math.Min(min, Math.Sqrt((dx * dx) + (dy * dy)));
            }
        }

        return points.Length < 2 ? 0 : min;
    }

    /// <summary>
    /// Hai đoạn thẳng cắt nhau tại một điểm nằm <em>trong</em> cả hai đoạn; dùng phép định
    /// hướng (cross product) nên không cần tính giao điểm.
    /// </summary>
    private static bool SegmentsCross(
        (double X, double Y) p1,
        (double X, double Y) p2,
        (double X, double Y) p3,
        (double X, double Y) p4)
    {
        static double Cross((double X, double Y) o, (double X, double Y) a, (double X, double Y) b) =>
            ((a.X - o.X) * (b.Y - o.Y)) - ((a.Y - o.Y) * (b.X - o.X));

        var d1 = Cross(p3, p4, p1);
        var d2 = Cross(p3, p4, p2);
        var d3 = Cross(p1, p2, p3);
        var d4 = Cross(p1, p2, p4);

        return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0))
            && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
    }
}
