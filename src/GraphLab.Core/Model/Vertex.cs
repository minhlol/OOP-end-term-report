using System;

namespace GraphLab.Core.Model;

/// <summary>
/// Đỉnh của đồ thị. Hai hệ toạ độ được giữ tách biệt có chủ đích:
/// <see cref="AlgorithmicX"/>/<see cref="AlgorithmicY"/> là dữ liệu của bài toán
/// (dùng cho heuristic của A*), bất biến sau khi nạp; toạ độ hiển thị nằm ở
/// <c>LayoutResult</c> và do <c>ILayoutStrategy</c> sinh ra.
/// </summary>
public sealed class Vertex
{
    public Vertex(string id, string? label = null, double? algorithmicX = null, double? algorithmicY = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Id đỉnh không được rỗng.", nameof(id));
        }

        // Id bị dùng để sinh id cạnh dạng "<from>-><to>" và làm khoá trong tệp CSV,
        // nên các ký tự phân tách phải bị cấm để id luôn đọc ngược được duy nhất.
        if (id.Contains("->", StringComparison.Ordinal) || id.Contains(',', StringComparison.Ordinal))
        {
            throw new ArgumentException(
                $"Id đỉnh '{id}' không được chứa \"->\" hoặc ',' (ký tự phân tách của id cạnh / tệp CSV).",
                nameof(id));
        }

        Id = id;
        Label = string.IsNullOrWhiteSpace(label) ? id : label;
        AlgorithmicX = algorithmicX;
        AlgorithmicY = algorithmicY;
    }

    public string Id { get; }

    public string Label { get; }

    public double? AlgorithmicX { get; }

    public double? AlgorithmicY { get; }

    public bool HasAlgorithmicCoordinates => AlgorithmicX.HasValue && AlgorithmicY.HasValue;

    public override string ToString() => $"{Id} ({Label})";
}
