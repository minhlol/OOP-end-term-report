using CommunityToolkit.Mvvm.ComponentModel;

namespace GraphLab.App.ViewModels;

/// <summary>
/// Lớp cơ sở mỏng quanh <see cref="ObservableObject"/> của CommunityToolkit.Mvvm.
/// Đặt ở đây để ViewModel không phụ thuộc trực tiếp vào tên thư viện, và để nhật ký
/// quyết định có một chỗ giải thích vì sao dùng source generator của toolkit.
/// </summary>
public abstract class ObservableObjectBase : ObservableObject
{
}
