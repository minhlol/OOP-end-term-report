namespace GraphLab.Core.Steps;

/// <summary>
/// Đổi một số đo tổng hợp hiển thị ở panel kết quả (ví dụ tổng luồng, số đỉnh đã chốt).
/// Không đụng tới đỉnh hay cạnh, nên hoàn tác chỉ là ghi lại giá trị cũ.
/// </summary>
public sealed class MetricUpdateStep : IGraphStep
{
    private readonly VisualizationState _state;
    private readonly string _name;
    private readonly double? _before;
    private readonly double? _after;

    public MetricUpdateStep(VisualizationState state, string name, double? before, double? after)
    {
        _state = state;
        _name = name;
        _before = before;
        _after = after;
        Description = $"{name}: {before?.ToString() ?? "-"} → {after?.ToString() ?? "-"}";
    }

    public string Description { get; }

    public void Apply() => _state.SetMetric(_name, _after);

    public void Undo() => _state.SetMetric(_name, _before);
}
