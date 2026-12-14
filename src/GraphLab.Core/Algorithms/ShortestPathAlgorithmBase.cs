using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using GraphLab.Core.Steps;
using GraphLab.Core.Util;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Khung chung của các thuật toán tìm đường một nguồn (Template Method): vòng lặp chốt
/// đỉnh, kỹ thuật lazy deletion và dựng lại đường đi nằm ở đây; lớp con chỉ quyết định
/// <em>khoá ưu tiên</em> và <em>điều kiện tiên quyết</em>.
/// <para>
/// Lazy deletion: <see cref="PriorityQueue{TElement,TPriority}"/> của BCL không có giảm
/// khoá, nên khi tìm được đường tốt hơn ta đẩy thêm một mục. Mục cũ bị bỏ khi lấy ra bằng
/// cách so <b>g đã lưu lúc đẩy</b> với <b>g hiện tại của nhãn</b> — so khoá ưu tiên với g
/// sẽ sai với A* vì khoá đã cộng thêm h.
/// </para>
/// </summary>
public abstract class ShortestPathAlgorithmBase : IGraphAlgorithm
{
    protected const double Epsilon = 1e-9;

    public abstract AlgorithmKind Kind { get; }

    public abstract string DisplayName { get; }

    public AlgorithmRun Solve(Graph graph, AlgorithmParameters parameters, StepRecorder recorder)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(recorder);

        graph.Validate();
        parameters.ValidateFor(graph, Kind);
        if (RequiresNonNegativeWeights)
        {
            EnsureNonNegativeWeights(graph, DisplayName);
        }

        Prepare(graph, parameters);

        var source = graph.GetVertex(parameters.SourceId);
        var target = graph.GetVertex(parameters.TargetId!);

        var labels = graph.Vertices.ToDictionary(v => v.Id, v => new DistanceLabel(v), StringComparer.Ordinal);
        labels[source.Id].G = 0;

        var queue = new PriorityQueue<(Vertex Vertex, double G, int Seq), (double Key, int Seq)>();
        var sequence = 0;
        Enqueue(queue, labels[source.Id], target, ref sequence);

        var settled = 0;
        var expanded = 0;

        while (queue.TryDequeue(out var item, out _))
        {
            expanded++;
            var label = labels[item.Vertex.Id];

            if (label.IsSettled || item.G > label.G + Epsilon)
            {
                continue; // đỉnh đã chốt, hoặc mục cũ do lazy deletion
            }

            label.IsSettled = true;
            settled++;
            Settle(recorder, item.Vertex, target, label, settled);

            if (item.Vertex.Id == target.Id)
            {
                break;
            }

            foreach (var (edge, next) in graph.Neighbours(item.Vertex))
            {
                var nextLabel = labels[next.Id];
                if (nextLabel.IsSettled)
                {
                    continue;
                }

                var candidate = label.G + edge.Weight;
                if (candidate + Epsilon >= nextLabel.G)
                {
                    continue;
                }

                nextLabel.G = candidate;
                nextLabel.Predecessor = item.Vertex;
                Relax(recorder, next, target, nextLabel);
                Enqueue(queue, nextLabel, target, ref sequence);
            }
        }

        var path = BuildPath(labels, source, target);
        Finish(recorder, path);

        return new ShortestPathRun(parameters, recorder.Count, path, settled, expanded);
    }

    /// <summary>Khoá ưu tiên: Dijkstra dùng <c>g</c>, A* dùng <c>g + h</c>.</summary>
    protected virtual double Priority(DistanceLabel label, Vertex target) => label.G;

    /// <summary>
    /// Cả hai thuật toán dùng khung này đều chốt đỉnh vĩnh viễn, nên chỉ đúng khi mọi
    /// trọng số không âm (BR12). Điều kiện này thuộc về thuật toán chứ không thuộc về
    /// cạnh: lớp cạnh chỉ đòi trọng số hữu hạn (BR3).
    /// </summary>
    protected virtual bool RequiresNonNegativeWeights => true;

    /// <summary>BR12 — Dijkstra/A* từ chối trọng số âm thay vì trả lời sai.</summary>
    protected static void EnsureNonNegativeWeights(Graph graph, string algorithmName)
    {
        var negative = graph.Edges
            .Where(e => e.Weight < -Epsilon)
            .Select(e => $"{e.Id} (w={Fmt.Number(e.Weight)})")
            .ToArray();

        if (negative.Length > 0)
        {
            throw new ValidationException(
                $"BR12: {algorithmName} yêu cầu trọng số không âm. Cạnh âm: " +
                string.Join(", ", negative));
        }
    }

    /// <summary>Kiểm điều kiện riêng trước khi chạy (A* kiểm BR7 ở đây).</summary>
    protected virtual void Prepare(Graph graph, AlgorithmParameters parameters)
    {
    }

    private void Enqueue(
        PriorityQueue<(Vertex Vertex, double G, int Seq), (double Key, int Seq)> queue,
        DistanceLabel label,
        Vertex target,
        ref int sequence)
    {
        var key = Priority(label, target);
        var seq = sequence++;
        queue.Enqueue((label.Vertex, label.G, seq), (key, seq));
    }

    /// <summary>
    /// Nhãn hiển thị dưới đỉnh. Dijkstra chỉ cần <c>g</c>; A* ghi đè để hiện thêm <c>h</c> và
    /// <c>f</c>, vì với A* chính <c>f = g + h</c> mới là thứ quyết định thứ tự chốt đỉnh.
    /// </summary>
    protected virtual string LabelFor(DistanceLabel label, Vertex target) => Fmt.Number(label.G);

    protected void Settle(StepRecorder recorder, Vertex vertex, Vertex target, DistanceLabel label, int settledCount)
    {
        var state = recorder.State;
        var before = state.GetVertex(vertex.Id);
        recorder.Record(new VertexStateStep(
            state,
            vertex.Id,
            before,
            before with { Label = LabelFor(label, target), IsSettled = true }));

        recorder.Record(new MetricUpdateStep(state, "Số đỉnh đã chốt", before: settledCount - 1, after: settledCount));
    }

    protected void Relax(StepRecorder recorder, Vertex vertex, Vertex target, DistanceLabel label)
    {
        var state = recorder.State;
        var before = state.GetVertex(vertex.Id);
        recorder.Record(new VertexStateStep(
            state,
            vertex.Id,
            before,
            before with { Label = LabelFor(label, target) }));
    }

    protected static void Finish(StepRecorder recorder, GraphPath path)
    {
        var state = recorder.State;
        var ids = path.Vertices.Select(v => v.Id).ToArray();
        recorder.Record(new HighlightPathStep(state, state.HighlightedPath, ids));

        if (!path.IsEmpty)
        {
            recorder.Record(new MetricUpdateStep(state, "Chi phí", state.GetMetric("Chi phí"), path.TotalCost));
        }
    }

    private static GraphPath BuildPath(
        IReadOnlyDictionary<string, DistanceLabel> labels,
        Vertex source,
        Vertex target)
    {
        var targetLabel = labels[target.Id];
        if (double.IsPositiveInfinity(targetLabel.G))
        {
            return GraphPath.Empty;
        }

        var vertices = new List<Vertex>();
        var current = target;
        var guard = 0;

        while (true)
        {
            vertices.Add(current);
            var predecessor = labels[current.Id].Predecessor;
            if (predecessor is null || ++guard > labels.Count)
            {
                break;
            }

            current = predecessor;
        }

        vertices.Reverse();
        return vertices[0].Id == source.Id
            ? new GraphPath(vertices, targetLabel.G)
            : GraphPath.Empty;
    }
}
