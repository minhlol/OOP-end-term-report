using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Bố trí tự động theo <b>cấu trúc đồ thị</b>: chọn một trong ba bố trí có sẵn rồi uỷ quyền
/// cho nó, không có công thức toạ độ riêng — nên kết quả luôn trùng đúng bố trí được chọn.
/// <para>
/// Thứ tự xét:
/// <list type="number">
/// <item>Mọi đỉnh đều có <b>toạ độ thuật toán</b> → <c>coordinates</c>: đồ thị đã kèm sẵn
/// hình vẽ của nó (lưới, bản đồ, mạng luồng) thì dùng thẳng, không để lực bẻ hình.</item>
/// <item>Đồ thị <b>rừng</b> (kể cả cây, không có chu trình khi bỏ hướng và không có cạnh
/// song song/vòng tự thân) → <c>radial</c>: đỉnh xếp trên vòng tròn nên không có dây cung
/// dài cắt nhau, đúng dáng của một cây.</item>
/// <item>Đồ thị có hướng và <b>không có chu trình có hướng</b> (DAG) → <c>layered</c>: mức
/// BFS cho thứ tự trên→dưới, khớp chiều phụ thuộc của DAG.</item>
/// <item>Còn lại (có chu trình) → <c>force</c>: bố trí lực xử lý chu trình tốt hơn phân
/// tầng, vì phân tầng dựa trên mức BFS sẽ ép các chu trình về cùng một dải.</item>
/// </list>
/// </para>
/// </summary>
public sealed class AutoLayout : ILayoutStrategy
{
    public string Id => "auto";

    public string DisplayName => "Tự động (theo cấu trúc)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        return LayoutFactory.Create(ChooseId(graph)).Compute(graph);
    }

    /// <summary>Id của bố trí mà <see cref="AutoLayout"/> sẽ chọn cho đồ thị này.</summary>
    public static string ChooseId(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        if (graph.Vertices.Count > 0 && graph.Vertices.All(v => v.HasAlgorithmicCoordinates))
        {
            return "coordinates";
        }

        if (IsForest(graph))
        {
            return "radial";
        }

        if (graph.IsDirected && IsAcyclic(graph))
        {
            return "layered";
        }

        return "force";
    }

    /// <summary>
    /// Đồ thị (bỏ hướng) là rừng: không có vòng tự thân, không có cạnh song song, và số cạnh
    /// đúng bằng <c>số đỉnh − số thành phần liên thông</c>. Công thức này vừa dễ kiểm vừa đúng
    /// cho cả đỉnh cô lập (thành phần một đỉnh).
    /// </summary>
    public static bool IsForest(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        if (graph.Edges.Any(e => string.Equals(e.From.Id, e.To.Id, StringComparison.Ordinal)))
        {
            return false;
        }

        var pairs = new HashSet<(string A, string B)>();
        foreach (var edge in graph.Edges)
        {
            var a = edge.From.Id;
            var b = edge.To.Id;
            if (string.CompareOrdinal(a, b) > 0)
            {
                (a, b) = (b, a);
            }

            if (!pairs.Add((a, b)))
            {
                return false;
            }
        }

        var parent = graph.Vertices.ToDictionary(v => v.Id, v => v.Id, StringComparer.Ordinal);

        string Find(string id)
        {
            while (!string.Equals(parent[id], id, StringComparison.Ordinal))
            {
                parent[id] = parent[parent[id]];
                id = parent[id];
            }

            return id;
        }

        foreach (var (a, b) in pairs)
        {
            var rootA = Find(a);
            var rootB = Find(b);
            if (rootA != rootB)
            {
                parent[rootA] = rootB;
            }
        }

        var components = graph.Vertices.Select(v => Find(v.Id)).Distinct(StringComparer.Ordinal).Count();
        return pairs.Count == graph.Vertices.Count - components;
    }

    /// <summary>
    /// Đồ thị có hướng không có chu trình có hướng (thuật toán Kahn: bỏ dần đỉnh không có
    /// cung vào; còn lại đỉnh khi hàng đợi rỗng nghĩa là có chu trình).
    /// </summary>
    public static bool IsAcyclic(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        if (!graph.IsDirected)
        {
            return IsForest(graph);
        }

        var indegree = graph.Vertices.ToDictionary(v => v.Id, _ => 0, StringComparer.Ordinal);
        foreach (var edge in graph.Edges)
        {
            indegree[edge.To.Id]++;
        }

        var ready = new Queue<string>(indegree.Where(pair => pair.Value == 0).Select(pair => pair.Key));
        var visited = 0;

        while (ready.Count > 0)
        {
            var id = ready.Dequeue();
            visited++;

            foreach (var (_, next) in graph.Neighbours(graph.GetVertex(id)))
            {
                if (!indegree.ContainsKey(next.Id))
                {
                    continue;
                }

                if (--indegree[next.Id] == 0)
                {
                    ready.Enqueue(next.Id);
                }
            }
        }

        return visited == graph.Vertices.Count;
    }
}
