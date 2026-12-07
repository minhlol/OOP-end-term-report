using System.Collections.Generic;

namespace GraphLab.Core.Model;

/// <summary>Kết quả của một lần chạy luồng cực đại.</summary>
public sealed class MaxFlowRun : AlgorithmRun
{
    public MaxFlowRun(
        AlgorithmParameters parameters,
        int stepCount,
        double maxFlow,
        IReadOnlyList<Augmentation> augmentations,
        MinimumCut cut)
        : base(parameters, stepCount)
    {
        MaxFlow = maxFlow;
        Augmentations = augmentations;
        Cut = cut;
    }

    public double MaxFlow { get; }

    public IReadOnlyList<Augmentation> Augmentations { get; }

    public MinimumCut Cut { get; }

    public override string Summary =>
        $"Luồng cực đại {Parameters.SourceId} → {Parameters.TargetId} = {MaxFlow}; " +
        $"{Augmentations.Count} đường tăng luồng, min-cut = {Cut.Capacity}";
}
