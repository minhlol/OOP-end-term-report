namespace GraphLab.Core.Steps;

/// <summary>Trạng thái hiển thị của một cạnh: nhãn (luồng/sức chứa) và cờ tô sáng.</summary>
public sealed record EdgeVisualState(string? Label = null, bool IsHighlighted = false);
