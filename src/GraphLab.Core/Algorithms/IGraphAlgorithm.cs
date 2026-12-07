using GraphLab.Core.Model;
using GraphLab.Core.Steps;

namespace GraphLab.Core.Algorithms;

/// <summary>
/// Hợp đồng chung của ba thuật toán (mẫu Strategy). Mọi cài đặt nhận cùng một
/// <see cref="Graph"/>, cùng <see cref="AlgorithmParameters"/> và cùng
/// <see cref="StepRecorder"/>; nhờ vậy thêm thuật toán mới không phải sửa nơi gọi.
/// </summary>
public interface IGraphAlgorithm
{
    AlgorithmKind Kind { get; }

    string DisplayName { get; }

    AlgorithmRun Solve(Graph graph, AlgorithmParameters parameters, StepRecorder recorder);
}
