using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Xếp đỉnh trên một vòng tròn theo thứ tự id. Đơn giản, tất định, và luôn cho mọi đỉnh
/// một vị trí khác nhau — kể cả đồ thị không liên thông.
/// </summary>
public sealed class RadialLayout : ILayoutStrategy
{
    public string Id => "radial";

    public string DisplayName => "Vòng tròn (radial)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var ids = graph.Vertices.Select(v => v.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray();
        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
        var n = ids.Length;

        for (var i = 0; i < n; i++)
        {
            // Bắt đầu từ đỉnh trên cùng và đi theo chiều kim đồng hồ.
            var angle = (2 * Math.PI * i / Math.Max(n, 1)) + (Math.PI / 2);
            positions[ids[i]] = (
                0.5 + (0.45 * Math.Cos(angle)),
                0.5 + (0.45 * Math.Sin(angle)));
        }

        return new LayoutResult(Id, positions);
    }
}
