using System.Globalization;

namespace GraphLab.Core.Util;

/// <summary>
/// Định dạng số. Hai hàm có mục đích khác nhau: <see cref="Number"/> để <em>hiển thị</em>
/// (gọn, tối đa 3 chữ số thập phân), <see cref="Exact"/> để <em>ghi tệp</em> (vòng ngược
/// không mất chữ số, BR11). Dấu trừ của trọng số âm do <c>ToString</c> sinh ra nên nhãn
/// âm luôn có dấu rõ ràng, không phải ghép chuỗi thủ công.
/// </summary>
public static class Fmt
{
    public static string Number(double value) => value switch
    {
        double.PositiveInfinity => "∞",
        double.NegativeInfinity => "-∞",
        _ => value.ToString("0.###", CultureInfo.InvariantCulture),
    };

    /// <summary>Như <see cref="Number"/> nhưng chỉ một chữ số thập phân — cho nhãn dài như <c>g/h/f</c>.</summary>
    public static string Short(double value) => value switch
    {
        double.PositiveInfinity => "∞",
        double.NegativeInfinity => "-∞",
        _ => value.ToString("0.#", CultureInfo.InvariantCulture),
    };

    /// <summary>Dạng round-trip: đọc lại cho đúng cùng một <see cref="double"/>.</summary>
    public static string Exact(double value) => value.ToString("R", CultureInfo.InvariantCulture);
}
