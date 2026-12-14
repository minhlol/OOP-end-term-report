using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Error;

namespace GraphLab.Core.Model;

/// <summary>
/// Đồ thị có hướng hoặc vô hướng. Chỉ nhận <see cref="WeightedEdge"/> vì dự án chỉ nạp
/// đồ thị có trọng số; <see cref="FlowEdge"/> là lớp con nên đồ thị mạng luồng dùng
/// chung kiểu này. Bất biến: id đỉnh duy nhất (BR1), id cạnh duy nhất và hai đầu mút
/// phải tồn tại (BR2).
/// </summary>
public sealed class Graph
{
    private readonly List<Vertex> _vertices = new();
    private readonly List<WeightedEdge> _edges = new();
    private readonly Dictionary<string, Vertex> _verticesById = new(StringComparer.Ordinal);
    private readonly HashSet<string> _edgeIds = new(StringComparer.Ordinal);

    public Graph(string name, bool isDirected)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "graph" : name;
        IsDirected = isDirected;
    }

    public string Name { get; }

    public bool IsDirected { get; }

    public IReadOnlyList<Vertex> Vertices => _vertices;

    public IReadOnlyList<WeightedEdge> Edges => _edges;

    public int VertexCount => _vertices.Count;

    public int EdgeCount => _edges.Count;

    public Vertex AddVertex(string id, string? label = null, double? algorithmicX = null, double? algorithmicY = null)
    {
        if (_verticesById.ContainsKey(id))
        {
            throw new ValidationException($"BR1: đỉnh '{id}' đã tồn tại trong đồ thị.");
        }

        var vertex = new Vertex(id, label, algorithmicX, algorithmicY);
        _vertices.Add(vertex);
        _verticesById.Add(id, vertex);
        return vertex;
    }

    /// <summary>
    /// Sinh id cạnh không trùng cho một cặp đầu mút: <c>"A-&gt;B"</c>, rồi <c>"A-&gt;B#2"</c>,
    /// <c>"A-&gt;B#3"</c>… Nhờ vậy <b>cạnh song song</b> (nhiều cạnh cùng hai đầu mút với
    /// trọng số khác nhau) biểu diễn được mà vẫn giữ bất biến id duy nhất của BR2.
    /// Đặt ở đây vì chỉ <see cref="Graph"/> biết tập id đang dùng.
    /// </summary>
    public string NextEdgeId(string fromId, string toId)
    {
        var baseId = $"{fromId}->{toId}";
        if (!_edgeIds.Contains(baseId))
        {
            return baseId;
        }

        for (var n = 2; ; n++)
        {
            var candidate = $"{baseId}#{n}";
            if (!_edgeIds.Contains(candidate))
            {
                return candidate;
            }
        }
    }

    public void AddEdge(WeightedEdge edge)
    {
        ArgumentNullException.ThrowIfNull(edge);

        if (!_edgeIds.Add(edge.Id))
        {
            throw new ValidationException($"BR2: cạnh '{edge.Id}' đã tồn tại trong đồ thị.");
        }

        if (!_verticesById.TryGetValue(edge.From.Id, out var from) ||
            !_verticesById.TryGetValue(edge.To.Id, out var to) ||
            !ReferenceEquals(from, edge.From) ||
            !ReferenceEquals(to, edge.To))
        {
            _edgeIds.Remove(edge.Id);
            throw new ValidationException(
                $"BR2: cạnh '{edge.Id}' trỏ tới đỉnh không thuộc đồ thị " +
                $"({edge.From.Id}->{edge.To.Id}).");
        }

        _edges.Add(edge);
    }

    /// <summary>
    /// Các cạnh kề một đỉnh, kèm đỉnh phía bên kia. Với đồ thị vô hướng, cạnh được
    /// coi là đi được theo cả hai chiều dù chỉ lưu một bản ghi.
    /// </summary>
    public IEnumerable<(WeightedEdge Edge, Vertex Next)> Neighbours(Vertex vertex)
    {
        foreach (var edge in _edges)
        {
            if (ReferenceEquals(edge.From, vertex))
            {
                yield return (edge, edge.To);
            }
            else if (!IsDirected && ReferenceEquals(edge.To, vertex))
            {
                yield return (edge, edge.From);
            }
        }
    }

    public Vertex GetVertex(string id) =>
        _verticesById.TryGetValue(id, out var vertex)
            ? vertex
            : throw new ValidationException($"Đỉnh '{id}' không có trong đồ thị.");

    public bool TryGetVertex(string id, out Vertex vertex)
    {
        var found = _verticesById.TryGetValue(id, out var value);
        vertex = value!;
        return found;
    }

    /// <summary>BR1: đồ thị phải có ít nhất một đỉnh trước khi chạy thuật toán.</summary>
    public void Validate()
    {
        if (_vertices.Count == 0)
        {
            throw new ValidationException("BR1: đồ thị phải có ít nhất một đỉnh.");
        }
    }

    public override string ToString() =>
        $"{Name} ({(IsDirected ? "có hướng" : "vô hướng")}): {VertexCount} đỉnh, {EdgeCount} cạnh";
}
