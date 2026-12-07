using System;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;

namespace GraphLab.Core.Services;

/// <summary>
/// Điều phối đọc/ghi đồ thị. BR9 nằm ở đây: chỉ gán <see cref="Current"/> sau khi tệp
/// đã phân tích xong hoàn toàn, nên một lần nạp lỗi không thể thay đồ thị đang mở.
/// </summary>
public sealed class GraphService
{
    public GraphService()
        : this(new Graph("(chưa nạp)", isDirected: false))
    {
    }

    public GraphService(Graph initial) => Current = initial ?? throw new ArgumentNullException(nameof(initial));

    public Graph Current { get; private set; }

    public Graph Load(string path)
    {
        var loaded = RepositoryFor(path).Load(path); // ném nếu lỗi — Current chưa bị đụng
        Current = loaded;
        return loaded;
    }

    public void Save(string path) => RepositoryFor(path).Save(Current, path);

    public static IGraphRepository RepositoryFor(string path) =>
        path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            ? new JsonGraphRepository()
            : new CsvGraphRepository();
}
