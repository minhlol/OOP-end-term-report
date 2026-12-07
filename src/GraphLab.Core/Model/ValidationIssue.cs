namespace GraphLab.Core.Model;

/// <summary>
/// Một lỗi dữ liệu cụ thể. <see cref="Line"/> chỉ có giá trị khi lỗi phát sinh
/// từ tệp (BR8); lỗi do thao tác trong bộ nhớ để trống.
/// </summary>
public sealed class ValidationIssue
{
    public ValidationIssue(string message, int? line = null)
    {
        Message = message;
        Line = line;
    }

    public string Message { get; }

    public int? Line { get; }

    public override string ToString() =>
        Line is null ? Message : $"Dòng {Line}: {Message}";
}
