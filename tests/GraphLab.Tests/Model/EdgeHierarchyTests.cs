using System;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using Xunit;

namespace GraphLab.Tests.Model;

public class EdgeHierarchyTests
{
    [Theory]
    [Trait("Owner", "Minh")]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void BR03_NonFiniteWeightIsRejected(double weight)
    {
        var from = new Vertex("a");
        var to = new Vertex("b");

        var ex = Assert.Throws<ValidationException>(() => new WeightedEdge("e1", from, to, weight));

        Assert.StartsWith("BR3", ex.Message);
    }

    [Theory]
    [Trait("Owner", "Minh")]
    [InlineData(-1, "-1")]
    [InlineData(-0.5, "-0.5")]
    [InlineData(0, "0")]
    [InlineData(12.75, "12.75")]
    [InlineData(1_000_000_000_000, "1000000000000")]
    public void Weight_KeepsSignAndPrecision(double weight, string rendered)
    {
        var from = new Vertex("a");
        var to = new Vertex("b");

        var edge = new WeightedEdge("e1", from, to, weight);

        Assert.Equal(weight, edge.Weight);
        Assert.Equal(rendered, GraphLab.Core.Util.Fmt.Number(edge.Weight));
    }

    [Theory]
    [Trait("Owner", "Minh")]
    [InlineData(-0.5)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void BR04_InvalidCapacityIsRejected(double capacity)
    {
        var from = new Vertex("a");
        var to = new Vertex("b");

        var ex = Assert.Throws<ValidationException>(() => new FlowEdge("e1", from, to, 0, capacity));

        Assert.StartsWith("BR4", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void FlowEdge_IsSubstitutableWhereWeightedEdgeIsExpected()
    {
        var graph = new Graph("mang", isDirected: true);
        var s = graph.AddVertex("s");
        var t = graph.AddVertex("t");
        FlowEdge flow = new("e1", s, t, weight: 2, capacity: 5);

        graph.AddEdge(flow);

        WeightedEdge asBase = Assert.IsType<WeightedEdge>(graph.Edges[0], exactMatch: false);
        Assert.Equal(2, asBase.Weight);
        Assert.IsType<FlowEdge>(asBase);
        Assert.IsAssignableFrom<GraphEdge>(flow);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void GraphEdge_BaseTypeCarriesOnlyIdentityAndEndpoints()
    {
        var from = new Vertex("a");
        var to = new Vertex("b");
        GraphEdge edge = new WeightedEdge("e1", from, to, 7);

        Assert.Equal("e1", edge.Id);
        Assert.Same(from, edge.From);
        Assert.Same(to, edge.To);
    }
}
