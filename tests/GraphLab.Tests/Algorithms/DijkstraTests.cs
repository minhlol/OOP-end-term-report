using GraphLab.Core.Algorithms;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Core.Steps;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Algorithms;

public class DijkstraTests
{
    public static (Graph Graph, StepRecorder Recorder) LoadAndPrepare(string file)
    {
        var graph = new CsvGraphRepository().Load(TestData.Path(file));
        var state = new VisualizationState();
        return (graph, new StepRecorder(state));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Dijkstra_FindsExpectedCostOnSmallWeighted()
    {
        var (graph, recorder) = LoadAndPrepare("small-weighted.csv");

        var run = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, new AlgorithmParameters("A", "E"), recorder);

        Assert.Equal(11, run.Path.TotalCost, 6);
        Assert.Equal(new[] { "A", "C", "B", "D", "E" }, run.Path.Vertices.Select(v => v.Id));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Dijkstra_UnreachableTargetReturnsEmptyPath()
    {
        var graph = new Graph("roi", isDirected: false);
        var a = graph.AddVertex("a");
        graph.AddVertex("b");
        var c = graph.AddVertex("c");
        graph.AddEdge(new WeightedEdge("e1", a, c, 1));
        var recorder = new StepRecorder(new VisualizationState());

        var run = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, new AlgorithmParameters("a", "b"), recorder);

        Assert.True(run.Path.IsEmpty);
        Assert.True(double.IsPositiveInfinity(run.Path.TotalCost));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Dijkstra_SameSourceAndTargetIsZeroCost()
    {
        var (graph, recorder) = LoadAndPrepare("small-weighted.csv");

        var run = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, new AlgorithmParameters("A", "A"), recorder);

        Assert.Equal(0, run.Path.TotalCost, 6);
        Assert.Single(run.Path.Vertices);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Dijkstra_StepsCanBeFullyUndoneAndReplayed()
    {
        var (graph, recorder) = LoadAndPrepare("small-weighted.csv");
        _ = new DijkstraAlgorithm().Solve(graph, new AlgorithmParameters("A", "E"), recorder);

        Assert.True(recorder.Count > 0);

        recorder.SeekTo(0);
        Assert.Null(recorder.State.GetVertex("A").Label);
        Assert.Null(recorder.State.GetMetric("Chi phí"));
        Assert.Empty(recorder.State.HighlightedPath);

        recorder.SeekTo(recorder.Count);
        Assert.Equal("0", recorder.State.GetVertex("A").Label);
        Assert.NotNull(recorder.State.GetMetric("Chi phí"));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Dijkstra_DiscardsStaleQueueEntry_WhenVertexImprovesAfterInsertion()
    {
        // a→b = 10 nên b được đẩy với g=10 trước; sau đó a→c→b = 2 làm b tốt hơn.
        // Mục b@10 nằm lại trong hàng đợi và phải bị bỏ khi được lấy ra (lazy deletion).
        var graph = new Graph("hai-duong", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        var c = graph.AddVertex("c");
        var d = graph.AddVertex("d");
        graph.AddEdge(new WeightedEdge("ab", a, b, 10));
        graph.AddEdge(new WeightedEdge("ac", a, c, 1));
        graph.AddEdge(new WeightedEdge("cb", c, b, 1));
        graph.AddEdge(new WeightedEdge("bd", b, d, 100));
        var recorder = new StepRecorder(new VisualizationState());

        var run = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, new AlgorithmParameters("a", "d"), recorder);

        Assert.Equal(102, run.Path.TotalCost, 6);
        Assert.Equal(new[] { "a", "c", "b", "d" }, run.Path.Vertices.Select(v => v.Id));
        Assert.Equal(4, run.SettledCount);
        Assert.Equal(run.SettledCount + 1, run.ExpandedCount); // đúng một mục cũ bị loại
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR12_DijkstraRejectsNegativeWeights()
    {
        var graph = new Graph("am", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("ab", a, b, -2));
        var recorder = new StepRecorder(new VisualizationState());

        var ex = Assert.Throws<GraphLab.Core.Error.ValidationException>(
            () => new DijkstraAlgorithm().Solve(graph, new AlgorithmParameters("a", "b"), recorder));

        Assert.StartsWith("BR12", ex.Message);
        Assert.Equal(0, recorder.Count);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Dijkstra_IsDeterministicAcrossRuns()
    {
        var (graph, recorder1) = LoadAndPrepare("small-weighted.csv");
        var (_, recorder2) = (graph, new StepRecorder(new VisualizationState()));

        var first = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, new AlgorithmParameters("A", "E"), recorder1);
        var second = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, new AlgorithmParameters("A", "E"), recorder2);

        Assert.Equal(first.SettledCount, second.SettledCount);
        Assert.Equal(
            first.Path.Vertices.Select(v => v.Id),
            second.Path.Vertices.Select(v => v.Id));
    }
}
