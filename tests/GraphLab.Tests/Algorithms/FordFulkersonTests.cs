using System.Linq;
using GraphLab.Core.Algorithms;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Core.Steps;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Algorithms;

public class FordFulkersonTests
{
    private static (Graph Graph, StepRecorder Recorder) LoadFlow()
    {
        var graph = new CsvGraphRepository().Load(TestData.Path("flow-directed.csv"));
        return (graph, new StepRecorder(new VisualizationState()));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FordFulkerson_ComputesMaxFlow23OnClrsNetwork()
    {
        var (graph, recorder) = LoadFlow();

        var run = (MaxFlowRun)new FordFulkersonAlgorithm()
            .Solve(graph, new AlgorithmParameters("s", "t"), recorder);

        Assert.Equal(23, run.MaxFlow, 6);
        Assert.Equal(23, run.Cut.Capacity, 6);
        Assert.NotEmpty(run.Augmentations);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FordFulkerson_CutCapacityEqualsMaxFlow()
    {
        var (graph, recorder) = LoadFlow();

        var run = (MaxFlowRun)new FordFulkersonAlgorithm()
            .Solve(graph, new AlgorithmParameters("s", "t"), recorder);

        Assert.Equal(run.MaxFlow, run.Cut.Capacity, 6);
        Assert.Contains("s", run.Cut.SourceSide);
        Assert.Contains("t", run.Cut.SinkSide);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FordFulkerson_FlowStepsAreFullyReversible()
    {
        var (graph, recorder) = LoadFlow();
        _ = new FordFulkersonAlgorithm().Solve(graph, new AlgorithmParameters("s", "t"), recorder);

        var total = recorder.State.GetMetric("Luồng");
        Assert.Equal(23d, total!.Value, 6);

        recorder.SeekTo(0);
        Assert.Equal(0d, recorder.State.GetMetric("Luồng")!.Value, 6);

        recorder.SeekTo(recorder.Count);
        Assert.Equal(23d, recorder.State.GetMetric("Luồng")!.Value, 6);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR05_FordFulkersonRejectsUndirectedGraph()
    {
        var graph = new CsvGraphRepository().Load(TestData.Path("small-weighted.csv"));

        var ex = Assert.Throws<ValidationException>(() =>
            new FordFulkersonAlgorithm().Solve(graph, new AlgorithmParameters("A", "E"), new StepRecorder(new VisualizationState())));

        Assert.StartsWith("BR5", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR06_FordFulkersonRejectsSameEndpoints()
    {
        var (graph, recorder) = LoadFlow();

        var ex = Assert.Throws<ValidationException>(() =>
            new FordFulkersonAlgorithm().Solve(graph, new AlgorithmParameters("s", "s"), recorder));

        Assert.StartsWith("BR6", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FordFulkerson_FlowConservation_HoldsOnEveryEdgeLabel()
    {
        var (graph, recorder) = LoadFlow();
        var run = (MaxFlowRun)new FordFulkersonAlgorithm()
            .Solve(graph, new AlgorithmParameters("s", "t"), recorder);

        // Nhãn "luồng/sức chứa" cuối cùng phải thoả: 0 ≤ luồng ≤ sức chứa,
        // tổng luồng ra khỏi nguồn = tổng luồng vào đích = luồng cực đại.
        var labels = recorder.State.Edges;
        var outOfSource = 0.0;
        var intoSink = 0.0;

        foreach (var edge in graph.Edges.OfType<FlowEdge>())
        {
            Assert.True(labels.TryGetValue(edge.Id, out var state), $"thiếu nhãn cho {edge.Id}");
            var parts = state!.Label!.Split('/');
            var used = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
            var cap = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);

            Assert.Equal(edge.Capacity, cap, 6);
            Assert.InRange(used, 0, edge.Capacity + 1e-9);

            if (edge.From.Id == "s")
            {
                outOfSource += used;
            }

            if (edge.To.Id == "t")
            {
                intoSink += used;
            }
        }

        Assert.Equal(run.MaxFlow, outOfSource, 6);
        Assert.Equal(run.MaxFlow, intoSink, 6);
        Assert.Equal(23, outOfSource, 6);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FordFulkerson_AugmentationTotalsAreMonotonic()
    {
        var (graph, recorder) = LoadFlow();

        var run = (MaxFlowRun)new FordFulkersonAlgorithm()
            .Solve(graph, new AlgorithmParameters("s", "t"), recorder);

        var totals = run.Augmentations.Select(a => a.TotalAfter).ToArray();
        Assert.All(run.Augmentations, a => Assert.True(a.Amount > 0));
        Assert.Equal(totals.OrderBy(t => t), totals);
        Assert.Equal(23, totals[^1], 6);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void ReverseResidualEqualsFlow_SoReverseArrowsMarkOnlyRealFlow()
    {
        var (graph, recorder) = LoadFlow();
        _ = new FordFulkersonAlgorithm().Solve(graph, new AlgorithmParameters("s", "t"), recorder);

        foreach (var edge in graph.Edges.OfType<FlowEdge>())
        {
            var state = recorder.State.GetEdge(edge.Id);
            var used = double.Parse(
                state.Label!.Split('/')[0],
                System.Globalization.CultureInfo.InvariantCulture);

            // Cung ngược tồn tại đúng bằng luồng đang có: nhãn và mũi tên ngược không thể lệch nhau.
            Assert.True(state.ReverseResidual.HasValue, $"thiếu sức chứa dư ngược cho {edge.Id}");
            Assert.Equal(used, state.ReverseResidual!.Value, 6);
        }
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FordFulkerson_CancelsFlowThroughReverseArc_AndLabelFollowsTheDecrease()
    {
        // Thứ tự cạnh được chọn để DFS đi s→b→a→t ở lần tăng thứ hai, tức là đẩy trên cung
        // NGƯỢC b→a và huỷ luồng của a→b. Nếu nhãn chỉ cộng mà không trừ, a→b sẽ hiện 1/1
        // trong khi luồng thật đã về 0.
        var graph = new Graph("huy-luong", isDirected: true);
        var s = graph.AddVertex("s");
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        var t = graph.AddVertex("t");
        graph.AddEdge(new FlowEdge("s->b", s, b, 0, 1));
        graph.AddEdge(new FlowEdge("s->a", s, a, 0, 1));
        graph.AddEdge(new FlowEdge("a->t", a, t, 0, 1));
        graph.AddEdge(new FlowEdge("a->b", a, b, 0, 1));
        graph.AddEdge(new FlowEdge("b->t", b, t, 0, 1));

        var recorder = new StepRecorder(new VisualizationState());
        var run = (MaxFlowRun)new FordFulkersonAlgorithm()
            .Solve(graph, new AlgorithmParameters("s", "t"), recorder);

        Assert.Equal(2, run.MaxFlow, 6);
        Assert.Equal("0/1", recorder.State.GetEdge("a->b").Label);
        Assert.Equal("1/1", recorder.State.GetEdge("b->t").Label);
        Assert.Equal(0, recorder.State.GetEdge("a->b").ReverseResidual!.Value, 6);
    }
}
