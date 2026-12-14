using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;
using GraphLab.Core.Rendering;
using Xunit;

namespace GraphLab.Tests.Rendering;

public class RenderingGeometryTests
{
    private static readonly Dictionary<string, Vector2> Positions = new()
    {
        ["a"] = new Vector2(100, 100),
        ["b"] = new Vector2(400, 100),
    };

    private static Vector2 PositionOf(Vertex vertex) => Positions[vertex.Id];

    [Fact]
    [Trait("Owner", "Minh")]
    public void SingleEdgeBetweenTwoVerticesIsAStraightLineTrimmedAtBothRims()
    {
        var graph = new Graph("g", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("e1", a, b, 4));

        var curve = EdgeCurveBuilder.Build(graph, PositionOf, vertexRadius: 17)["e1"];

        Assert.Equal(CurveKind.Line, curve.Kind);
        Assert.Equal(117, curve.Start.X, 6);
        Assert.Equal(383, curve.End.X, 6);
        Assert.Equal(250, curve.PointAt(0.5).X, 6);
        Assert.Equal(100, curve.PointAt(0.5).Y, 6);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void ParallelEdgesCurveToOppositeSidesSoBothStayVisible()
    {
        var graph = new Graph("g", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("e1", a, b, 4));
        graph.AddEdge(new WeightedEdge("e2", a, b, 9));

        var curves = EdgeCurveBuilder.Build(graph, PositionOf, vertexRadius: 17);
        var firstMid = curves["e1"].PointAt(0.5);
        var secondMid = curves["e2"].PointAt(0.5);

        Assert.Equal(CurveKind.Curved, curves["e1"].Kind);
        Assert.Equal(CurveKind.Curved, curves["e2"].Kind);
        Assert.NotEqual(firstMid.Y, secondMid.Y, 6);
        Assert.Equal(EdgeCurveBuilder.DefaultParallelSpacing, System.Math.Abs(firstMid.Y - secondMid.Y), 6);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void SelfLoopLeavesAndReturnsToTheSameVertexAboveItsCentre()
    {
        var graph = new Graph("g", isDirected: true);
        var a = graph.AddVertex("a");
        graph.AddEdge(new WeightedEdge("loop", a, a, 3));

        var loop = EdgeCurveBuilder.Build(graph, PositionOf, vertexRadius: 17)["loop"];

        Assert.Equal(CurveKind.SelfLoop, loop.Kind);
        Assert.NotEqual(loop.Start.X, loop.End.X, 6);
        Assert.True(loop.PointAt(0.5).Y < 100 - 17, "vòng phải nằm phía trên đỉnh");
        Assert.True(loop.Start.X < 100 && loop.End.X > 100, "hai đầu vòng phải nằm hai bên đỉnh");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void TangentIsAlwaysAUnitVectorSoArrowheadsKeepTheirSize()
    {
        var graph = new Graph("g", isDirected: true);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("e1", a, b, 1));
        graph.AddEdge(new WeightedEdge("e2", a, b, 2));

        foreach (var curve in EdgeCurveBuilder.Build(graph, PositionOf, vertexRadius: 17).Values)
        {
            foreach (var t in new[] { 0.0, 0.25, 0.5, 0.75, 1.0 })
            {
                Assert.Equal(1, curve.TangentAt(t).Length, 6);
            }
        }
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void DegenerateVectorDoesNotProduceNaN()
    {
        var zero = Vector2.Zero.Normalized();

        Assert.Equal(0, zero.X);
        Assert.Equal(0, zero.Y);
        Assert.False(double.IsNaN(zero.X) || double.IsNaN(zero.Y));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void LabelPlacementSkipsCandidateThatWouldOverlap()
    {
        var occupied = new List<LabelBox> { new(40, 40, 20, 20) };
        var candidates = new[] { new Vector2(50, 50), new Vector2(150, 50) };

        var chosen = LabelLayout.Place(candidates, 24, 14, occupied);

        Assert.Equal(1, chosen);
        Assert.Equal(2, occupied.Count);
        Assert.False(LabelLayout.Collides(occupied[1], occupied.Take(1).ToList()));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void LabelPlacementStillPlacesWhenEveryCandidateIsTaken()
    {
        var occupied = new List<LabelBox> { new(0, 0, 1000, 1000) };
        var candidates = new[] { new Vector2(50, 50), new Vector2(60, 60) };

        var chosen = LabelLayout.Place(candidates, 24, 14, occupied);

        Assert.Equal(0, chosen);
        Assert.Equal(2, occupied.Count);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void ViewportTransformRoundTripsBetweenWorldAndScreen()
    {
        var transform = new ViewportTransform(1.7, 23, -11);

        var screen = transform.ToScreen(0.42, 0.8, 900, 600);
        var world = transform.ToWorld(screen, 900, 600);

        Assert.Equal(0.42, world.X, 9);
        Assert.Equal(0.8, world.Y, 9);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void ZoomKeepsTheWorldPointUnderTheCursorFixed()
    {
        var transform = ViewportTransform.Identity;
        var anchor = new Vector2(310, 220);
        var before = transform.ToWorld(anchor, 900, 600);

        var zoomed = transform.ZoomAt(2.5, anchor, 900, 600);
        var after = zoomed.ToWorld(anchor, 900, 600);

        Assert.Equal(before.X, after.X, 9);
        Assert.Equal(before.Y, after.Y, 9);
        Assert.Equal(2.5, zoomed.Scale, 9);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void ZoomIsClampedSoLabelsNeverCollapseOrExplode()
    {
        var transform = ViewportTransform.Identity;

        var tooFar = transform.ZoomAt(1000, new Vector2(10, 10), 900, 600);
        var tooClose = transform.ZoomAt(0.0001, new Vector2(10, 10), 900, 600);

        Assert.Equal(ViewportTransform.MaxScale, tooFar.Scale, 9);
        Assert.Equal(ViewportTransform.MinScale, tooClose.Scale, 9);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FitPlacesEveryVertexInsideTheMargin()
    {
        var positions = new Dictionary<string, (double X, double Y)>
        {
            ["a"] = (0.0, 0.0),
            ["b"] = (1.0, 1.0),
        };

        var transform = ViewportTransform.Fit(positions, 400, 300, margin: 48);

        var topLeft = transform.ToScreen(0, 0, 400, 300);
        var bottomRight = transform.ToScreen(1, 1, 400, 300);

        Assert.True(topLeft.X >= 47.999, $"trái {topLeft.X}");
        Assert.True(topLeft.Y >= 47.999, $"trên {topLeft.Y}");
        Assert.True(bottomRight.X <= 352.001, $"phải {bottomRight.X}");
        Assert.True(bottomRight.Y <= 252.001, $"dưới {bottomRight.Y}");
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void FitOfAnEmptyGraphIsIdentity()
    {
        var transform = ViewportTransform.Fit(new Dictionary<string, (double X, double Y)>(), 400, 300);

        Assert.Equal(1, transform.Scale, 9);
    }
}
