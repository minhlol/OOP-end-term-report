using GraphLab.Core.Model;

namespace GraphLab.Core.Persistence;

/// <summary>
/// Hợp đồng đọc/ghi đồ thị. Cố ý gộp cả hai chiều trong một giao diện: cả hai thao
/// tác dùng chung một khái niệm là *định dạng tệp*. Nhờ vậy đổi định dạng chỉ là đổi
/// một cài đặt, và vòng round-trip (BR11) kiểm được bằng một ca duy nhất.
/// </summary>
public interface IGraphRepository
{
    Graph Load(string path);

    void Save(Graph graph, string path);
}
