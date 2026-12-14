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
/// <para>
/// Hệ toạ độ world là một <b>hình vuông đơn vị</b>: cả hai trục dùng chung một hệ số
/// <c>BaseSize = min(width, height)</c> rồi căn giữa khung. Nếu nhân riêng trục x với width
/// và trục y với height thì mọi bố trí bị kéo giãn theo tỉ lệ khung — vòng tròn thành elip
/// và khoảng cách giữa các đỉnh không còn đều.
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

    /// <summary>Cạnh của hình vuông world trên màn hình — dùng chung cho cả hai trục.</summary>
    private static double BaseSize(double width, double height) => Math.Min(width, height);

    public Vector2 ToScreen(double nx, double ny, double width, double height)
    {
        var span = BaseSize(width, height) * Scale;
        return new Vector2(OffsetX + (nx * span), OffsetY + (ny * span));
    }

    public Vector2 ToScreen(Vector2 normalized, double width, double height) =>
        ToScreen(normalized.X, normalized.Y, width, height);

    public Vector2 ToWorld(Vector2 screen, double width, double height)
    {
        var span = BaseSize(width, height) * Scale;

        return new Vector2(
            span <= 0 ? 0 : (screen.X - OffsetX) / span,
            span <= 0 ? 0 : (screen.Y - OffsetY) / span);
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
        var span = BaseSize(width, height) * scale;

        return new ViewportTransform(
            scale,
            screenAnchor.X - (anchor.X * span),
            screenAnchor.Y - (anchor.Y * span));
    }

    /// <summary>
    /// Vừa khung: đặt hộp bao của mọi đỉnh vào giữa khung vẽ, chừa lề <paramref name="margin"/>
    /// pixel để nhãn ngoài cùng không bị cắt. Giữ nguyên tỉ lệ: hộp bao được co đều theo
    /// cạnh lớn hơn nên bố trí không bị bóp méo.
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
        var baseSize = BaseSize(width, height);
        var usable = Math.Max(baseSize - (2 * margin), 1);
        var scale = usable / (Math.Max(spanX, spanY) * baseSize);

        if (double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0)
        {
            return Identity;
        }

        var contentWidth = spanX * baseSize * scale;
        var contentHeight = spanY * baseSize * scale;
        var offsetX = ((width - contentWidth) / 2) - (minX * baseSize * scale);
        var offsetY = ((height - contentHeight) / 2) - (minY * baseSize * scale);

        return new ViewportTransform(scale, offsetX, offsetY);
    }
}
