using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;
using GraphLab.Core.Steps;
using GraphLab.Core.Util;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Ford–Fulkerson với đường tăng luồng tìm bằng DFS trên mạng thặng dư. Mỗi lần đẩy là
/// một <see cref="FlowStateStep"/> giữ giá trị trước/sau của đúng những cung bị đổi,
/// nên tua lui đưa mạng về đúng trạng thái cũ.
/// </summary>
public sealed class FordFulkersonAlgorithm : IGraphAlgorithm
{
    private const double Epsilon = 1e-9;
    private const int MaxAugmentations = 10_000;

    public AlgorithmKind Kind => AlgorithmKind.FordFulkerson;

    public string DisplayName => "Ford–Fulkerson (DFS)";

    public AlgorithmRun Solve(Graph graph, AlgorithmParameters parameters, StepRecorder recorder)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(recorder);

        graph.Validate();
        parameters.ValidateFor(graph, Kind);

        var network = ResidualNetwork.From(graph);
        var source = graph.GetVertex(parameters.SourceId);
        var sink = graph.GetVertex(parameters.TargetId!);
        var outgoing = network.Arcs
            .GroupBy(a => a.From.Id, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.ToArray(), StringComparer.Ordinal);

        var augmentations = new List<Augmentation>();
        double total = 0;

        // Trạng thái ban đầu: mọi cạnh có luồng 0. Ghi thành bước đầu tiên để timeline
        // bắt đầu từ "0/sức chứa" thay vì để cạnh không có nhãn — nếu thiếu bước này,
        // cạnh không bao giờ được đẩy luồng sẽ hiển thị trọng số (0) và gây hiểu sai.
        InitialiseEdgeLabels(graph, network, recorder);

        while (augmentations.Count < MaxAugmentations)
        {
            var path = FindAugmentingPath(outgoing, source, sink);
            if (path is null)
            {
                break;
            }

            var bottleneck = path.Min(a => a.ResidualCapacity);
            if (bottleneck <= Epsilon)
            {
                break;
            }

            recorder.Record(new FlowStateStep(BuildChanges(path, bottleneck)));

            var before = total;
            total += bottleneck;
            var vertexIds = new List<string> { source.Id };
            vertexIds.AddRange(path.Select(a => a.To.Id));
            augmentations.Add(new Augmentation(vertexIds, bottleneck, total));

            ClearAnnotations(recorder);
            ShowFlowOnEdges(graph, network, path, bottleneck, recorder);
            recorder.Record(new MetricUpdateStep(recorder.State, "Luồng", before, total));
        }

        var cut = ComputeMinCut(graph, outgoing, source);
        recorder.Record(new MetricUpdateStep(recorder.State, "Min-cut", null, cut.Capacity));

        return new MaxFlowRun(parameters, recorder.Count, total, augmentations, cut);
    }

    private static IEnumerable<(ResidualArc Arc, double Before, double After)> BuildChanges(
        IReadOnlyList<ResidualArc> path,
        double bottleneck)
    {
        var changes = new List<(ResidualArc, double, double)>();
        foreach (var arc in path)
        {
            changes.Add((arc, arc.ResidualCapacity, arc.ResidualCapacity - bottleneck));

            var twin = arc.Twin;
            if (twin is not null)
            {
                changes.Add((twin, twin.ResidualCapacity, twin.ResidualCapacity + bottleneck));
            }
        }

        return changes;
    }

    private static void ShowFlowOnEdges(
        Graph graph,
        ResidualNetwork network,
        IReadOnlyList<ResidualArc> path,
        double bottleneck,
        StepRecorder recorder)
    {
        // Xét MỌI cung trên đường, kể cả cung ngược: đẩy trên cung ngược là huỷ luồng của
        // cạnh gốc, nên nhãn của cạnh đó cũng phải được cập nhật. Nếu chỉ xét cung xuôi,
        // một lần huỷ luồng sẽ để nhãn hiển thị sai (cao hơn luồng thật).
        foreach (var group in path.GroupBy(a => a.Id[..^1], StringComparer.Ordinal))
        {
            var edgeId = group.Key;
            var edge = graph.Edges.FirstOrDefault(e => e.Id == edgeId) as FlowEdge;
            var forward = network.Forward(edgeId);
            var used = edge is null ? 0 : edge.Capacity - forward.ResidualCapacity;

            // Cung ngược trên đường nghĩa là lần này luồng của cạnh gốc bị giảm.
            var pushed = group.Sum(a => a.IsReverse ? -bottleneck : bottleneck);
            IReadOnlyList<string>? notes = Math.Abs(pushed) < Epsilon
                ? null
                : new[] { pushed > 0 ? $"+{Fmt.Number(pushed)}" : $"-{Fmt.Number(-pushed)}" };

            var state = recorder.State;
            var before = state.GetEdge(edgeId);
            recorder.Record(new EdgeStateStep(
                state,
                edgeId,
                before,
                before with
                {
                    Label = $"{Fmt.Number(used)}/{Fmt.Number(edge?.Capacity ?? 0)}",
                    ReverseResidual = used,
                    Annotations = notes,
                }));
        }
    }

    /// <summary>
    /// Xoá chú thích "lượng vừa đẩy" của lần tăng luồng trước, để nhãn chỉ đánh dấu đường
    /// đang xét chứ không tích luỹ dấu vết của mọi lần đẩy đã qua.
    /// </summary>
    private static void ClearAnnotations(StepRecorder recorder)
    {
        var state = recorder.State;
        foreach (var (edgeId, visual) in state.Edges)
        {
            if (visual.Annotations is null)
            {
                continue;
            }

            recorder.Record(new EdgeStateStep(state, edgeId, visual, visual with { Annotations = null }));
        }
    }

    /// <summary>DFS trên các cung còn sức chứa dư dương; trả về đường từ nguồn tới đích.</summary>
    private static List<ResidualArc>? FindAugmentingPath(
        IReadOnlyDictionary<string, ResidualArc[]> outgoing,
        Vertex source,
        Vertex sink)
    {
        var visited = new HashSet<string>(StringComparer.Ordinal) { source.Id };
        var parent = new Dictionary<string, ResidualArc>(StringComparer.Ordinal);
        var stack = new Stack<Vertex>();
        stack.Push(source);

        while (stack.Count > 0)
        {
            var vertex = stack.Pop();
            if (vertex.Id == sink.Id)
            {
                break;
            }

            if (!outgoing.TryGetValue(vertex.Id, out var arcs))
            {
                continue;
            }

            foreach (var arc in arcs)
            {
                if (arc.ResidualCapacity <= Epsilon || !visited.Add(arc.To.Id))
                {
                    continue;
                }

                parent[arc.To.Id] = arc;
                stack.Push(arc.To);
            }
        }

        if (!parent.ContainsKey(sink.Id))
        {
            return null;
        }

        var path = new List<ResidualArc>();
        var current = sink.Id;
        while (current != source.Id)
        {
            var arc = parent[current];
            path.Add(arc);
            current = arc.From.Id;
        }

        path.Reverse();
        return path;
    }

    private static void InitialiseEdgeLabels(Graph graph, ResidualNetwork network, StepRecorder recorder)
    {
        foreach (var edge in graph.Edges.OfType<FlowEdge>())
        {
            var forward = network.Forward(edge.Id);
            var used = edge.Capacity - forward.ResidualCapacity;
            var state = recorder.State;
            var before = state.GetEdge(edge.Id);
            recorder.Record(new EdgeStateStep(
                state,
                edge.Id,
                before,
                before with
                {
                    Label = $"{Fmt.Number(used)}/{Fmt.Number(edge.Capacity)}",
                    ReverseResidual = used,
                }));
        }
    }

    /// <summary>
    /// Lát cắt cực tiểu: tập đỉnh còn tới được từ nguồn trên mạng thặng dư cuối cùng;
    /// sức chứa lát cắt bằng tổng sức chứa các cạnh gốc đi từ phía nguồn sang phía đích.
    /// </summary>
    private static MinimumCut ComputeMinCut(
        Graph graph,
        IReadOnlyDictionary<string, ResidualArc[]> outgoing,
        Vertex source)
    {
        var reachable = new HashSet<string>(StringComparer.Ordinal) { source.Id };
        var stack = new Stack<Vertex>();
        stack.Push(source);

        while (stack.Count > 0)
        {
            var vertex = stack.Pop();
            if (!outgoing.TryGetValue(vertex.Id, out var arcs))
            {
                continue;
            }

            foreach (var arc in arcs)
            {
                if (arc.ResidualCapacity > Epsilon && reachable.Add(arc.To.Id))
                {
                    stack.Push(arc.To);
                }
            }
        }

        var sourceSide = graph.Vertices.Where(v => reachable.Contains(v.Id)).Select(v => v.Id).ToArray();
        var sinkSide = graph.Vertices.Where(v => !reachable.Contains(v.Id)).Select(v => v.Id).ToArray();
        var capacity = graph.Edges
            .OfType<FlowEdge>()
            .Where(e => reachable.Contains(e.From.Id) && !reachable.Contains(e.To.Id))
            .Sum(e => e.Capacity);

        return new MinimumCut(sourceSide, sinkSide, capacity);
    }
}
