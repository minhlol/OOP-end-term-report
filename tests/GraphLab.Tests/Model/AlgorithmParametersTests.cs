using GraphLab.Core.Error;
using GraphLab.Core.Model;
using Xunit;

namespace GraphLab.Tests.Model;

public class AlgorithmParametersTests
{
    private static Graph TwoVertexGraph(bool directed)
    {
        var graph = new Graph("g", isDirected: directed);
        graph.AddVertex("s");
        graph.AddVertex("t");
        return graph;
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR06_UnknownSourceIsRejected()
    {
        var graph = TwoVertexGraph(directed: true);
        var parameters = new AlgorithmParameters("khong-co", "t");

        var ex = Assert.Throws<ValidationException>(() => parameters.ValidateFor(graph, AlgorithmKind.Dijkstra));

        Assert.StartsWith("BR6", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR06_MissingTargetIsRejected()
    {
        var graph = TwoVertexGraph(directed: true);

        var ex = Assert.Throws<ValidationException>(
            () => new AlgorithmParameters("s").ValidateFor(graph, AlgorithmKind.AStar));

        Assert.StartsWith("BR6", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR06_SameEndpointsAllowedForShortestPath()
    {
        var graph = TwoVertexGraph(directed: true);

        new AlgorithmParameters("s", "s").ValidateFor(graph, AlgorithmKind.Dijkstra);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR06_MaxFlowRequiresDistinctEndpoints()
    {
        var graph = TwoVertexGraph(directed: true);

        var ex = Assert.Throws<ValidationException>(
            () => new AlgorithmParameters("s", "s").ValidateFor(graph, AlgorithmKind.FordFulkerson));

        Assert.StartsWith("BR6", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR05_MaxFlowRequiresDirectedGraph()
    {
        var graph = TwoVertexGraph(directed: false);

        var ex = Assert.Throws<ValidationException>(
            () => new AlgorithmParameters("s", "t").ValidateFor(graph, AlgorithmKind.FordFulkerson));

        Assert.StartsWith("BR5", ex.Message);
    }
}
