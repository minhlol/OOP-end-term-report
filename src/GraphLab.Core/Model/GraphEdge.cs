using System;

namespace GraphLab.Core.Model;

/// <summary>
/// Cơ sở của mọi cạnh: chỉ định danh và hai đầu mút. Lớp này là kiểu mà tầng
/// hiển thị dùng (<c>EdgeStateStep</c>) vì tô sáng một cạnh không cần biết trọng số.
/// </summary>
public abstract class GraphEdge
{
    protected GraphEdge(string id, Vertex from, Vertex to)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Id cạnh không được rỗng.", nameof(id));
        }

        Id = id;
        From = from ?? throw new ArgumentNullException(nameof(from));
        To = to ?? throw new ArgumentNullException(nameof(to));
    }

    public string Id { get; }

    public Vertex From { get; }

    public Vertex To { get; }

    public override string ToString() => $"{From.Id}->{To.Id}";
}
