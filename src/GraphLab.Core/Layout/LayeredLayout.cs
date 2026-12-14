using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Xếp đỉnh theo mức BFS: nguồn ở trên, mỗi mức một hàng. Đồ thị không liên thông được
/// xử lý bằng cách duyệt thành phần liên thông theo thứ tự id và xếp nối tiếp thành các
/// dải riêng, nên không đỉnh nào bị bỏ lại mà không có vị trí.
/// <para>
/// Thứ tự <em>trong</em> mỗi hàng không theo id mà theo trọng tâm (barycentre): trung bình
/// vị trí của các đỉnh cha ở hàng trên. Nhờ vậy con của hai đỉnh cha đứng cạnh nhau cũng
/// đứng cạnh nhau, và số cạnh cắt nhau giữa hai hàng giảm so với xếp theo id.
/// </para>
/// </summary>
public sealed class LayeredLayout : ILayoutStrategy
{
    private const double RowHeight = 0.18;
    private const double Margin = 0.08;

    /// <summary>
    /// Khoảng cách tối thiểu giữa hai hàng (đơn vị world). Số hàng tối đa trong một cột được
    /// suy ra từ hằng này: một đồ thị chuỗi 30 tầng mà nhồi hết vào một cột thì các hình tròn
    /// sẽ chồng lên nhau, nên các tầng được chia thành nhiều cột và đi kiểu con rắn.
    /// </summary>
    private const double MinRowSpacing = 0.09;

    /// <summary>Khoảng hở giữa hai cột khi phải chia tầng thành nhiều cột, để đỉnh sát biên không chồng nhau.</summary>
    private const double ColumnGutter = 0.045;

    public string Id => "layered";

    public string DisplayName => "Phân tầng (layered)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var ids = graph.Vertices.Select(v => v.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray();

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
        }

        var maxRowsPerColumn = Math.Max(1, (int)Math.Floor((1.0 - (2 * Margin)) / MinRowSpacing) + 1);
        var columnsPerBand = bands
            .Select(levels => Math.Max(1, (int)Math.Ceiling(levels.Count / (double)maxRowsPerColumn)))
            .ToArray();
        var totalColumns = Math.Max(columnsPerBand.Sum(), 1);
        var columnWidth = 1.0 / totalColumns;

        var columnIndex = 0;
        for (var b = 0; b < bands.Count; b++)
        {
            var levels = bands[b];
            OrderByBarycentre(graph, levels);

            var columns = columnsPerBand[b];
            var rowsPerColumn = (int)Math.Ceiling(levels.Count / (double)columns);
            var firstColumn = columnIndex;
            columnIndex += columns;

            for (var l = 0; l < levels.Count; l++)
            {
                var columnLocal = l / rowsPerColumn;
                var rowInColumn = l % rowsPerColumn;
                var columnGlobal = firstColumn + columnLocal;
                var levelsInColumn = Math.Min(rowsPerColumn, levels.Count - (columnLocal * rowsPerColumn));

                // Con rắn: cột chẵn đi từ trên xuống, cột lẻ đi từ dưới lên, nên cạnh nối hai
                // cột tiếp theo nằm cùng độ cao thay vì phải nhảy chéo qua cả hình.
                var downwards = columnLocal % 2 == 0;
                var fraction = levelsInColumn <= 1 ? 0.5 : rowInColumn / (double)(levelsInColumn - 1);
                var y = Margin + ((1.0 - (2 * Margin)) * (downwards ? fraction : 1 - fraction));

                var row = levels[l];
                var gutter = totalColumns > 1 ? ColumnGutter : 0;
                var innerWidth = Math.Max(columnWidth - gutter, columnWidth / 2);
                for (var i = 0; i < row.Count; i++)
                {
                    var x = (columnGlobal * columnWidth) + (gutter / 2) + (innerWidth * (i + 0.5) / row.Count);

                    // Trục y hướng xuống khi vẽ, nên mức 0 (nguồn) phải có y nhỏ nhất.
                    positions[row[i]] = (x, y);
                }
            }
        }

        return new LayoutResult(Id, LayoutRefinement.SpaceOut(positions, LayoutRefinement.DefaultMinDistance, Margin, passes: 200));
    }

    /// <summary>
    /// Sắp lại thứ tự trong từng hàng theo trọng tâm: trung bình vị trí của các đỉnh cha ở
    /// hàng trên. Hàng 0 không đổi. Đỉnh không có cha nào ở hàng trên xuống cuối hàng và
    /// giữ thứ tự hiện có, nên thứ tự vẫn tất định.
    /// <para>
    /// Đỉnh cha được tìm bằng cách duyệt <em>xuôi</em> từ hàng trên: với đồ thị có hướng,
    /// quan hệ cha–con là cung đi ra, nên phải hỏi đỉnh cha chứ không hỏi đỉnh con.
    /// </para>
    /// </summary>
    private static void OrderByBarycentre(Graph graph, List<List<string>> levels)
    {
        for (var l = 1; l < levels.Count; l++)
        {
            var above = levels[l - 1];
            var row = levels[l];
            var inRow = new HashSet<string>(row, StringComparer.Ordinal);
            var sum = new Dictionary<string, double>(StringComparer.Ordinal);
            var count = new Dictionary<string, int>(StringComparer.Ordinal);

            for (var i = 0; i < above.Count; i++)
            {
                foreach (var (_, child) in graph.Neighbours(graph.GetVertex(above[i])))
                {
                    if (!inRow.Contains(child.Id))
                    {
                        continue;
                    }

                    sum[child.Id] = sum.GetValueOrDefault(child.Id) + i;
                    count[child.Id] = count.GetValueOrDefault(child.Id) + 1;
                }
            }

            var ordered = row
                .Select((id, ordinal) => (
                    Id: id,
                    Centre: count.TryGetValue(id, out var n) ? (double?)sum[id] / n : null,
                    Ordinal: ordinal))
                .OrderBy(entry => entry.Centre.HasValue ? 0 : 1)
                .ThenBy(entry => entry.Centre ?? 0)
                .ThenBy(entry => entry.Ordinal)
                .Select(entry => entry.Id)
                .ToList();

            levels[l] = ordered;
        }
    }
}
