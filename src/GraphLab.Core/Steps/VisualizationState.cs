using System;
using System.Collections.Generic;

namespace GraphLab.Core.Steps;

/// <summary>
/// Đối tượng nhận (receiver) của mọi bước: giữ trạng thái hiển thị hiện tại. Chỉ các
/// <see cref="IGraphStep"/> được sửa nó; tầng giao diện chỉ đọc qua
/// <see cref="StepRecorder.Snapshot"/>.
/// </summary>
public sealed class VisualizationState
{
    private readonly Dictionary<string, VertexVisualState> _vertices = new(StringComparer.Ordinal);
    private readonly Dictionary<string, EdgeVisualState> _edges = new(StringComparer.Ordinal);
    private readonly Dictionary<string, double> _metrics = new(StringComparer.Ordinal);
    private string[] _highlightedPath = Array.Empty<string>();

    public VertexVisualState GetVertex(string id) =>
        _vertices.TryGetValue(id, out var state) ? state : new VertexVisualState();

    public void SetVertex(string id, VertexVisualState state) => _vertices[id] = state;

    public EdgeVisualState GetEdge(string id) =>
        _edges.TryGetValue(id, out var state) ? state : new EdgeVisualState();

    public void SetEdge(string id, EdgeVisualState state) => _edges[id] = state;

    public double? GetMetric(string name) =>
        _metrics.TryGetValue(name, out var value) ? value : null;

    public void SetMetric(string name, double? value)
    {
        if (value.HasValue)
        {
            _metrics[name] = value.Value;
        }
        else
        {
            _metrics.Remove(name);
        }
    }

    public IReadOnlyList<string> HighlightedPath => _highlightedPath;

    public void SetHighlightedPath(IEnumerable<string> vertexIds) =>
        _highlightedPath = new List<string>(vertexIds).ToArray();

    public IReadOnlyDictionary<string, VertexVisualState> Vertices => _vertices;

    public IReadOnlyDictionary<string, EdgeVisualState> Edges => _edges;

    public IReadOnlyDictionary<string, double> Metrics => _metrics;

    public void Clear()
    {
        _vertices.Clear();
        _edges.Clear();
        _metrics.Clear();
        _highlightedPath = Array.Empty<string>();
    }
}
