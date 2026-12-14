using System;

namespace GraphLab.Core.Rendering;

/// <summary>Hình chữ nhật bao của một nhãn, toạ độ góc trên-trái, đơn vị pixel màn hình.</summary>
public readonly struct LabelBox
{
    public LabelBox(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public double X { get; }

    public double Y { get; }

    public double Width { get; }

    public double Height { get; }

    public double Right => X + Width;

    public double Bottom => Y + Height;

    public Vector2 Center => new(X + (Width / 2), Y + (Height / 2));

    public LabelBox Inflate(double padding) =>
        new(X - padding, Y - padding, Width + (2 * padding), Height + (2 * padding));

    /// <summary>Hai hộp có giao nhau không (chạm biên không tính là giao).</summary>
    public bool Intersects(LabelBox other) =>
        X < other.Right && other.X < Right && Y < other.Bottom && other.Y < Bottom;

    public override string ToString() => $"[{X:0.#},{Y:0.#} {Width:0.#}×{Height:0.#}]";
}
