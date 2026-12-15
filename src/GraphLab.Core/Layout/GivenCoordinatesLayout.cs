using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Bố trí theo <b>toạ độ đã ghi trên đỉnh</b> (<see cref="Vertex.AlgorithmicX"/> /
/// <see cref="Vertex.AlgorithmicY"/>) — bố trí đã cho sẵn của đồ thị. Lưới giữ đúng dáng
/// lưới vuông, bản đồ đường bộ giữ đúng dáng bản đồ, mạng luồng giữ đúng hình vẽ gốc;
/// không có lực nào bẻ hình nữa.
/// <para>
/// Đây là bố trí chuẩn của graph drawing khi đầu vào <em>đã</em> kèm toạ độ (given
/// embedding). Khi có toạ độ, dùng thẳng chúng chính xác hơn mọi phương án suy ra từ
/// topology: số giao cắt bằng 0 trên lưới và độ dài cạnh gần như đều.
/// </para>
/// <para>
/// Nếu không phải mọi đỉnh đều có toạ độ thì không thể đặt đủ đỉnh bằng toạ độ — khi đó uỷ
/// quyền cho <see cref="ForceDirectedLayout"/> để không đỉnh nào bị bỏ lại.
/// </para>
/// </summary>
public sealed class GivenCoordinatesLayout : ILayoutStrategy
{
    private const double Margin = 0.06;

    public string Id => "coordinates";

    public string DisplayName => "Theo toạ độ (coordinates)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        if (graph.Vertices.Count == 0)
        {
            return new LayoutResult(Id, new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal));
        }

        if (!graph.Vertices.All(v => v.HasAlgorithmicCoordinates))
        {
            return new ForceDirectedLayout().Compute(graph);
        }

        var ids = graph.Vertices.Select(v => v.Id).ToArray();
        var xs = ids.Select(id => graph.GetVertex(id).AlgorithmicX!.Value).ToArray();
        var ys = ids.Select(id => graph.GetVertex(id).AlgorithmicY!.Value).ToArray();

        var positions = LayoutRefinement.NormalizeUniform(ids, xs, ys, Margin);
        positions = LayoutRefinement.SpaceOut(positions, LayoutRefinement.DefaultMinDistance, Margin);

        return new LayoutResult(Id, positions);
    }
}
