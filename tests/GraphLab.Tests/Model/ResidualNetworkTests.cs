using GraphLab.Core.Error;
using GraphLab.Core.Model;
using Xunit;

namespace GraphLab.Tests.Model;

public class ResidualNetworkTests
{
    private static Graph UndirectedWeighted()
    {
        var graph = new Graph("g", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("e1", a, b, 1));
        return graph;
    }

    private static Graph DirectedWithPlainEdge()
    {
        var graph = new Graph("g", isDirected: true);
        var s = graph.AddVertex("s");
        var t = graph.AddVertex("t");
        graph.AddEdge(new WeightedEdge("e1", s, t, 1));
        return graph;
    }

    private static Graph DirectedFlow()
    {
        var graph = new Graph("flow", isDirected: true);
        var s = graph.AddVertex("s");
        var t = graph.AddVertex("t");
        graph.AddEdge(new FlowEdge("e1", s, t, weight: 0, capacity: 7));
        return graph;
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR05_UndirectedGraphIsRejected()
    {
        var ex = Assert.Throws<ValidationException>(() => ResidualNetwork.From(UndirectedWeighted()));

        Assert.StartsWith("BR5", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR05_EdgeWithoutCapacityIsRejected()
    {
        var ex = Assert.Throws<ValidationException>(() => ResidualNetwork.From(DirectedWithPlainEdge()));

        Assert.StartsWith("BR5", ex.Message);
        Assert.Contains("e1", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void From_FlowGraph_SpawnsForwardAndReverseArcs()
    {
        var network = ResidualNetwork.From(DirectedFlow());

        Assert.Equal(2, network.Arcs.Count);
        Assert.Equal(7, network.Forward("e1").ResidualCapacity);
        Assert.Equal(0, network.Reverse("e1").ResidualCapacity);
        Assert.True(network.Reverse("e1").IsReverse);
    }
}
