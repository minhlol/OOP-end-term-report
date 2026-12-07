using GraphLab.Core.Error;
using GraphLab.Core.Model;
using Xunit;

namespace GraphLab.Tests.Model;

public class GraphInvariantsTests
{
    [Fact]
    [Trait("Owner", "Minh")]
    public void BR01_EmptyGraphFailsValidation()
    {
        var graph = new Graph("rong", isDirected: false);

        var ex = Assert.Throws<ValidationException>(graph.Validate);

        Assert.StartsWith("BR1", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR01_DuplicateVertexIdIsRejected()
    {
        var graph = new Graph("g", isDirected: false);
        graph.AddVertex("a");

        var ex = Assert.Throws<ValidationException>(() => graph.AddVertex("a"));

        Assert.StartsWith("BR1", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR02_DuplicateEdgeIdIsRejected()
    {
        var graph = new Graph("g", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("e1", a, b, 1));

        var ex = Assert.Throws<ValidationException>(() => graph.AddEdge(new WeightedEdge("e1", b, a, 2)));

        Assert.StartsWith("BR2", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR02_EdgeToVertexOutsideGraphIsRejected()
    {
        var graph = new Graph("g", isDirected: false);
        var a = graph.AddVertex("a");
        var stranger = new Vertex("z");

        var ex = Assert.Throws<ValidationException>(() => graph.AddEdge(new WeightedEdge("e1", a, stranger, 1)));

        Assert.StartsWith("BR2", ex.Message);
        Assert.Empty(graph.Edges);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR02_EdgeWithForeignVertexOfSameIdIsRejected()
    {
        var graph = new Graph("g", isDirected: false);
        var a = graph.AddVertex("a");
        graph.AddVertex("b");
        var foreign = new Vertex("b"); // cùng id, nhưng không phải đỉnh của đồ thị

        var ex = Assert.Throws<ValidationException>(() => graph.AddEdge(new WeightedEdge("e1", a, foreign, 1)));

        Assert.StartsWith("BR2", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void Neighbours_UndirectedGraphYieldsBothDirections()
    {
        var graph = new Graph("g", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("e1", a, b, 3));

        var fromB = Assert.Single(graph.Neighbours(b));

        Assert.Equal("a", fromB.Next.Id);
        Assert.Equal(3, fromB.Edge.Weight);
    }
}
