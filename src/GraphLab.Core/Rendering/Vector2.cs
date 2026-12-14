using System;

namespace GraphLab.Core.Rendering;

/// <summary>
/// Toạ độ hai chiều cho hình học vẽ. Cố ý <b>không</b> dùng <c>Avalonia.Point</c>: tầng Core
/// không được tham chiếu trình bày, và nhờ kiểu riêng này toàn bộ hình học cạnh/nhãn kiểm
/// thử được bằng số thuần, không cần khởi tạo giao diện.
/// </summary>
public readonly struct Vector2 : IEquatable<Vector2>
{
    private const double Epsilon = 1e-9;

    public static readonly Vector2 Zero = new(0, 0);

    public Vector2(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double X { get; }

    public double Y { get; }

    public double Length => Math.Sqrt((X * X) + (Y * Y));

    /// <summary>Quay 90° ngược chiều kim đồng hồ — dùng làm pháp tuyến của cạnh.</summary>
    public Vector2 Perpendicular => new(-Y, X);

    /// <summary>Vector đơn vị; trả <see cref="Zero"/> cho vector suy biến thay vì NaN.</summary>
    public Vector2 Normalized()
    {
        var length = Length;
        return length < Epsilon ? Zero : new Vector2(X / length, Y / length);
    }

    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);

    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);

    public static Vector2 operator *(Vector2 a, double factor) => new(a.X * factor, a.Y * factor);

    public static Vector2 operator *(double factor, Vector2 a) => a * factor;

    public static double Dot(Vector2 a, Vector2 b) => (a.X * b.X) + (a.Y * b.Y);

    public static Vector2 Lerp(Vector2 a, Vector2 b, double t) =>
        new(a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t));

    public bool Equals(Vector2 other) => Math.Abs(X - other.X) < Epsilon && Math.Abs(Y - other.Y) < Epsilon;

    public override bool Equals(object? obj) => obj is Vector2 other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Math.Round(X, 6), Math.Round(Y, 6));

    public override string ToString() => $"({X:0.###}, {Y:0.###})";
}
