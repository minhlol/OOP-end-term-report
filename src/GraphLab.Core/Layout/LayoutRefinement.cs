using System;
using System.Collections.Generic;
using System.Linq;

namespace GraphLab.Core.Layout;

/// <summary>
/// Hậu xử lý dùng chung cho các bố trí: đưa kết quả về hình vuông đơn vị mà <b>không</b
/// co giãn theo hai trục khác nhau, và đẩy các đỉnh quá sát nhau ra xa để hình tròn của
/// chúng không chồng lấp. Mọi bước đều tất định (lặp theo thứ tự id) nên bố trí vẫn cho
/// cùng kết quả giữa hai lần chạy.
/// </summary>
internal static class LayoutRefinement
{
    /// <summary>Khoảng cách tối thiểu giữa hai đỉnh trong hệ toạ độ world, tính theo đơn vị của hình vuông [0,1].</summary>
    public const double DefaultMinDistance = 0.075;

    /// <summary>
    /// Co hộp bao của các điểm về giữa hình vuông đơn vị, giữ nguyên tỉ lệ hai trục. Co theo
    /// cạnh <em>lớn hơn</em> thay vì từng trục riêng, nên một đồ thị dài và hẹp vẫn giữ đúng
    /// dáng của nó thay vì bị bẹt ra cho đầy khung.
    /// </summary>
    public static Dictionary<string, (double X, double Y)> NormalizeUniform(
        IReadOnlyList<string> ids,
        double[] xs,
        double[] ys,
        double margin)
    {
        var positions = new Dictionary<string, (double X, double Y)>(ids.Count, StringComparer.Ordinal);
        if (ids.Count == 0)
        {
            return positions;
        }

        var minX = xs.Min();
        var maxX = xs.Max();
        var minY = ys.Min();
        var maxY = ys.Max();
        var midX = (minX + maxX) / 2;
        var midY = (minY + maxY) / 2;
        var span = Math.Max(Math.Max(maxX - minX, maxY - minY), 1e-9);
        var scale = (1 - (2 * margin)) / span;

        for (var i = 0; i < ids.Count; i++)
        {
            positions[ids[i]] = (
                0.5 + ((xs[i] - midX) * scale),
                0.5 + ((ys[i] - midY) * scale));
        }

        return positions;
    }

    /// <summary>
    /// Đẩy mọi cặp đỉnh gần nhau hơn <paramref name="minDistance"/> ra xa nhau theo pháp tuyến
    /// giữa chúng, rồi chuẩn hoá lại về [margin, 1 − margin] sau mỗi vòng. Lực đẩy và phép
    /// chuẩn hoá lặp xen kẽ, nên tập điểm tự "giãn" cho tới khi đủ chỗ — đây là cùng ý tưởng
    /// với bố trí lực nhưng chỉ giải quyết chồng lấn, không đổi cấu trúc đồ thị.
    /// </summary>
    public static Dictionary<string, (double X, double Y)> SpaceOut(
        IReadOnlyDictionary<string, (double X, double Y)> input,
        double minDistance = DefaultMinDistance,
        double margin = 0.06,
        int passes = 80)
    {
        ArgumentNullException.ThrowIfNull(input);

        var ids = input.Keys.OrderBy(id => id, StringComparer.Ordinal).ToArray();
        var n = ids.Length;
        if (n <= 1)
        {
            return new Dictionary<string, (double X, double Y)>(input, StringComparer.Ordinal);
        }

        var xs = new double[n];
        var ys = new double[n];
        for (var i = 0; i < n; i++)
        {
            (xs[i], ys[i]) = input[ids[i]];
        }

        for (var pass = 0; pass < passes; pass++)
        {
            var moved = false;

            for (var i = 0; i < n; i++)
            {
                for (var j = i + 1; j < n; j++)
                {
                    var dx = xs[j] - xs[i];
                    var dy = ys[j] - ys[i];
                    var distance = Math.Sqrt((dx * dx) + (dy * dy));

                    if (distance >= minDistance)
                    {
                        continue;
                    }

                    moved = true;
                    double ux;
                    double uy;
                    if (distance < 1e-9)
                    {
                        // Hai đỉnh trùng vị trí: tách theo hướng tất định từ chỉ số.
                        var angle = 2 * Math.PI * ((i + (2 * j)) % 7) / 7;
                        ux = Math.Cos(angle);
                        uy = Math.Sin(angle);
                    }
                    else
                    {
                        ux = dx / distance;
                        uy = dy / distance;
                    }

                    var push = (minDistance - distance) / 2;
                    xs[i] -= ux * push;
                    ys[i] -= uy * push;
                    xs[j] += ux * push;
                    ys[j] += uy * push;
                }
            }

            if (!moved)
            {
                break;
            }

            var normalized = NormalizeUniform(ids, xs, ys, margin);
            for (var i = 0; i < n; i++)
            {
                (xs[i], ys[i]) = normalized[ids[i]];
            }
        }

        return NormalizeUniform(ids, xs, ys, margin);
    }
}
