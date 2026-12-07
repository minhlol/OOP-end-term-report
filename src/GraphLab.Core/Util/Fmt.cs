using System.Globalization;

namespace GraphLab.Core.Util;

/// <summary>Định dạng số để hiển thị: không có đuôi .0 thừa, luôn dùng dấu chấm thập phân.</summary>
public static class Fmt
{
    public static string Number(double value) =>
        double.IsPositiveInfinity(value) ? "∞" : value.ToString("0.###", CultureInfo.InvariantCulture);
}
