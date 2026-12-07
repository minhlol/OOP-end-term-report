using System.Collections.Generic;
using System.Linq;

namespace GraphLab.Core.Algorithms;

/// <summary>Chọn heuristic theo id — cùng khuôn với <see cref="AlgorithmFactory"/>.</summary>
public static class HeuristicFactory
{
    public static IHeuristic Create(string? id) => (id ?? "zero").ToLowerInvariant() switch
    {
        "zero" or "" => new ZeroHeuristic(),
        "euclid" or "euclidean" => new EuclideanHeuristic(),
        _ => new ZeroHeuristic(),
    };

    public static IReadOnlyList<string> SupportedIds { get; } = new[] { "zero", "euclid" };
}
