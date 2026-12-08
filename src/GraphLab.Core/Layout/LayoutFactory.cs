using System;

namespace GraphLab.Core.Layout;

/// <summary>Chọn chiến lược bố trí theo id.</summary>
public static class LayoutFactory
{
    public static ILayoutStrategy Create(string? id) => (id ?? "radial").ToLowerInvariant() switch
    {
        "layered" => new LayeredLayout(),
        _ => new RadialLayout(),
    };
}
