using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>Bố trí đỉnh (mẫu Strategy, dùng lại lần thứ hai). Tất định: cùng đồ thị thì cùng kết quả.</summary>
public interface ILayoutStrategy
{
    string Id { get; }

    string DisplayName { get; }

    LayoutResult Compute(Graph graph);
}
