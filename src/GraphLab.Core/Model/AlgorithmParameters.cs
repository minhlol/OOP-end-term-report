using GraphLab.Core.Error;

namespace GraphLab.Core.Model;

/// <summary>
/// Tham số của một lần chạy: nguồn, đích và heuristic (A*). Tự kiểm theo loại thuật
/// toán (BR6) để mỗi thuật toán không phải lặp lại phép kiểm.
/// </summary>
public sealed class AlgorithmParameters
{
    public AlgorithmParameters(string sourceId, string? targetId = null, string? heuristicId = null)
    {
        SourceId = sourceId;
        TargetId = targetId;
        HeuristicId = heuristicId;
    }

    public string SourceId { get; }

    public string? TargetId { get; }

    public string? HeuristicId { get; }

    /// <summary>
    /// BR6: nguồn và đích phải tồn tại. Tìm đường cho phép nguồn trùng đích
    /// (đường dài 0 là hợp lệ); luồng cực đại thì không.
    /// </summary>
    public void ValidateFor(Graph graph, AlgorithmKind kind)
    {
        RequireVertex(graph, SourceId, "nguồn");

        if (string.IsNullOrWhiteSpace(TargetId))
        {
            throw new ValidationException("BR6: phải chọn đỉnh đích.");
        }

        RequireVertex(graph, TargetId!, "đích");

        if (kind == AlgorithmKind.FordFulkerson)
        {
            if (SourceId == TargetId)
            {
                throw new ValidationException("BR6: luồng cực đại yêu cầu nguồn khác đích.");
            }

            // Cùng vị từ với ResidualNetwork.From — kiểm sớm để thông báo thân thiện.
            ResidualNetwork.EnsureFlowCapable(graph);
        }
    }

    private static void RequireVertex(Graph graph, string id, string role)
    {
        if (!graph.TryGetVertex(id, out _))
        {
            throw new ValidationException($"BR6: đỉnh {role} '{id}' không có trong đồ thị.");
        }
    }

    public override string ToString() =>
        $"{SourceId} → {TargetId}{(HeuristicId is null ? string.Empty : $" ({HeuristicId})")}";
}
