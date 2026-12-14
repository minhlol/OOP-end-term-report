using System.Linq;
using GraphLab.Core.Algorithms;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Core.Steps;
using GraphLab.Tests.TestSupport;
using Xunit;

namespace GraphLab.Tests.Algorithms;

public class AStarTests
{
    // Cặp 00 → 04 trên lưới 5x4: đích cùng hàng với nguồn, nên các đỉnh ở hàng dưới
    // buộc phải đi vòng và có f > chi phí tối ưu — đó là lúc A* cắt được đỉnh.
    private const string Source = "00";
    private const string Target = "04";
    private const double OptimalCost = 400;

    private static StepRecorder NewRecorder() => new(new VisualizationState());

    private static Graph LoadGrid(string file) =>
        new CsvGraphRepository().Load(TestData.Path(file));

    [Fact]
    [Trait("Owner", "Hùng")]
    public void AStar_MatchesDijkstraOnConsistentGrid()
    {
        var graph = LoadGrid("grid-consistent.csv");
        var parameters = new AlgorithmParameters(Source, Target, "euclid");

        var astar = (ShortestPathRun)new AStarAlgorithm(new EuclideanHeuristic())
            .Solve(graph, parameters, NewRecorder());
        var dijkstra = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, parameters, NewRecorder());

        Assert.Equal(OptimalCost, astar.Path.TotalCost, 6);
        Assert.Equal(dijkstra.Path.TotalCost, astar.Path.TotalCost, 6);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void AStar_SettlesFewerVerticesThanDijkstra()
    {
        var graph = LoadGrid("grid-consistent.csv");
        var parameters = new AlgorithmParameters(Source, Target, "euclid");

        var astar = (ShortestPathRun)new AStarAlgorithm(new EuclideanHeuristic())
            .Solve(graph, parameters, NewRecorder());
        var dijkstra = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, parameters, NewRecorder());

        Assert.True(
            astar.SettledCount < dijkstra.SettledCount,
            $"A* chốt {astar.SettledCount}, Dijkstra chốt {dijkstra.SettledCount}: A* phải cắt được đỉnh.");
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void AStar_WithZeroHeuristicMatchesDijkstra()
    {
        var graph = new CsvGraphRepository().Load(TestData.Path("small-weighted.csv"));
        var parameters = new AlgorithmParameters("A", "E");

        var astar = (ShortestPathRun)new AStarAlgorithm(new ZeroHeuristic())
            .Solve(graph, parameters, NewRecorder());
        var dijkstra = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(graph, parameters, NewRecorder());

        Assert.Equal(dijkstra.Path.TotalCost, astar.Path.TotalCost, 6);
        Assert.Equal(dijkstra.SettledCount, astar.SettledCount);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR07_EuclideanHeuristicRejectsInconsistentGeometry()
    {
        var graph = LoadGrid("grid-inconsistent.csv");

        var ex = Assert.Throws<ValidationException>(
            () => new AStarAlgorithm(new EuclideanHeuristic())
                .Solve(graph, new AlgorithmParameters(Source, Target, "euclid"), NewRecorder()));

        Assert.StartsWith("BR7", ex.Message);

        // Thông điệp phải vừa một dòng thanh trạng thái: nêu số cạnh vi phạm và cách chạy tiếp.
        Assert.Contains("31 cạnh", ex.Message);
        Assert.Contains("heuristic zero", ex.Message);
        Assert.Contains("cạnh khác", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR07_EuclideanHeuristicRejectsMissingCoordinates()
    {
        var graph = new Graph("khong-toa-do", isDirected: false);
        var a = graph.AddVertex("a");
        var b = graph.AddVertex("b");
        graph.AddEdge(new WeightedEdge("e1", a, b, 1));

        var ex = Assert.Throws<ValidationException>(
            () => new AStarAlgorithm(new EuclideanHeuristic())
                .Solve(graph, new AlgorithmParameters("a", "b", "euclid"), NewRecorder()));

        Assert.StartsWith("BR7", ex.Message);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR07_RejectionHappensBeforeAnyStepIsRecorded()
    {
        var graph = LoadGrid("grid-inconsistent.csv");
        var recorder = NewRecorder();

        Assert.Throws<ValidationException>(
            () => new AStarAlgorithm(new EuclideanHeuristic())
                .Solve(graph, new AlgorithmParameters(Source, Target, "euclid"), recorder));

        // Không có phương án dự phòng: hình học sai thì không chạy gì cả,
        // nên không thể có một lần "A* với Euclid" thực chất chạy bằng h = 0.
        Assert.Equal(0, recorder.Count);
        Assert.Empty(recorder.State.Vertices);
        Assert.Null(recorder.State.GetMetric("Chi phí"));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void BR07_ConsistentGridPassesValidation()
    {
        var graph = LoadGrid("grid-consistent.csv");
        var heuristic = new EuclideanHeuristic();

        heuristic.ValidateFor(graph);

        Assert.All(graph.Vertices, v => Assert.True(v.HasAlgorithmicCoordinates));
        Assert.All(graph.Edges, e => Assert.True(e.Weight >= heuristic.Estimate(e.From, e.To) - 1e-9));
    }
}
