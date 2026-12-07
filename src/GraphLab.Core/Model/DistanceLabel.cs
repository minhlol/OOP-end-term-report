using System;

namespace GraphLab.Core.Model;

/// <summary>
/// Nhãn của một đỉnh trong lúc tìm kiếm: <c>G</c> là chi phí đã biết,
/// <c>F = G + H</c> là khoá ưu tiên của A*, <see cref="Predecessor"/> dựng lại đường đi.
/// Đây là trạng thái của một lần chạy, không thuộc đồ thị đã nạp.
/// </summary>
public sealed class DistanceLabel
{
    public DistanceLabel(Vertex vertex)
    {
        Vertex = vertex ?? throw new ArgumentNullException(nameof(vertex));
        G = double.PositiveInfinity;
        F = double.PositiveInfinity;
    }

    public Vertex Vertex { get; }

    public double G { get; set; }

    public double F { get; set; }

    public Vertex? Predecessor { get; set; }

    public bool IsSettled { get; set; }

    public bool IsReached => !double.IsPositiveInfinity(G);

    public override string ToString() => $"{Vertex.Id}: g={G}, f={F}";
}
