namespace GraphLab.Core.Model;

/// <summary>Kết quả của một lần chạy tìm đường (Dijkstra hoặc A*).</summary>
public sealed class ShortestPathRun : AlgorithmRun
{
    public ShortestPathRun(
        AlgorithmParameters parameters,
        int stepCount,
        GraphPath path,
        int settledCount,
        int expandedCount)
        : base(parameters, stepCount)
    {
        Path = path;
        SettledCount = settledCount;
        ExpandedCount = expandedCount;
    }

    public GraphPath Path { get; }

    /// <summary>Số đỉnh đã chốt (lấy khỏi hàng đợi với nhãn cuối cùng).</summary>
    public int SettledCount { get; }

    /// <summary>Số đỉnh đã lấy khỏi hàng đợi, kể cả những lần lấy trùng (lazy deletion).</summary>
    public int ExpandedCount { get; }

    public override string Summary =>
        Path.IsEmpty
            ? $"Không có đường từ {Parameters.SourceId} tới {Parameters.TargetId}"
            : $"Chi phí {Parameters.SourceId} → {Parameters.TargetId} = {Path.TotalCost}; " +
              $"chốt {SettledCount} đỉnh, {StepCount} bước";
}
