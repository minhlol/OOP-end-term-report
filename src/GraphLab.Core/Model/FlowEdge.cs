using GraphLab.Core.Error;

namespace GraphLab.Core.Model;

/// <summary>
/// Cạnh có sức chứa — loại cạnh mà Ford–Fulkerson yêu cầu. Sức chứa phải hữu hạn
/// và không âm (BR4). Luồng hiện tại KHÔNG nằm ở đây: nó thuộc mạng thặng dư của
/// từng lần chạy, nhờ vậy đồ thị đã nạp giữ nguyên và chạy lại được nhiều lần.
/// </summary>
public sealed class FlowEdge : WeightedEdge
{
    public FlowEdge(string id, Vertex from, Vertex to, double weight, double capacity)
        : base(id, from, to, weight)
    {
        if (double.IsNaN(capacity) || double.IsInfinity(capacity))
        {
            throw new ValidationException($"BR4: sức chứa của cạnh '{id}' phải hữu hạn (nhận {capacity}).");
        }

        if (capacity < 0)
        {
            throw new ValidationException($"BR4: sức chứa của cạnh '{id}' không được âm (nhận {capacity}).");
        }

        Capacity = capacity;
    }

    public double Capacity { get; }

    public override string ToString() => $"{From.Id}->{To.Id} (w={Weight}, c={Capacity})";
}
