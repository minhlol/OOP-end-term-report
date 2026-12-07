using System.Collections.Generic;

namespace GraphLab.Core.Model;

/// <summary>Lát cắt cực tiểu: tập đỉnh phía nguồn, phía đích và sức chứa của lát cắt.</summary>
public sealed class MinimumCut
{
    public MinimumCut(IReadOnlyList<string> sourceSide, IReadOnlyList<string> sinkSide, double capacity)
    {
        SourceSide = sourceSide;
        SinkSide = sinkSide;
        Capacity = capacity;
    }

    public IReadOnlyList<string> SourceSide { get; }

    public IReadOnlyList<string> SinkSide { get; }

    public double Capacity { get; }

    public override string ToString() =>
        $"cut = {Capacity} ({string.Join(",", SourceSide)} | {string.Join(",", SinkSide)})";
}
