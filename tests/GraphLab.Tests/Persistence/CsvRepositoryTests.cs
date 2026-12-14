using System.IO;
using System.Linq;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Persistence;

public class CsvRepositoryTests
{
    private readonly CsvGraphRepository _repo = new();

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR08_MalformedWeightReportsLineNumber()
    {
        var ex = Assert.Throws<ValidationException>(() => _repo.Load(TestData.Path("malformed.csv")));

        var issue = Assert.Single(ex.Issues);
        Assert.Equal(5, issue.Line);
        Assert.Contains("không phải số", issue.Message);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR08_VertexBeforeGraphHeaderReportsLineNumber()
    {
        var path = TestData.TempFile();
        try
        {
            File.WriteAllText(path, "vertex,a,A,0,0\n");

            var ex = Assert.Throws<ValidationException>(() => _repo.Load(path));

            Assert.Equal(1, Assert.Single(ex.Issues).Line);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void Load_SampleSmallWeighted_HasExpectedShape()
    {
        var graph = _repo.Load(TestData.Path("small-weighted.csv"));

        Assert.Equal("small-weighted", graph.Name);
        Assert.False(graph.IsDirected);
        Assert.Equal(5, graph.VertexCount);
        Assert.Equal(6, graph.EdgeCount);
        Assert.True(graph.GetVertex("A").HasAlgorithmicCoordinates);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void ParallelEdgesBetweenSamePairGetDistinctIds()
    {
        var path = TestData.TempFile();
        try
        {
            File.WriteAllText(path,
                "graph,song-song,UNDIRECTED\n" +
                "vertex,A,A,0,0\n" +
                "vertex,B,B,100,0\n" +
                "edge,A,B,4\n" +
                "edge,A,B,-1.5\n");

            var graph = _repo.Load(path);

            Assert.Equal(2, graph.EdgeCount);
            Assert.Equal(new[] { "A->B", "A->B#2" }, graph.Edges.Select(e => e.Id));
            Assert.Equal(-1.5, graph.Edges[1].Weight);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR11_CsvRoundTripPreservesGraph()
    {
        var original = _repo.Load(TestData.Path("small-weighted.csv"));
        var first = TestData.TempFile();
        var second = TestData.TempFile();

        try
        {
            _repo.Save(original, first);
            var reloaded = _repo.Load(first);
            _repo.Save(reloaded, second);

            Assert.Equal(File.ReadAllText(first), File.ReadAllText(second));
            Assert.Equal(original.VertexCount, reloaded.VertexCount);
            Assert.Equal(original.EdgeCount, reloaded.EdgeCount);
            Assert.Equal(original.IsDirected, reloaded.IsDirected);
        }
        finally
        {
            File.Delete(first);
            File.Delete(second);
        }
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void AllSampleDatasetsLoad_ExceptTheDeliberatelyBrokenOne()
    {
        var dir = System.IO.Path.GetDirectoryName(TestData.Path("small-weighted.csv"))!;
        var files = Directory.GetFiles(dir, "*.csv");

        Assert.True(files.Length >= 11, $"phải còn đủ bộ mẫu, thấy {files.Length} tệp");

        foreach (var file in files)
        {
            var name = System.IO.Path.GetFileName(file);
            if (name == "malformed.csv")
            {
                Assert.Throws<ValidationException>(() => _repo.Load(file));
                continue;
            }

            var graph = _repo.Load(file);
            Assert.True(graph.VertexCount > 0, $"{name} phải có ít nhất một đỉnh");
        }
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void SampleParallelAndSelfLoop_HaveDistinctIds()
    {
        var graph = _repo.Load(TestData.Path("parallel-loop.csv"));

        Assert.Equal(
            new[] { "A->B", "A->B#2", "B->C", "C->C", "A->C" },
            graph.Edges.Select(e => e.Id));

        var loop = graph.Edges.Single(e => e.Id == "C->C");
        Assert.Equal(loop.From.Id, loop.To.Id);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void SampleWithoutCoordinates_HasNoAlgorithmicCoordinates()
    {
        var graph = _repo.Load(TestData.Path("no-coords.csv"));

        Assert.Equal(4, graph.VertexCount);
        Assert.All(graph.Vertices, v => Assert.False(v.HasAlgorithmicCoordinates));
    }
}
