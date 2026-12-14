using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using GraphLab.Core.Util;

namespace GraphLab.Core.Persistence;

/// <summary>
/// Định dạng CSV của GraphLab.
/// <code>
/// # dòng bắt đầu bằng # là chú thích
/// graph,&lt;tên&gt;,&lt;DIRECTED|UNDIRECTED&gt;
/// vertex,&lt;id&gt;,&lt;nhãn&gt;,&lt;x&gt;,&lt;y&gt;
/// edge,&lt;from&gt;,&lt;to&gt;,&lt;trọng số&gt;[,&lt;sức chứa&gt;]
/// </code>
/// Lỗi được gom thành <see cref="ValidationIssue"/> kèm số dòng và ném một lần (BR8),
/// để người dùng sửa được cả tệp thay vì từng lỗi một.
/// </summary>
public sealed class CsvGraphRepository : IGraphRepository
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public Graph Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new GraphFormatException($"Không tìm thấy tệp '{path}'.");
        }

        var issues = new List<ValidationIssue>();
        Graph? graph = null;
        var lineNo = 0;

        foreach (var raw in File.ReadLines(path, Encoding.UTF8))
        {
            lineNo++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var cells = line.Split(',');
            var kind = cells[0].Trim().ToLowerInvariant();

            try
            {
                switch (kind)
                {
                    case "graph":
                        graph ??= ParseHeader(cells);
                        break;

                    case "vertex":
                        RequireGraph(graph, lineNo);
                        graph!.AddVertex(
                            Cell(cells, 1),
                            Cell(cells, 2),
                            ParseNullableDouble(cells, 3, lineNo),
                            ParseNullableDouble(cells, 4, lineNo));
                        break;

                    case "edge":
                        RequireGraph(graph, lineNo);
                        graph!.AddEdge(ParseEdge(cells, graph!));
                        break;

                    default:
                        throw new ValidationException($"loại dòng không hợp lệ '{cells[0]}'");
                }
            }
            catch (ValidationException ex)
            {
                issues.Add(new ValidationIssue(ex.Message, lineNo));
            }
        }

        if (issues.Count > 0)
        {
            throw new ValidationException($"Tệp '{Path.GetFileName(path)}' có {issues.Count} lỗi.", issues);
        }

        if (graph is null)
        {
            throw new GraphFormatException($"Tệp '{path}' thiếu dòng 'graph,...' ở đầu.");
        }

        return graph;
    }

    public void Save(Graph graph, string path)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var sb = new StringBuilder();
        sb.AppendLine("# GraphLab CSV v1");
        sb.AppendLine($"graph,{graph.Name},{(graph.IsDirected ? "DIRECTED" : "UNDIRECTED")}");

        foreach (var v in graph.Vertices)
        {
            sb.Append("vertex,").Append(v.Id).Append(',').Append(v.Label).Append(',')
              .Append(Format(v.AlgorithmicX)).Append(',')
              .AppendLine(Format(v.AlgorithmicY));
        }

        foreach (var e in graph.Edges)
        {
            sb.Append("edge,").Append(e.From.Id).Append(',').Append(e.To.Id).Append(',')
              .Append(Fmt.Exact(e.Weight));

            if (e is FlowEdge flow)
            {
                sb.Append(',').Append(Fmt.Exact(flow.Capacity));
            }

            sb.AppendLine();
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
    }

    private static Graph ParseHeader(string[] cells)
    {
        if (cells.Length < 3)
        {
            throw new ValidationException("dòng 'graph' cần 3 cột: graph,<tên>,<DIRECTED|UNDIRECTED>");
        }

        var directed = cells[2].Trim().ToUpperInvariant() switch
        {
            "DIRECTED" => true,
            "UNDIRECTED" => false,
            var other => throw new ValidationException($"hướng đồ thị không hợp lệ '{other}'"),
        };

        return new Graph(cells[1].Trim(), directed);
    }

    private static void RequireGraph(Graph? graph, int lineNo)
    {
        if (graph is null)
        {
            throw new ValidationException("dòng 'graph,...' phải đứng trước mọi dòng khác");
        }
    }

    private static WeightedEdge ParseEdge(string[] cells, Graph graph)
    {
        if (cells.Length < 4)
        {
            throw new ValidationException("dòng 'edge' cần ít nhất 4 cột: edge,<from>,<to>,<trọng số>");
        }

        var from = graph.GetVertex(Cell(cells, 1));
        var to = graph.GetVertex(Cell(cells, 2));
        var weight = ParseDouble(Cell(cells, 3), "trọng số");

        // Cạnh song song: id do Graph cấp để không đụng id đã có (BR2).
        var id = graph.NextEdgeId(from.Id, to.Id);

        if (cells.Length >= 5 && !string.IsNullOrWhiteSpace(cells[4]))
        {
            var capacity = ParseDouble(cells[4].Trim(), "sức chứa");
            return new FlowEdge(id, from, to, weight, capacity);
        }

        return new WeightedEdge(id, from, to, weight);
    }

    private static string Cell(string[] cells, int index) =>
        index < cells.Length && !string.IsNullOrWhiteSpace(cells[index])
            ? cells[index].Trim()
            : throw new ValidationException($"thiếu cột thứ {index + 1}");

    private static double ParseDouble(string text, string field) =>
        double.TryParse(text, NumberStyles.Float, Inv, out var value)
            ? value
            : throw new ValidationException($"{field} không phải số: '{text}'");

    private static double? ParseNullableDouble(string[] cells, int index, int lineNo) =>
        index < cells.Length && !string.IsNullOrWhiteSpace(cells[index])
            ? ParseDouble(cells[index].Trim(), "toạ độ")
            : null;

    private static string Format(double? value) =>
        value.HasValue ? value.Value.ToString("0.###", Inv) : string.Empty;
}
