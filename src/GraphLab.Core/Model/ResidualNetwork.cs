using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Error;

namespace GraphLab.Core.Model;

/// <summary>
/// Mạng thặng dư dựng cho một lần chạy Ford–Fulkerson. Hàm dựng kiểm hai điều kiện
/// BR5 ở đúng một chỗ: đồ thị có hướng, và **mọi** cạnh đều là <see cref="FlowEdge"/>.
/// Nhờ vậy thuật toán nhận được một kiểu đã hợp lệ và không phải kiểm lại trong vòng lặp.
/// </summary>
public sealed class ResidualNetwork
{
    private readonly Dictionary<string, ResidualArc> _forward = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ResidualArc> _reverse = new(StringComparer.Ordinal);

    private ResidualNetwork(Graph graph, IReadOnlyList<ResidualArc> arcs)
    {
        Graph = graph;
        Arcs = arcs;
    }

    public Graph Graph { get; }

    public IReadOnlyList<ResidualArc> Arcs { get; }

    public static ResidualNetwork From(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);
        EnsureFlowCapable(graph);

        var arcs = new List<ResidualArc>(graph.Edges.Count * 2);
        var network = new ResidualNetwork(graph, arcs);

        foreach (var edge in graph.Edges)
        {
            var flow = (FlowEdge)edge;
            var forward = new ResidualArc($"{edge.Id}+", edge.From, edge.To, isReverse: false, flow.Capacity);
            var reverse = new ResidualArc($"{edge.Id}-", edge.To, edge.From, isReverse: true, 0);
            forward.Twin = reverse;
            reverse.Twin = forward;
            network._forward[edge.Id] = forward;
            network._reverse[edge.Id] = reverse;
            arcs.Add(forward);
            arcs.Add(reverse);
        }

        return network;
    }

    /// <summary>
    /// BR5 — vị từ duy nhất cho "đồ thị có chạy được luồng cực đại không".
    /// Cả kiểm sớm ở tham số lẫn kiểm cấu trúc ở <see cref="ResidualNetwork.From"/>
    /// đều gọi hàm này, nên hai chỗ không thể lệch nhau.
    /// </summary>
    public static void EnsureFlowCapable(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        if (!graph.IsDirected)
        {
            throw new ValidationException("BR5: Ford–Fulkerson chỉ áp dụng cho đồ thị có hướng.");
        }

        var notFlow = graph.Edges.Where(e => e is not FlowEdge).Select(e => e.Id).ToArray();
        if (notFlow.Length > 0)
        {
            throw new ValidationException(
                "BR5: mọi cạnh phải có sức chứa (FlowEdge). Cạnh thiếu sức chứa: " +
                string.Join(", ", notFlow));
        }
    }

    public ResidualArc Forward(string edgeId) =>
        _forward.TryGetValue(edgeId, out var arc)
            ? arc
            : throw new KeyNotFoundException($"Không có cạnh '{edgeId}' trong mạng thặng dư.");

    public ResidualArc Reverse(string edgeId) =>
        _reverse.TryGetValue(edgeId, out var arc)
            ? arc
            : throw new KeyNotFoundException($"Không có cạnh '{edgeId}' trong mạng thặng dư.");

    /// <summary>Các cung còn sức chứa dư dương, dùng để tìm đường tăng luồng.</summary>
    public IEnumerable<ResidualArc> UsableArcs() => Arcs.Where(a => a.ResidualCapacity > 0);
}
