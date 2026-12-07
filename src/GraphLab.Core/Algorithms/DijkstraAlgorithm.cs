using GraphLab.Core.Model;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Dijkstra: dùng nguyên khung của <see cref="ShortestPathAlgorithmBase"/> với khoá ưu
/// tiên là <c>g</c>. Không có điều kiện tiên quyết riêng ngoài BR3 (trọng số không âm)
/// đã được bảo đảm bởi <see cref="WeightedEdge"/>.
/// </summary>
public sealed class DijkstraAlgorithm : ShortestPathAlgorithmBase
{
    public override AlgorithmKind Kind => AlgorithmKind.Dijkstra;

    public override string DisplayName => "Dijkstra";
}
