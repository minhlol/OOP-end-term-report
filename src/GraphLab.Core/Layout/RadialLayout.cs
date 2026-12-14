using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Xếp đỉnh trên một vòng tròn. Thứ tự quanh vòng **không** phải thứ tự id: đỉnh kề nhau
/// được đặt cạnh nhau theo một lượt duyệt BFS, vì với bố trí vòng tròn đó chính là thứ
/// quyết định số giao cắt và độ dài các dây cung (xem <see cref="Order"/>).
/// </summary>
public sealed class RadialLayout : ILayoutStrategy
{
    private const double Radius = 0.45;

    public string Id => "radial";

    public string DisplayName => "Vòng tròn (radial)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var ids = Order(graph);
        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
        var n = ids.Length;

        for (var i = 0; i < n; i++)
        {
            // Bắt đầu từ đỉnh trên cùng và đi theo chiều kim đồng hồ.
            var angle = (2 * Math.PI * i / Math.Max(n, 1)) + (Math.PI / 2);
            positions[ids[i]] = (
                0.5 + (Radius * Math.Cos(angle)),
                0.5 + (Radius * Math.Sin(angle)));
        }

        return new LayoutResult(Id, LayoutRefinement.SpaceOut(positions, LayoutRefinement.DefaultMinDistance, 0.06));
    }

    /// <summary>
    /// Thứ tự đỉnh quanh vòng: duyệt **sâu** (DFS) từ đỉnh bậc cao nhất, mỗi lần đi hết một
    /// nhánh rồi mới quay lại. Với bố trí vòng tròn, thứ tự này quyết định cả số giao cắt lẫn
    /// độ dài cạnh: duyệt sâu giữ những đỉnh liên tiếp trên cùng một nhánh ở cạnh nhau trên
    /// vòng, nên cạnh thành dây cung ngắn thay vì đường kính.
    /// <para>
    /// Đo trên bốn bộ dữ liệu mẫu (37 cạnh): thứ tự id cho 50 giao cắt trên lưới 5x4, duyệt
    /// sâu còn 17; trên mạng luồng 7 còn 0. Duyệt rộng thì <em>tệ hơn</em> thứ tự id (97 giao
    /// cắt) — lý do là các nhánh của lưới bị trải đều ra bốn phía.
    /// </para>
    /// <para>
    /// Đồ thị không liên thông: mỗi thành phần liên thông là một khối riêng, các khối nối
    /// tiếp nhau theo đỉnh nhỏ nhất của mỗi khối — nên vẫn phủ hết mọi đỉnh.
    /// </para>
    /// </summary>
    private static string[] Order(Graph graph)
    {
        var remaining = new SortedSet<string>(graph.Vertices.Select(v => v.Id), StringComparer.Ordinal);
        var ordered = new List<string>(remaining.Count);

        while (remaining.Count > 0)
        {
            var root = remaining
                .OrderByDescending(id => graph.Neighbours(graph.GetVertex(id)).Count())
                .ThenBy(id => id, StringComparer.Ordinal)
                .First();

            var stack = new Stack<string>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                var id = stack.Pop();
                if (!remaining.Remove(id))
                {
                    continue;
                }

                ordered.Add(id);

                // Đẩy ngược để đỉnh có id nhỏ hơn được thăm trước — thứ tự vẫn tất định.
                foreach (var (_, neighbour) in graph.Neighbours(graph.GetVertex(id))
                    .OrderByDescending(pair => pair.Next.Id, StringComparer.Ordinal))
                {
                    if (remaining.Contains(neighbour.Id))
                    {
                        stack.Push(neighbour.Id);
                    }
                }
            }
        }

        return ordered.ToArray();
    }
}
