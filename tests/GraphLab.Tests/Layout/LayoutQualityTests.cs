using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Layout;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Layout;

/// <summary>
/// Đo chất lượng hình vẽ theo đúng hai thước đo của lý thuyết graph drawing: số giao cắt
/// (crossing number) và độ dài cạnh. Chúng là số thuần trên <see cref="LayoutResult"/>, nên
/// kiểm được mà không dựng giao diện.
/// </summary>
public class LayoutQualityTests
{
    private static Graph Load(string file) => new CsvGraphRepository().Load(TestData.Path(file));

    [Fact]
    [Trait("Owner", "Minh")]
    public void RadialOrderingProducesFewerCrossingsThanOrderingById()
    {
        // Lưới 5x4: id đi theo hàng, nên thứ tự id trên vòng tròn biến mọi cạnh thành dây
        // cung dài cắt nhau. Xếp theo lượt duyệt kề thì số giao cắt phải giảm.
        var graph = Load("grid-consistent.csv");
        var layout = new RadialLayout().Compute(graph);

        var naive = CircleById(graph);

        Assert.True(
            LayoutMetrics.CrossingCount(graph, layout) < LayoutMetrics.CrossingCount(graph, naive),
            $"theo kề: {LayoutMetrics.CrossingCount(graph, layout)} giao cắt, theo id: {LayoutMetrics.CrossingCount(graph, naive)}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void RadialOrderingShortensEdgesComparedToOrderingById()
    {
        var graph = Load("grid-consistent.csv");
        var layout = new RadialLayout().Compute(graph);

        var naive = CircleById(graph);

        Assert.True(
            LayoutMetrics.MeanEdgeLength(graph, layout) < LayoutMetrics.MeanEdgeLength(graph, naive),
            $"theo kề: {LayoutMetrics.MeanEdgeLength(graph, layout):0.###}, theo id: {LayoutMetrics.MeanEdgeLength(graph, naive):0.###}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void LayeredPlacesChildrenUnderTheirOwnParent()
    {
        // Id bị chọn để "aa" đứng đầu bảng chữ cái (gốc BFS) còn hàng 2 xếp theo id sẽ là
        // [ab, zz] — ab nằm dưới p2, zz nằm dưới p1, tức hai cạnh bắt chéo. Xếp theo trọng
        // tâm thì zz phải nằm dưới p1, tức bên trái ab.
        var graph = new Graph("barycentre", isDirected: true);
        var s = graph.AddVertex("aa");
        var p1 = graph.AddVertex("p1");
        var p2 = graph.AddVertex("p2");
        var zz = graph.AddVertex("zz");
        var ab = graph.AddVertex("ab");
        graph.AddEdge(new WeightedEdge("aa->p1", s, p1, 1));
        graph.AddEdge(new WeightedEdge("aa->p2", s, p2, 1));
        graph.AddEdge(new WeightedEdge("p1->zz", p1, zz, 1));
        graph.AddEdge(new WeightedEdge("p2->ab", p2, ab, 1));

        var layout = new LayeredLayout().Compute(graph);

        var zx = layout.PositionOf("zz").X;
        var ax = layout.PositionOf("ab").X;
        Assert.True(zx < ax, $"zz.x={zx} phải nhỏ hơn ab.x={ax}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void ForceLayoutPullsAdjacentVerticesCloserThanDistantOnes()
    {
        // Vòng 4 đỉnh với id bị xáo: "a"-"z"-"m"-"b"-"a". Nếu bố trí bám đồ thị (chứ không
        // bám thứ tự id) thì cạnh phải ngắn hơn đường chéo.
        var graph = new Graph("vong", isDirected: false);
        var a = graph.AddVertex("a");
        var z = graph.AddVertex("z");
        var m = graph.AddVertex("m");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("az", a, z, 1));
        graph.AddEdge(new WeightedEdge("zm", z, m, 1));
        graph.AddEdge(new WeightedEdge("mb", m, b, 1));
        graph.AddEdge(new WeightedEdge("ba", b, a, 1));

        var layout = new ForceDirectedLayout().Compute(graph);

        var edges = new[] { ("a", "z"), ("z", "m"), ("m", "b"), ("b", "a") };
        var diagonals = new[] { ("a", "m"), ("z", "b") };

        var meanEdge = edges.Average(e => LayoutMetrics.Distance(layout, e.Item1, e.Item2));
        var meanDiagonal = diagonals.Average(d => LayoutMetrics.Distance(layout, d.Item1, d.Item2));

        Assert.True(meanEdge < meanDiagonal, $"cạnh {meanEdge:0.###} vs chéo {meanDiagonal:0.###}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void ForceLayoutOnAGridStaysAGridWhenVerticesHaveCoordinates()
    {
        // Khởi đầu bằng vòng tròn, Fruchterman–Reingold trên lưới 6×6 rơi vào cân bằng hình
        // thoi xiên: vẫn là cân bằng (mọi cạnh dài bằng nhau) nhưng hình bị bẻ lệch và sinh
        // giao cắt. Khởi đầu từ toạ độ thuật toán thì lưới giữ dáng lưới.
        var graph = Load("mesh-6x6.csv");

        var layout = new ForceDirectedLayout().Compute(graph);

        Assert.Equal(0, LayoutMetrics.CrossingCount(graph, layout));

        var lengths = graph.Edges
            .Select(e => LayoutMetrics.Distance(layout, e.From.Id, e.To.Id))
            .ToArray();
        var ratio = lengths.Max() / lengths.Min();

        Assert.True(ratio < 1.5, $"độ dài cạnh lệch quá: max/min = {ratio:0.###}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void LayoutFactoryListsExactlyTheStrategiesItCanCreate()
    {
        // Danh sách cho combo box phải khớp factory, nên thêm bố trí mới chỉ phải sửa factory:
        // nếu ai đó thêm nhánh `case` mà quên danh sách (hoặc ngược lại) thì ca này đỏ.
        Assert.NotEmpty(LayoutFactory.SupportedIds);
        Assert.Equal(LayoutFactory.SupportedIds.Count, LayoutFactory.SupportedIds.Distinct().Count());

        foreach (var id in LayoutFactory.SupportedIds)
        {
            Assert.Equal(id, LayoutFactory.Create(id).Id);
        }
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void ForceLayoutHandlesEmptyAndSingleVertexGraphs()
    {
        var empty = new Graph("rong", isDirected: false);
        Assert.Empty(new ForceDirectedLayout().Compute(empty).Positions);

        var single = new Graph("mot", isDirected: false);
        single.AddVertex("a");
        var layout = new ForceDirectedLayout().Compute(single);

        Assert.Single(layout.Positions);
        Assert.Equal((0.5, 0.5), layout.PositionOf("a"));
    }

    /// <summary>Vòng tròn cũ: đỉnh xếp theo thứ tự id, cùng bán kính với bố trí thật.</summary>
    private static LayoutResult CircleById(Graph graph)
    {
        var ids = graph.Vertices.Select(v => v.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray();
        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);

        for (var i = 0; i < ids.Length; i++)
        {
            var angle = (2 * Math.PI * i / ids.Length) + (Math.PI / 2);
            positions[ids[i]] = (0.5 + (0.45 * Math.Cos(angle)), 0.5 + (0.45 * Math.Sin(angle)));
        }

        return new LayoutResult("radial-id", positions);
    }
}
