using GraphLab.Core.Model;

namespace GraphLab.Core.Model;

/// <summary>
/// Kết quả một lần chạy: phần chung (tham số, số bước) và phần riêng do lớp con khai.
/// Cây kế thừa này là chỗ thể hiện đa hình ở tầng kết quả: nơi nhận chỉ cần
/// <see cref="AlgorithmRun"/> là hiển thị được mọi loại kết quả.
/// </summary>
public abstract class AlgorithmRun
{
    protected AlgorithmRun(AlgorithmParameters parameters, int stepCount)
    {
        Parameters = parameters;
        StepCount = stepCount;
    }

    public AlgorithmParameters Parameters { get; }

    public int StepCount { get; }

    public abstract string Summary { get; }
}
