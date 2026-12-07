using System;
using System.IO;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using GraphLab.Core.Services;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Service;

public class GraphServiceTests
{
    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR09_FailedLoadKeepsPreviousGraphIntact()
    {
        var service = new GraphService();
        var loaded = service.Load(TestData.Path("small-weighted.csv"));

        Assert.Throws<ValidationException>(() => service.Load(TestData.Path("malformed.csv")));

        Assert.Same(loaded, service.Current);
        Assert.Equal("small-weighted", service.Current.Name);
        Assert.Equal(5, service.Current.VertexCount);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR09_FailedLoadDoesNotCorruptEmptyState()
    {
        var service = new GraphService();
        var initial = service.Current;

        Assert.Throws<ValidationException>(() => service.Load(TestData.Path("malformed.csv")));

        Assert.Same(initial, service.Current);
        Assert.Equal(0, service.Current.VertexCount);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Load_ReplacesCurrentGraphOnSuccess()
    {
        var service = new GraphService();

        service.Load(TestData.Path("flow-directed.csv"));

        Assert.Equal("flow-network", service.Current.Name);
        Assert.True(service.Current.IsDirected);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Save_SelectsRepositoryByExtension()
    {
        var service = new GraphService();
        service.Load(TestData.Path("small-weighted.csv"));
        var path = TestData.TempFile(".json");

        try
        {
            service.Save(path);

            Assert.True(File.Exists(path));
            Assert.StartsWith("{", File.ReadAllText(path).TrimStart());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
