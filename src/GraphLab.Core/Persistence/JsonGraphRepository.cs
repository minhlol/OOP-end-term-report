using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GraphLab.Core.Error;
using GraphLab.Core.Model;

namespace GraphLab.Core.Persistence;

/// <summary>
/// Định dạng JSON của GraphLab — cùng mô hình dữ liệu với CSV, chỉ khác cú pháp.
/// Cài cả đọc và ghi để vòng round-trip (BR11) kiểm được theo cả hai chiều.
/// </summary>
public sealed class JsonGraphRepository : IGraphRepository
{
    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public Graph Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new GraphFormatException($"Không tìm thấy tệp '{path}'.");
        }

        GraphDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<GraphDto>(File.ReadAllText(path, Encoding.UTF8), ReadOptions);
        }
        catch (JsonException ex)
        {
            throw new GraphFormatException($"Tệp '{Path.GetFileName(path)}' không phải JSON hợp lệ: {ex.Message}", ex);
        }

        if (dto is null)
        {
            throw new GraphFormatException($"Tệp '{path}' rỗng.");
        }

        var graph = new Graph(dto.Name ?? "graph", dto.Directed);
        var issues = new List<ValidationIssue>();

        var index = 0;
        foreach (var v in dto.Vertices ?? Array.Empty<VertexDto>())
        {
            index++;
            try
            {
                graph.AddVertex(v.Id ?? throw new ValidationException("thiếu 'id'"), v.Label, v.X, v.Y);
            }
            catch (ValidationException ex)
            {
                issues.Add(new ValidationIssue(ex.Message, index));
            }
        }

        foreach (var e in dto.Edges ?? Array.Empty<EdgeDto>())
        {
            index++;
            try
            {
                var from = graph.GetVertex(e.From ?? throw new ValidationException("thiếu 'from'"));
                var to = graph.GetVertex(e.To ?? throw new ValidationException("thiếu 'to'"));
                var id = string.IsNullOrWhiteSpace(e.Id)
                    ? graph.NextEdgeId(from.Id, to.Id)
                    : e.Id!;

                graph.AddEdge(e.Capacity.HasValue
                    ? new FlowEdge(id, from, to, e.Weight, e.Capacity.Value)
                    : new WeightedEdge(id, from, to, e.Weight));
            }
            catch (ValidationException ex)
            {
                issues.Add(new ValidationIssue(ex.Message, index));
            }
        }

        if (issues.Count > 0)
        {
            throw new ValidationException($"Tệp '{Path.GetFileName(path)}' có {issues.Count} lỗi.", issues);
        }

        return graph;
    }

    public void Save(Graph graph, string path)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var dto = new GraphDto(
            graph.Name,
            graph.IsDirected,
            graph.Vertices
                .Select(v => new VertexDto(v.Id, v.Label, v.AlgorithmicX, v.AlgorithmicY))
                .ToArray(),
            graph.Edges
                .Select(e => new EdgeDto(
                    e.Id,
                    e.From.Id,
                    e.To.Id,
                    e.Weight,
                    e is FlowEdge flow ? flow.Capacity : null))
                .ToArray());

        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(path, JsonSerializer.Serialize(dto, WriteOptions), new UTF8Encoding(false));
    }

    private sealed record GraphDto(string? Name, bool Directed, VertexDto[]? Vertices, EdgeDto[]? Edges);

    private sealed record VertexDto(string? Id, string? Label, double? X, double? Y);

    private sealed record EdgeDto(string? Id, string? From, string? To, double Weight, double? Capacity);
}
