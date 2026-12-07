using GraphLab.Core.Model;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Hàm ước lượng khoảng cách còn lại (mẫu Strategy). A* chỉ đúng khi heuristic
/// admissible; ở đây nhóm chọn điều kiện mạnh hơn là <em>nhất quán</em>, vì nó bảo đảm
/// không phải mở lại đỉnh đã chốt.
/// </summary>
public interface IHeuristic
{
    string Id { get; }

    string DisplayName { get; }

    double Estimate(Vertex from, Vertex to);

    /// <summary>BR7 — kiểm điều kiện hình học trước khi chạy; ném nếu không thoả.</summary>
    void ValidateFor(Graph graph);
}
