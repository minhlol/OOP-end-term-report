using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace GraphLab.App.Controls;

/// <summary>
/// Spike kỹ thuật Ngày 1: xác nhận Avalonia 12 vẽ được bằng Render(DrawingContext).
/// Đây KHÔNG phải GraphCanvas của sản phẩm — xoá sau khi xác nhận xong.
/// </summary>
public sealed class SpikeCanvas : Control
{
    public override void Render(DrawingContext context)
    {
        var w = Bounds.Width;
        var h = Bounds.Height;
        if (w <= 0 || h <= 0)
        {
            return;
        }

        context.FillRectangle(Brushes.White, new Rect(0, 0, w, h));

        var pen = new Pen(Brushes.SteelBlue, 2);
        var a = new Point(w * 0.25, h * 0.5);
        var b = new Point(w * 0.75, h * 0.5);

        context.DrawLine(pen, a, b);
        context.DrawEllipse(Brushes.OrangeRed, new Pen(Brushes.Black, 1), a, 18, 18);
        context.DrawEllipse(Brushes.SeaGreen, new Pen(Brushes.Black, 1), b, 18, 18);

        var text = new FormattedText(
            "Avalonia 12 · Render(DrawingContext)",
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            14,
            Brushes.Black);
        context.DrawText(text, new Point(20, 20));
    }
}
