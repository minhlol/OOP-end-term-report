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
            Crossings(graph, layout) < Crossings(graph, naive),
            $"theo kề: {Crossings(graph, layout)} giao cắt, theo id: {Crossings(graph, naive)}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void RadialOrderingShortensEdgesComparedToOrderingById()
    {
        var graph = Load("grid-consistent.csv");
        var layout = new RadialLayout().Compute(graph);

        var naive = CircleById(graph);

        Assert.True(
            MeanEdgeLength(graph, layout) < MeanEdgeLength(graph, naive),
            $"theo kề: {MeanEdgeLength(graph, layout):0.###}, theo id: {MeanEdgeLength(graph, naive):0.###}");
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

        var meanEdge = edges.Average(e => Distance(layout, e.Item1, e.Item2));
        var meanDiagonal = diagonals.Average(d => Distance(layout, d.Item1, d.Item2));

        Assert.True(meanEdge < meanDiagonal, $"cạnh {meanEdge:0.###} vs chéo {meanDiagonal:0.###}");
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

    private static int Crossings(Graph graph, LayoutResult layout)
    {
        var edges = graph.Edges.ToArray();
        var count = 0;

        for (var i = 0; i < edges.Length; i++)
        {
            for (var j = i + 1; j < edges.Length; j++)
            {
                var (a1, a2) = (layout.PositionOf(edges[i].From.Id), layout.PositionOf(edges[i].To.Id));
                var (b1, b2) = (layout.PositionOf(edges[j].From.Id), layout.PositionOf(edges[j].To.Id));

                // Hai cạnh chung đầu mút thì không tính là cắt nhau.
                if (new[] { a1, a2 }.Intersect(new[] { b1, b2 }).Any())
                {
                    continue;
                }

                if (SegmentsCross(a1, a2, b1, b2))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static bool SegmentsCross(
        (double X, double Y) p1,
        (double X, double Y) p2,
        (double X, double Y) p3,
        (double X, double Y) p4)
    {
        double Cross((double X, double Y) o, (double X, double Y) a, (double X, double Y) b) =>
            ((a.X - o.X) * (b.Y - o.Y)) - ((a.Y - o.Y) * (b.X - o.X));

        var d1 = Cross(p3, p4, p1);
        var d2 = Cross(p3, p4, p2);
        var d3 = Cross(p1, p2, p3);
        var d4 = Cross(p1, p2, p4);

        return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0))
            && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
    }

    private static double MeanEdgeLength(Graph graph, LayoutResult layout) =>
        graph.Edges.Average(e => Distance(layout, e.From.Id, e.To.Id));

    private static double Distance(LayoutResult layout, string from, string to)
    {
        var (a, b) = (layout.PositionOf(from), layout.PositionOf(to));
        return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }
}
