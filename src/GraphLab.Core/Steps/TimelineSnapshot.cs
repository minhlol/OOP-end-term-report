using System;
using System.Collections.Generic;
using System.Linq;

namespace GraphLab.Core.Steps;

/// <summary>
/// Ảnh chụp bất biến của timeline tại một thời điểm. Observer nhận nó thay vì nhận
/// thẳng <see cref="VisualizationState"/>, nhờ vậy không view nào sửa được trạng thái
/// của nguồn, và test không cần dựng giao diện.
/// </summary>
public sealed record TimelineSnapshot(
    int CurrentIndex,
    int TotalSteps,
    string Description,
    IReadOnlyList<string> HighlightedPath,
    IReadOnlyDictionary<string, VertexVisualState> Vertices,
    IReadOnlyDictionary<string, EdgeVisualState> Edges,
    IReadOnlyDictionary<string, double> Metrics)
{
    public static TimelineSnapshot Empty { get; } = new(
        0,
        0,
        string.Empty,
        Array.Empty<string>(),
        new Dictionary<string, VertexVisualState>(),
        new Dictionary<string, EdgeVisualState>(),
        new Dictionary<string, double>());

    public bool IsAtEnd => CurrentIndex == TotalSteps;

    public bool IsAtStart => CurrentIndex == 0;
}
