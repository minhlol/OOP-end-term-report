using System;
using System.Collections.Generic;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Ánh xạ id sang cài đặt (Simple Factory idiom). Thêm thuật toán mới = thêm một lớp và
/// một nhánh ở đây; UI, CLI và test cũ không phải sửa.
/// </summary>
public static class AlgorithmFactory
{
    public static IGraphAlgorithm Create(string id, string? heuristicId = null) =>
        (id ?? string.Empty).ToLowerInvariant() switch
        {
            "dijkstra" => new DijkstraAlgorithm(),
            "astar" or "a*" => new AStarAlgorithm(HeuristicFactory.Create(heuristicId)),
            "ford-fulkerson" or "fordfulkerson" or "maxflow" => new FordFulkersonAlgorithm(),
            var other => throw new ArgumentException($"Không có thuật toán '{other}'.", nameof(id)),
        };

    public static IReadOnlyList<string> SupportedIds { get; } =
        new[] { "dijkstra", "astar", "ford-fulkerson" };
}
