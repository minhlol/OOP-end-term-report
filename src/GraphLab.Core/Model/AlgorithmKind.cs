namespace GraphLab.Core.Model;

/// <summary>
/// Loại thuật toán — chỉ dùng để kiểm tham số (BR6) và chọn cài đặt.
/// Một giá trị ở đây phải có một lớp cài đặt trong <c>Algorithms</c>; không giữ giá trị
/// "dự kiến" vì sơ đồ lớp và báo cáo đều khẳng định mọi kiểu đều tồn tại thật.
/// </summary>
public enum AlgorithmKind
{
    Dijkstra,
    AStar,
    FordFulkerson,
}
