using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Bố trí theo lưới đều: số cột là căn bậc hai của số đỉnh, làm tròn lên. Dùng cho đồ thị
/// không có cấu trúc hình học rõ ràng, khi cả vòng tròn và phân tầng đều cho hình khó đọc.
/// Tất định: chỉ phụ thuộc thứ tự id.
/// </summary>
public sealed class GridLayout : ILayoutStrategy
{
    private const double Margin = 0.08;

    public string Id => "grid";

    public string DisplayName => "Lưới đều (grid)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var ids = graph.Vertices.Select(v => v.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray();
        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
        var columns = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(Math.Max(ids.Length, 1))));
        var rows = Math.Max(1, (int)Math.Ceiling(ids.Length / (double)columns));
        var usable = 1.0 - (2 * Margin);

        for (var i = 0; i < ids.Length; i++)
        {
            var row = i / columns;
            var column = i % columns;
            var x = columns == 1 ? 0.5 : Margin + (usable * column / (columns - 1));
            var y = rows == 1 ? 0.5 : Margin + (usable * row / (rows - 1));
            positions[ids[i]] = (x, y);
        }

        return new LayoutResult(Id, positions);
    }
}
