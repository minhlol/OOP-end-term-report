using System;
using GraphLab.Core.Model;
using GraphLab.Core.Util;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// A*: cùng khung với Dijkstra, chỉ đổi khoá ưu tiên thành <c>f = g + h</c> và kiểm điều
/// kiện heuristic trước khi chạy (BR7).
/// <para>
/// BR7 là <b>từ chối</b>, không phải phương án dự phòng: nếu hình học không thoả, thuật
/// toán ném ngoại lệ trước khi ghi bước nào. Không có đường nào để một lần chạy vừa được
/// báo là "A* với Euclid" vừa thực chất chạy bằng heuristic 0 — điều đó sẽ khiến kết luận
/// "A* cắt được đỉnh" thành sai.
/// </para>
/// </summary>
public sealed class AStarAlgorithm : ShortestPathAlgorithmBase
{
    private readonly IHeuristic _heuristic;

    public AStarAlgorithm(IHeuristic heuristic)
    {
        _heuristic = heuristic ?? throw new ArgumentNullException(nameof(heuristic));
    }

    public override AlgorithmKind Kind => AlgorithmKind.AStar;

    public override string DisplayName => $"A* (heuristic: {_heuristic.Id})";

    protected override void Prepare(Graph graph, AlgorithmParameters parameters) => _heuristic.ValidateFor(graph);

    protected override double Priority(DistanceLabel label, Vertex target) =>
        label.G + _heuristic.Estimate(label.Vertex, target);

    /// <summary>
    /// A* hiển thị đủ bộ ba <c>g</c>, <c>h</c>, <c>f</c>: người học phải thấy được vì sao
    /// đỉnh này được chốt trước đỉnh kia, và <c>f</c> mới là khoá ưu tiên thật.
    /// </summary>
    protected override string LabelFor(DistanceLabel label, Vertex target)
    {
        var heuristic = _heuristic.Estimate(label.Vertex, target);
        return $"g{Fmt.Short(label.G)} h{Fmt.Short(heuristic)} f{Fmt.Short(label.G + heuristic)}";
    }
}
