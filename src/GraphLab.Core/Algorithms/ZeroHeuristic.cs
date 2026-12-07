using GraphLab.Core.Model;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Heuristic bằng 0 — hợp lệ với mọi đồ thị có trọng số không âm. Khi dùng nó,
/// A* suy biến thành Dijkstra; đây là phương án dự phòng khi điều kiện của
/// <see cref="EuclideanHeuristic"/> không thoả.
/// </summary>
public sealed class ZeroHeuristic : IHeuristic
{
    public string Id => "zero";

    public string DisplayName => "Zero (A* ≡ Dijkstra)";

    public double Estimate(Vertex from, Vertex to) => 0;

    public void ValidateFor(Graph graph)
    {
        // Không có điều kiện nào: h ≡ 0 luôn admissible và nhất quán.
    }
}
