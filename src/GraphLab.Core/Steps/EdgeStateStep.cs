namespace GraphLab.Core.Steps;

/// <summary>Đổi trạng thái hiển thị của một cạnh (nhãn luồng/sức chứa, tô sáng).</summary>
public sealed class EdgeStateStep : IGraphStep
{
    private readonly VisualizationState _state;
    private readonly string _edgeId;
    private readonly EdgeVisualState _before;
    private readonly EdgeVisualState _after;

    public EdgeStateStep(
        VisualizationState state,
        string edgeId,
        EdgeVisualState before,
        EdgeVisualState after)
    {
        _state = state;
        _edgeId = edgeId;
        _before = before;
        _after = after;
        Description = $"Cạnh {edgeId}: {before.Label ?? "-"} → {after.Label ?? "-"}";
    }

    public string Description { get; }

    public void Apply() => _state.SetEdge(_edgeId, _after);

    public void Undo() => _state.SetEdge(_edgeId, _before);
}
