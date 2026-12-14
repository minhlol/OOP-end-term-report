using System;
using System.Linq;
using GraphLab.Core.Error;
using GraphLab.Core.Model;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Khoảng cách Euclid giữa toạ độ <em>thuật toán</em> của hai đỉnh.
/// <para>
/// BR7: chỉ dùng được khi mọi đỉnh có toạ độ và <c>w(u,v) ≥ d(u,v)</c> với mọi cạnh.
/// Khi đó bất đẳng thức tam giác cho <c>h(u) − h(v) ≤ d(u,v) ≤ w(u,v)</c>, tức là
/// <c>h</c> nhất quán, và A* không phải mở lại đỉnh đã chốt.
/// </para>
/// </summary>
public sealed class EuclideanHeuristic : IHeuristic
{
    private const double Epsilon = 1e-9;

    public string Id => "euclid";

    public string DisplayName => "Euclid (cần toạ độ thuật toán)";

    public double Estimate(Vertex from, Vertex to)
    {
        var dx = (from.AlgorithmicX ?? 0) - (to.AlgorithmicX ?? 0);
        var dy = (from.AlgorithmicY ?? 0) - (to.AlgorithmicY ?? 0);
        return Math.Sqrt((dx * dx) + (dy * dy));
    }

    public void ValidateFor(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var missing = graph.Vertices.Where(v => !v.HasAlgorithmicCoordinates).Select(v => v.Id).ToArray();
        if (missing.Length > 0)
        {
            throw new ValidationException(
                "BR7: heuristic Euclid cần toạ độ thuật toán cho mọi đỉnh. Thiếu: " +
                string.Join(", ", missing));
        }

        var violations = graph.Edges
            .Where(e => e.Weight + Epsilon < Estimate(e.From, e.To))
            .Select(e => $"{e.Id} (w={e.Weight} < d={Estimate(e.From, e.To):0.###})")
            .ToArray();

        if (violations.Length > 0)
        {
            // Thông điệp phải đọc được trong thanh trạng thái: nêu số cạnh vi phạm, chỉ liệt kê
            // vài cạnh đầu, và nói luôn cách chạy tiếp — chi tiết đầy đủ thì không ai đọc hết.
            const int Shown = 3;
            var detail = string.Join(", ", violations.Take(Shown));
            var more = violations.Length > Shown ? $", … và {violations.Length - Shown} cạnh khác" : string.Empty;

            throw new ValidationException(
                $"BR7: heuristic Euclid không nhất quán với đồ thị này — {violations.Length} cạnh " +
                $"có w < d ({detail}{more}). Hãy chọn heuristic zero, hoặc mở đồ thị thoả " +
                "w(u,v) ≥ d(u,v) như grid-consistent.");
        }
    }
}
