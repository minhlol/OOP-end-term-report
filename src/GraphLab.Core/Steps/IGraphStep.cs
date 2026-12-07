namespace GraphLab.Core.Steps;

/// <summary>
/// Một bước hoàn tác được (mẫu Command). <see cref="Apply"/> đưa trạng thái về "sau",
/// <see cref="Undo"/> đưa về "trước" — mỗi bước tự giữ đúng dữ liệu cần khôi phục,
/// nên không có phép tính ngược nào được suy ra lúc hoàn tác (BR10).
/// </summary>
public interface IGraphStep
{
    string Description { get; }

    void Apply();

    void Undo();
}
