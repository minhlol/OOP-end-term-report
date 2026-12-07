namespace GraphLab.Core.Steps;

/// <summary>Đổi trạng thái hiển thị của một đỉnh (nhãn, tô sáng, đã chốt).</summary>
public sealed class VertexStateStep : IGraphStep
{
    private readonly VisualizationState _state;
    private readonly string _vertexId;
    private readonly VertexVisualState _before;
    private readonly VertexVisualState _after;

    public VertexStateStep(
        VisualizationState state,
        string vertexId,
        VertexVisualState before,
        VertexVisualState after)
    {
        _state = state;
        _vertexId = vertexId;
        _before = before;
        _after = after;
        Description = $"Đỉnh {vertexId}: {before.Label ?? "-"} → {after.Label ?? "-"}";
    }

    public string Description { get; }

    public void Apply() => _state.SetVertex(_vertexId, _after);

    public void Undo() => _state.SetVertex(_vertexId, _before);
}
