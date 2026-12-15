using System;
using System.Collections.Generic;

namespace GraphLab.Core.Layout;

/// <summary>
/// Chọn chiến lược bố trí theo id. Thêm bố trí mới = thêm một lớp và một nhánh ở đây;
/// <see cref="SupportedIds"/> là danh sách duy nhất cho combo box, nên giao diện không phải
/// sửa gì.
/// </summary>
public static class LayoutFactory
{
    public static ILayoutStrategy Create(string? id) => (id ?? "radial").ToLowerInvariant() switch
    {
        "layered" => new LayeredLayout(),
        "force" => new ForceDirectedLayout(),
        "coordinates" => new GivenCoordinatesLayout(),
        "auto" => new AutoLayout(),
        _ => new RadialLayout(),
    };

    public static IReadOnlyList<string> SupportedIds { get; } =
        new[] { "radial", "layered", "force", "coordinates", "auto" };
}
