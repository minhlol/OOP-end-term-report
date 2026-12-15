using System;
using System.Linq;
using GraphLab.Core.Layout;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Layout;

/// <summary>
/// Bố trí tự động chọn theo cấu trúc đồ thị, và bộ chấm điểm dùng chung. Cả hai đều là số
/// thuần trên <see cref="Graph"/> / <see cref="LayoutResult"/>, nên không cần giao diện.
/// </summary>
public class AutoLayoutTests
{
    private static Graph Load(string file) => new CsvGraphRepository().Load(TestData.Path(file));

    private static Graph Tree()
    {
        var graph = new Graph("cay", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        var c = graph.AddVertex("c");
        var d = graph.AddVertex("d");
        graph.AddEdge(new WeightedEdge("ab", a, b, 1));
        graph.AddEdge(new WeightedEdge("bc", b, c, 1));
        graph.AddEdge(new WeightedEdge("bd", b, d, 1));
        return graph;
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void GivenCoordinatesLayout_KeepsAGridSquareWithNoCrossings()
    {
        var graph = Load("mesh-6x6.csv");

        var layout = new GivenCoordinatesLayout().Compute(graph);

        Assert.Equal("coordinates", layout.StrategyId);
        Assert.Equal(0, LayoutMetrics.CrossingCount(graph, layout));

        var lengths = graph.Edges
            .Select(e => LayoutMetrics.Distance(layout, e.From.Id, e.To.Id))
            .ToArray();
        Assert.True(lengths.Max() / lengths.Min() < 1.05, $"cạnh không đều: {lengths.Max() / lengths.Min():0.###}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void GivenCoordinatesLayout_FallsBackToForceWhenSomeVertexHasNoCoordinates()
    {
        var graph = Load("no-coords.csv");

        var layout = new GivenCoordinatesLayout().Compute(graph);

        // Không có toạ độ: không bỏ đỉnh nào lại, và kết quả là bố trí lực.
        Assert.Equal(graph.VertexCount, layout.Positions.Count);
        Assert.Equal("force", layout.StrategyId);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AutoLayout_PicksRadialForATree()
    {
        var graph = Tree();

        Assert.True(AutoLayout.IsForest(graph));
        Assert.Equal("radial", AutoLayout.ChooseId(graph));
        Assert.Equal("radial", new AutoLayout().Compute(graph).StrategyId);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AutoLayout_PicksLayeredForADirectedAcyclicGraph()
    {
        // a→b, a→c, b→c: bỏ hướng thành tam giác (có chu trình) nhưng có hướng thì không có
        // chu trình — đúng ca mà bố trí phân tầng dùng được.
        var graph = new Graph("dag", isDirected: true);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        var c = graph.AddVertex("c");
        graph.AddEdge(new WeightedEdge("a->b", a, b, 1));
        graph.AddEdge(new WeightedEdge("a->c", a, c, 1));
        graph.AddEdge(new WeightedEdge("b->c", b, c, 1));

        Assert.False(AutoLayout.IsForest(graph));
        Assert.True(AutoLayout.IsAcyclic(graph));
        Assert.Equal("layered", AutoLayout.ChooseId(graph));
        Assert.Equal("layered", new AutoLayout().Compute(graph).StrategyId);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AutoLayout_PicksForceForUndirectedCycle()
    {
        var graph = new Graph("tam-giac", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        var c = graph.AddVertex("c");
        graph.AddEdge(new WeightedEdge("ab", a, b, 1));
        graph.AddEdge(new WeightedEdge("bc", b, c, 1));
        graph.AddEdge(new WeightedEdge("ca", c, a, 1));

        Assert.False(AutoLayout.IsForest(graph));
        Assert.Equal("force", AutoLayout.ChooseId(graph));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AutoLayout_PicksForceForDirectedCycle()
    {
        var graph = new Graph("vong-co-huong", isDirected: true);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("a->b", a, b, 1));
        graph.AddEdge(new WeightedEdge("b->a", b, a, 1));

        Assert.False(AutoLayout.IsAcyclic(graph));
        Assert.Equal("force", AutoLayout.ChooseId(graph));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AutoLayout_ParallelEdgesMeanNotATree()
    {
        var graph = new Graph("song-song", isDirected: true);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("a->b", a, b, 1));
        graph.AddEdge(new WeightedEdge("a->b#2", a, b, 2));

        // Có hướng và không có chu trình → layered; nhưng không phải cây vì hai cạnh trùng đầu mút.
        Assert.False(AutoLayout.IsForest(graph));
        Assert.True(AutoLayout.IsAcyclic(graph));
        Assert.Equal("layered", AutoLayout.ChooseId(graph));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AutoLayout_PicksCoordinatesWhenEveryVertexHasCoordinates()
    {
        var graph = Load("mesh-6x6.csv");

        Assert.Equal("coordinates", AutoLayout.ChooseId(graph));
        Assert.Equal("coordinates", new AutoLayout().Compute(graph).StrategyId);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AutoLayout_ResolvesToTheSameLayoutAsTheChosenStrategy()
    {
        var graph = Load("directed-weighted.csv");
        var chosen = AutoLayout.ChooseId(graph);

        var auto = new AutoLayout().Compute(graph);
        var direct = LayoutFactory.Create(chosen).Compute(graph);

        Assert.Equal(chosen, auto.StrategyId);
        foreach (var id in graph.Vertices.Select(v => v.Id))
        {
            Assert.Equal(direct.PositionOf(id), auto.PositionOf(id));
        }
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void AutoLayout_IsDeterministicAndPlacesEveryVertexOnASampleDataset()
    {
        var graph = Load("small-weighted.csv");

        var first = new AutoLayout().Compute(graph);
        var second = new AutoLayout().Compute(graph);

        Assert.Equal(graph.VertexCount, first.Positions.Count);
        Assert.Equal(graph.VertexCount, first.Positions.Values.Distinct().Count());
        foreach (var id in first.Positions.Keys)
        {
            Assert.Equal(first.Positions[id], second.Positions[id]);
        }
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void LayoutMetrics_ScoreEverySampleDatasetForEveryLayout()
    {
        var dir = System.IO.Path.GetDirectoryName(TestData.Path("small-weighted.csv"))!;

        foreach (var file in System.IO.Directory.GetFiles(dir, "*.csv"))
        {
            var name = System.IO.Path.GetFileName(file);
            if (name == "malformed.csv")
            {
                continue;
            }

            var graph = new CsvGraphRepository().Load(file);
            foreach (var id in LayoutFactory.SupportedIds)
            {
                var layout = LayoutFactory.Create(id).Compute(graph);

                var crossings = LayoutMetrics.CrossingCount(graph, layout);
                var meanLength = LayoutMetrics.MeanEdgeLength(graph, layout);
                var minDistance = LayoutMetrics.MinimumVertexDistance(layout);

                Assert.True(crossings >= 0, $"{name}/{id}: crossings âm");
                Assert.True(double.IsFinite(meanLength) && meanLength >= 0, $"{name}/{id}: mean={meanLength}");
                Assert.True(double.IsFinite(minDistance) && minDistance > 0, $"{name}/{id}: min={minDistance}");
            }
        }
    }
}
