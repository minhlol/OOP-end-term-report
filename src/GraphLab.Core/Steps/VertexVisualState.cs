namespace GraphLab.Core.Steps;

/// <summary>
/// Trạng thái hiển thị của một đỉnh. Là bản ghi bất biến để <c>before</c> và
/// <c>after</c> so sánh được bằng giá trị (hợp đồng hoàn tác, BR10).
/// </summary>
public sealed record VertexVisualState(string? Label = null, bool IsHighlighted = false, bool IsSettled = false);
