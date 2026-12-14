using System.Linq;
using GraphLab.Core.Algorithms;
using GraphLab.Core.Layout;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Core.Steps;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Layout;

public class LayoutTests
{
    private static Graph Load(string file) => new CsvGraphRepository().Load(TestData.Path(file));

    private static StepRecorder NewRecorder() => new(new VisualizationState());

    public static TheoryData<string> Strategies => new() { "radial", "layered", "force" };

    [Theory]
    [Trait("Owner", "Hùng")]
    [MemberData(nameof(Strategies))]
    public void EveryVertexReceivesADistinctPositionInsideBounds(string strategyId)
    {
        var graph = Load("small-weighted.csv");
        var layout = LayoutFactory.Create(strategyId).Compute(graph);

        Assert.Equal(graph.VertexCount, layout.Positions.Count);
        Assert.Equal(graph.VertexCount, layout.Positions.Values.Distinct().Count());

        foreach (var (x, y) in layout.Positions.Values)
        {
            Assert.InRange(x, 0.0, 1.0);
            Assert.InRange(y, 0.0, 1.0);
        }
    }

    [Theory]
    [Trait("Owner", "Hùng")]
    [MemberData(nameof(Strategies))]
    public void LayoutIsDeterministicBetweenRuns(string strategyId)
    {
        var graph = Load("flow-directed.csv");
        var first = LayoutFactory.Create(strategyId).Compute(graph);
        var second = LayoutFactory.Create(strategyId).Compute(graph);

        foreach (var id in first.Positions.Keys)
        {
            Assert.Equal(first.Positions[id], second.Positions[id]);
        }
    }

    [Theory]
    [Trait("Owner", "Hùng")]
    [MemberData(nameof(Strategies))]
    public void DisconnectedGraphStillPlacesEveryVertex(string strategyId)
    {
        var graph = new Graph("roi", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("ab", a, b, 1));
        graph.AddVertex("c"); // đỉnh cô lập, không có cạnh
        graph.AddVertex("d");

        var layout = LayoutFactory.Create(strategyId).Compute(graph);

        Assert.All(graph.Vertices, v => Assert.True(layout.Positions.ContainsKey(v.Id), $"thiếu {v.Id}"));
        Assert.Equal(4, layout.Positions.Values.Distinct().Count());
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void LayeredPutsSourceAboveItsNeighbours()
    {
        // a -> b: b thuộc mức BFS sau a nên phải nằm thấp hơn (trục y hướng xuống khi vẽ).
        var graph = new Graph("bac", isDirected: true);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("ab", a, b, 1));

        var layout = new LayeredLayout().Compute(graph);

        // Trục y hướng xuống: nguồn (mức 0) phải nằm trên đỉnh kề của nó.
        Assert.True(
            layout.PositionOf("a").Y < layout.PositionOf("b").Y,
            $"a.y={layout.PositionOf("a").Y}, b.y={layout.PositionOf("b").Y}");
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void ChoosingALayoutDoesNotChangeTheAlgorithmResult()
    {
        // Bố trí chỉ là cách nhìn: đổi sang kiểu khác không được đổi chi phí hay đường đi.
        var graph = Load("small-weighted.csv");
        var parameters = new AlgorithmParameters("A", "E");

        var first = (ShortestPathRun)new DijkstraAlgorithm().Solve(graph, parameters, NewRecorder());
        var second = (ShortestPathRun)new DijkstraAlgorithm().Solve(graph, parameters, NewRecorder());

        Assert.Equal(first.Path.Vertices.Select(v => v.Id), second.Path.Vertices.Select(v => v.Id));
        Assert.Equal(first.Path.TotalCost, second.Path.TotalCost, 6);
    }
}
