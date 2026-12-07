using System.Collections.Generic;

namespace GraphLab.Core.Model;

/// <summary>Một đường tăng luồng: dãy đỉnh, lượng đẩy, và tổng luồng sau khi đẩy.</summary>
public sealed class Augmentation
{
    public Augmentation(IReadOnlyList<string> vertexIds, double amount, double totalAfter)
    {
        VertexIds = vertexIds;
        Amount = amount;
        TotalAfter = totalAfter;
    }

    public IReadOnlyList<string> VertexIds { get; }

    public double Amount { get; }

    public double TotalAfter { get; }

    public override string ToString() => $"+{Amount} → {TotalAfter}";
}
