using System;
using System.Collections.Generic;

namespace GraphLab.Core.Rendering;

/// <summary>
/// Hệ toạ độ của khung vẽ: chuyển <b>world</b> (vị trí chuẩn hoá [0,1] do bố trí sinh ra)
/// sang <b>screen</b> (pixel), có zoom và pan. Đây là ranh giới duy nhất được phép biết cả
/// hai không gian, nhờ vậy mọi chỗ khác — hình học cạnh, vị trí nhãn — chỉ làm việc với một
/// loại toạ độ tại một thời điểm và không tự nhân chia hệ số zoom.
/// <para>
/// Quy ước: chỉ <em>vị trí</em> đi qua transform. Cỡ chữ, bán kính đỉnh và độ cong cạnh là
/// hằng số pixel, nên zoom không làm nhãn trọng số to nhỏ bất thường.
/// </para>
/// </summary>
public readonly struct ViewportTransform
{
    public const double MinScale = 0.25;
    public const double MaxScale = 6.0;

    public static readonly ViewportTransform Identity = new(1, 0, 0);

    public ViewportTransform(double scale, double offsetX, double offsetY)
    {
        Scale = scale <= 0 ? 1 : scale;
        OffsetX = offsetX;
        OffsetY = offsetY;
    }

    /// <summary>Hệ số phóng; 1 là vừa khung mặc định.</summary>
    public double Scale { get; }

    public double OffsetX { get; }

    public double OffsetY { get; }

    public Vector2 ToScreen(double nx, double ny, double width, double height) =>
        new(OffsetX + (nx * width * Scale), OffsetY + (ny * height * Scale));

    public Vector2 ToScreen(Vector2 normalized, double width, double height) =>
        ToScreen(normalized.X, normalized.Y, width, height);

    public Vector2 ToWorld(Vector2 screen, double width, double height)
    {
        var scaleX = width * Scale;
        var scaleY = height * Scale;

        return new Vector2(
            scaleX <= 0 ? 0 : (screen.X - OffsetX) / scaleX,
            scaleY <= 0 ? 0 : (screen.Y - OffsetY) / scaleY);
    }

    public ViewportTransform Pan(double dx, double dy) => new(Scale, OffsetX + dx, OffsetY + dy);

    /// <summary>
    /// Phóng quanh một điểm trên màn hình: điểm world nằm dưới con trỏ được giữ nguyên chỗ,
    /// nên zoom bằng bánh xe không làm đồ thị "chạy trốn" khỏi con trỏ.
    /// </summary>
    public ViewportTransform ZoomAt(
        double factor,
        Vector2 screenAnchor,
        double width,
        double height,
        double minScale = MinScale,
        double maxScale = MaxScale)
    {
        if (factor <= 0 || double.IsNaN(factor) || double.IsInfinity(factor))
        {
            return this;
        }

        var anchor = ToWorld(screenAnchor, width, height);
        var scale = Math.Clamp(Scale * factor, minScale, maxScale);

        return new ViewportTransform(
            scale,
            screenAnchor.X - (anchor.X * width * scale),
            screenAnchor.Y - (anchor.Y * height * scale));
    }

    /// <summary>
    /// Vừa khung: đặt hộp bao của mọi đỉnh vào giữa khung vẽ, chừa lề <paramref name="margin"/>
    /// pixel để nhãn ngoài cùng không bị cắt.
    /// </summary>
    public static ViewportTransform Fit(
        IReadOnlyDictionary<string, (double X, double Y)> positions,
        double width,
        double height,
        double margin = 48)
    {
        ArgumentNullException.ThrowIfNull(positions);

        if (positions.Count == 0 || width <= 0 || height <= 0)
        {
            return Identity;
        }

        var minX = double.MaxValue;
        var minY = double.MaxValue;
        var maxX = double.MinValue;
        var maxY = double.MinValue;

        foreach (var (x, y) in positions.Values)
        {
            minX = Math.Min(minX, x);
            minY = Math.Min(minY, y);
            maxX = Math.Max(maxX, x);
            maxY = Math.Max(maxY, y);
        }

        var spanX = Math.Max(maxX - minX, 1e-6);
        var spanY = Math.Max(maxY - minY, 1e-6);
        var usableWidth = Math.Max(width - (2 * margin), 1);
        var usableHeight = Math.Max(height - (2 * margin), 1);

        var scale = Math.Min(usableWidth / (spanX * width), usableHeight / (spanY * height));
        if (double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0)
        {
            return Identity;
        }

        var offsetX = ((width - (spanX * width * scale)) / 2) - (minX * width * scale);
        var offsetY = ((height - (spanY * height * scale)) / 2) - (minY * height * scale);

        return new ViewportTransform(scale, offsetX, offsetY);
    }
}
