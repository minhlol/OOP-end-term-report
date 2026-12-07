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
}
