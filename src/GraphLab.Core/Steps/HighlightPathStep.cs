using System;
using System.Collections.Generic;
using System.Linq;

namespace GraphLab.Core.Steps;

/// <summary>Đổi tập đỉnh đang được tô sáng làm đường đi kết quả.</summary>
public sealed class HighlightPathStep : IGraphStep
{
    private readonly VisualizationState _state;
    private readonly string[] _before;
    private readonly string[] _after;

    public HighlightPathStep(VisualizationState state, IEnumerable<string> before, IEnumerable<string> after)
    {
        _state = state;
        _before = before.ToArray();
        _after = after.ToArray();
        Description = $"Tô sáng đường: {_before.Length} → {_after.Length} đỉnh";
    }

    public string Description { get; }

    public void Apply() => _state.SetHighlightedPath(_after);

    public void Undo() => _state.SetHighlightedPath(_before);
}
