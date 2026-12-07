using System;
using GraphLab.Core.Algorithms;
using GraphLab.Core.Model;
using Xunit;

namespace GraphLab.Tests.Algorithms;

public class AlgorithmFactoryTests
{
    [Fact]
    [Trait("Owner", "Hùng")]
    public void Factory_CreatesEverySupportedAlgorithm()
    {
        Assert.IsType<DijkstraAlgorithm>(AlgorithmFactory.Create("dijkstra"));
        Assert.IsType<AStarAlgorithm>(AlgorithmFactory.Create("astar", "euclid"));
        Assert.IsType<FordFulkersonAlgorithm>(AlgorithmFactory.Create("ford-fulkerson"));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Factory_IsCaseInsensitive()
    {
        var algorithm = AlgorithmFactory.Create("DIJKSTRA");

        Assert.Equal(AlgorithmKind.Dijkstra, algorithm.Kind);
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void Factory_UnknownIdThrows()
    {
        Assert.Throws<ArgumentException>(() => AlgorithmFactory.Create("bellman-ford"));
    }

    [Fact]
    [Trait("Owner", "Hùng")]
    public void AStar_ExposesTheHeuristicItUses()
    {
        var astar = (AStarAlgorithm)AlgorithmFactory.Create("astar", "euclid");

        Assert.Contains("euclid", astar.DisplayName);
    }
}
