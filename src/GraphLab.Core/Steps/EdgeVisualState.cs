using System.Collections.Generic;

namespace GraphLab.Core.Steps;

/// <summary>
/// Trạng thái hiển thị của một cạnh. Tách khỏi thuộc tính thật của cạnh trong model: cùng
/// một cạnh hiện <c>4</c> khi chạy Dijkstra và <c>3/10</c> khi chạy Ford–Fulkerson, vì nhãn
/// là <em>cách hiển thị</em> còn trọng số/sức chứa là <em>dữ liệu</em>.
/// </summary>
/// <param name="Label">Nhãn chính, vẽ trong hộp riêng ở giữa cạnh.</param>
/// <param name="IsHighlighted">Cạnh thuộc đường/bước đang được chú ý.</param>
/// <param name="ReverseResidual">
/// Sức chứa dư của <b>cung ngược</b>, đúng bằng luồng hiện tại của cạnh. Dương nghĩa là còn
/// huỷ được luồng; bộ vẽ dùng nó để hiện mũi tên ngược nét đứt. Không dùng sức chứa dư xuôi
/// (<c>capacity − flow</c>) vì đó là khả năng đẩy tiếp, không phải khả năng huỷ.
/// </param>
/// <param name="Annotations">Chú thích phụ xếp dưới nhãn chính (ví dụ lượng vừa đẩy).</param>
public sealed record EdgeVisualState(
    string? Label = null,
    bool IsHighlighted = false,
    double? ReverseResidual = null,
    IReadOnlyList<string>? Annotations = null);
