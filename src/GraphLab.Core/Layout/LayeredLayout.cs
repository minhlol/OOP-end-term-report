using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Xếp đỉnh theo mức BFS: nguồn ở trên, mỗi mức một hàng. Đồ thị không liên thông được
/// xử lý bằng cách duyệt thành phần liên thông theo thứ tự id và xếp nối tiếp thành các
/// dải riêng, nên không đỉnh nào bị bỏ lại mà không có vị trí.
/// </summary>
public sealed class LayeredLayout : ILayoutStrategy
{
    private const double RowHeight = 0.18;
    private const double Margin = 0.08;

    public string Id => "layered";

    public string DisplayName => "Phân tầng (layered)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var ids = graph.Vertices.Select(v => v.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray();

        var band = 0;
        var bands = new List<List<List<string>>>();

        foreach (var rootId in ids)
        {
            if (!visited.Add(rootId))
            {
                continue;
            }

            var levels = new List<List<string>>();
            var frontier = new List<string> { rootId };
            var levelOf = new Dictionary<string, int>(StringComparer.Ordinal) { [rootId] = 0 };

            while (frontier.Count > 0)
            {
                levels.Add(frontier);
                var next = new List<string>();
                foreach (var id in frontier)
                {
                    var vertex = graph.GetVertex(id);
                    foreach (var (_, neighbour) in graph.Neighbours(vertex))
                    {
                        if (levelOf.ContainsKey(neighbour.Id))
                        {
                            continue;
                        }

                        levelOf[neighbour.Id] = levels.Count;
                        visited.Add(neighbour.Id);
                        next.Add(neighbour.Id);
                    }
                }

                next.Sort(StringComparer.Ordinal);
                frontier = next;
            }

            bands.Add(levels);
            band++;
        }

        var bandCount = Math.Max(bands.Count, 1);
        var bandWidth = 1.0 / bandCount;

        for (var b = 0; b < bands.Count; b++)
        {
            var levels = bands[b];
            var maxLevels = Math.Max(levels.Count, 1);

            for (var l = 0; l < levels.Count; l++)
            {
                var row = levels[l];
                var y = levels.Count == 1
                    ? 0.5
                    : Margin + ((1.0 - (2 * Margin)) * l / Math.Max(maxLevels - 1, 1));

                for (var i = 0; i < row.Count; i++)
                {
                    var x = (b * bandWidth) + (bandWidth * (i + 0.5) / row.Count);

                    // Trục y hướng xuống khi vẽ, nên mức 0 (nguồn) phải có y nhỏ nhất.
                    positions[row[i]] = (x, y);
                }
            }
        }

        return new LayoutResult(Id, positions);
    }
}
