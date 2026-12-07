using System.IO;
using System.Linq;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Persistence;

public class JsonRepositoryTests
{
    private readonly CsvGraphRepository _csv = new();
    private readonly JsonGraphRepository _json = new();

    [Fact]
    [Trait("Owner", "Minh")]
    public void Load_SampleFlowDirected_YieldsFlowEdges()
    {
        var graph = _csv.Load(TestData.Path("flow-directed.csv"));

        Assert.True(graph.IsDirected);
        Assert.Equal(6, graph.VertexCount);
        Assert.Equal(10, graph.EdgeCount);
        Assert.All(graph.Edges, e => Assert.IsType<FlowEdge>(e));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR11_JsonRoundTripPreservesGraph()
    {
        var original = _csv.Load(TestData.Path("flow-directed.csv"));
        var path = TestData.TempFile(".json");

        try
        {
            _json.Save(original, path);
            var reloaded = _json.Load(path);

            Assert.Equal(original.Name, reloaded.Name);
            Assert.Equal(original.IsDirected, reloaded.IsDirected);
            Assert.Equal(original.Vertices.Select(v => v.Id), reloaded.Vertices.Select(v => v.Id));

            foreach (var edge in original.Edges)
            {
                var flow = Assert.IsType<FlowEdge>(edge);
                var round = Assert.IsType<FlowEdge>(reloaded.Edges.Single(e => e.Id == edge.Id));
                Assert.Equal(flow.Weight, round.Weight, 6);
                Assert.Equal(flow.Capacity, round.Capacity, 6);
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR11_CsvToJsonThenBack_PreservesGraph()
    {
        var original = _csv.Load(TestData.Path("small-weighted.csv"));
        var json = TestData.TempFile(".json");
        var csv = TestData.TempFile(".csv");

        try
        {
            _json.Save(original, json);
            _csv.Save(_json.Load(json), csv);
            var fromCsv = _csv.Load(csv);

            Assert.Equal(original.VertexCount, fromCsv.VertexCount);
            Assert.Equal(original.EdgeCount, fromCsv.EdgeCount);
            Assert.Equal(original.IsDirected, fromCsv.IsDirected);
            Assert.Equal(
                original.Vertices.Select(v => (v.Id, v.AlgorithmicX, v.AlgorithmicY)),
                fromCsv.Vertices.Select(v => (v.Id, v.AlgorithmicX, v.AlgorithmicY)));
        }
        finally
        {
            File.Delete(json);
            File.Delete(csv);
        }
    }
}
