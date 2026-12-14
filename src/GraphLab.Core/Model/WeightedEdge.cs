using System;
using GraphLab.Core.Error;

namespace GraphLab.Core.Model;

/// <summary>
/// Cạnh có trọng số — loại cạnh mà mọi thuật toán trong đồ án duyệt. Trọng số phải
/// hữu hạn (BR3) nhưng <em>được phép âm, bằng 0 hoặc là số thập phân</em>: bất biến
/// không âm không thuộc về cạnh mà thuộc về từng thuật toán, vì Bellman–Ford và cây
/// khung nhỏ nhất vẫn đúng với trọng số âm còn Dijkstra thì không. Thuật toán nào cần
/// điều kiện thêm thì tự kiểm (BR12).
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

        Weight = weight;
    }

    public double Weight { get; }

    public override string ToString() => $"{From.Id}->{To.Id} ({Weight})";
}
