namespace GraphLab.Core.Model;

/// <summary>
/// Một cung trong mạng thặng dư. Mỗi cạnh gốc sinh hai cung: cung xuôi mang sức chứa
/// dư <c>capacity - flow</c>, cung ngược mang <c>flow</c>. Sức chứa dư là trạng thái
/// của một lần chạy nên nằm ở đây, không nằm trên <see cref="FlowEdge"/>.
/// </summary>
public sealed class ResidualArc
{
    public ResidualArc(string id, Vertex from, Vertex to, bool isReverse, double residualCapacity)
    {
        Id = id;
        From = from;
        To = to;
        IsReverse = isReverse;
        ResidualCapacity = residualCapacity;
    }

    public string Id { get; }

    public Vertex From { get; }

    public Vertex To { get; }

    public bool IsReverse { get; }

    /// <summary>Sức chứa dư — giá trị duy nhất mà <c>FlowStateStep</c> hoàn tác.</summary>
    public double ResidualCapacity { get; set; }

    /// <summary>Cung đối (xuôi ↔ ngược) của cùng một cạnh gốc, dùng khi đẩy luồng.</summary>
    public ResidualArc? Twin { get; internal set; }

    public override string ToString() => $"{Id}: {ResidualCapacity}";
}
