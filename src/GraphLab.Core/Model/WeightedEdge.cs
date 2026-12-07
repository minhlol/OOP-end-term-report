using System;
using GraphLab.Core.Error;

namespace GraphLab.Core.Model;

/// <summary>
/// Cạnh có trọng số — loại cạnh mà Dijkstra và A* duyệt. Trọng số phải hữu hạn
/// và không âm (BR3); nhờ bất biến này, thuật toán không phải kiểm lại từng cạnh.
/// </summary>
public class WeightedEdge : GraphEdge
{
    public WeightedEdge(string id, Vertex from, Vertex to, double weight)
        : base(id, from, to)
    {
        if (double.IsNaN(weight) || double.IsInfinity(weight))
        {
            throw new ValidationException($"BR3: trọng số của cạnh '{id}' phải hữu hạn (nhận {weight}).");
        }

        if (weight < 0)
        {
            throw new ValidationException($"BR3: trọng số của cạnh '{id}' không được âm (nhận {weight}).");
        }

        Weight = weight;
    }

    public double Weight { get; }

    public override string ToString() => $"{From.Id}->{To.Id} ({Weight})";
}
