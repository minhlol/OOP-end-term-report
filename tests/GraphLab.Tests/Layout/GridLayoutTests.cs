using System;
using System.Linq;
using GraphLab.Core.Layout;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Layout;

/// <summary>
/// Ca kiểm thử của phần mở rộng <see cref="GridLayout"/>. Tệp mới, không sửa ca nào cũ —
/// đó là điểm cần chứng minh khi trình diễn mở rộng: thêm một bố trí không phải sửa
/// kiểm thử cũ.
/// </summary>
public class GridLayoutTests
{
    private static Graph Load(string file) => new CsvGraphRepository().Load(TestData.Path(file));

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Grid_FactoryCreatesItFromId()
    {
        Assert.IsType<GridLayout>(LayoutFactory.Create("grid"));
        Assert.Contains("grid", LayoutFactory.SupportedIds);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Grid_PlacesEveryVertexDistinctlyInsideBounds()
    {
        var graph = Load("small-weighted.csv");

        var layout = new GridLayout().Compute(graph);

        Assert.Equal(graph.VertexCount, layout.Positions.Count);
        Assert.Equal(graph.VertexCount, layout.Positions.Values.Distinct().Count());
        Assert.All(layout.Positions.Values, p =>
        {
            Assert.InRange(p.X, 0.0, 1.0);
            Assert.InRange(p.Y, 0.0, 1.0);
        });
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Grid_IsDeterministic()
    {
        var graph = Load("grid-consistent.csv");

        var first = new GridLayout().Compute(graph);
        var second = new GridLayout().Compute(graph);

        foreach (var id in first.Positions.Keys)
        {
            Assert.Equal(first.Positions[id], second.Positions[id]);
        }
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Grid_HandlesSingleVertexWithoutDividingByZero()
    {
        var graph = new Graph("mot-dinh", isDirected: false);
        graph.AddVertex("a");

        var layout = new GridLayout().Compute(graph);

        var position = layout.PositionOf("a");
        Assert.Equal(0.5, position.X, 6);
        Assert.Equal(0.5, position.Y, 6);
        _ = Math.Sqrt(1);
    }
}
