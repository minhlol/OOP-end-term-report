using System;
using System.Collections.Generic;
using System.Linq;

namespace GraphLab.Core.Model;

/// <summary>Đường đi: dãy đỉnh kèm tổng chi phí. Bất biến sau khi tạo.</summary>
public sealed class GraphPath
{
    private readonly IReadOnlyList<Vertex> _vertices;

    public GraphPath(IEnumerable<Vertex> vertices, double totalCost)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        _vertices = vertices.ToArray();
        TotalCost = totalCost;
    }

    public static GraphPath Empty { get; } = new(Array.Empty<Vertex>(), double.PositiveInfinity);

    public IReadOnlyList<Vertex> Vertices => _vertices;

    public double TotalCost { get; }

    public bool IsEmpty => _vertices.Count == 0;

    public override string ToString() =>
        IsEmpty ? "(không có đường)" : $"{string.Join(" → ", _vertices.Select(v => v.Id))} = {TotalCost}";
}
