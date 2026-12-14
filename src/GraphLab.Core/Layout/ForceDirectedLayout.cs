using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Layout;

/// <summary>
/// Bố trí theo lực (Fruchterman–Reingold): cạnh kéo hai đầu mút lại gần, mọi cặp đỉnh đẩy
/// nhau ra xa, rồi mỗi vòng dời đỉnh theo hợp lực với biên độ giảm dần. Kết quả là cạnh
/// ngắn và đều, đỉnh rải khắp khung — đúng hai thứ mà bố trí vòng tròn và phân tầng không
/// tối ưu.
/// <para>
/// Không có yếu tố ngẫu nhiên: vị trí đầu đặt trên vòng tròn theo thứ tự id, lực tính
/// bằng số thuần, nên cùng đồ thị luôn cho cùng kết quả <em>từng bit</em>. Tọa độ cuối được
/// co về [0,1] theo từng trục để dùng chung với hai bố trí kia.
/// </para>
/// </summary>
public sealed class ForceDirectedLayout : ILayoutStrategy
{
    private const double Margin = 0.06;
    private const int Iterations = 120;
    private const double InitialTemperature = 0.10;
    private const double Cooling = 0.96;

    public string Id => "force";

    public string DisplayName => "Lực đẩy (force-directed)";

    public LayoutResult Compute(Graph graph)
    {
        ArgumentNullException.ThrowIfNull(graph);

        var ids = graph.Vertices.Select(v => v.Id).OrderBy(id => id, StringComparer.Ordinal).ToArray();
        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
        var n = ids.Length;

        if (n == 0)
        {
            return new LayoutResult(Id, positions);
        }

        if (n == 1)
        {
            positions[ids[0]] = (0.5, 0.5);
            return new LayoutResult(Id, positions);
        }

        var index = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < n; i++)
        {
            index[ids[i]] = i;
        }

        var xs = new double[n];
        var ys = new double[n];

        // Vòng tròn khởi đầu: tất định và không có hai đỉnh trùng nhau.
        for (var i = 0; i < n; i++)
        {
            var angle = 2 * Math.PI * i / n;
            xs[i] = 0.5 + (0.35 * Math.Cos(angle));
            ys[i] = 0.5 + (0.35 * Math.Sin(angle));
        }

        var k = 1.0 / Math.Sqrt(n);
        var edges = graph.Edges
            .Select(e => (A: index[e.From.Id], B: index[e.To.Id]))
            .Where(e => e.A != e.B)
            .ToArray();

        var dx = new double[n];
        var dy = new double[n];
        var temperature = InitialTemperature;

        for (var iteration = 0; iteration < Iterations; iteration++)
        {
            Array.Clear(dx, 0, n);
            Array.Clear(dy, 0, n);

            // Đẩy: mọi cặp đỉnh, tỉ lệ nghịch với khoảng cách.
            for (var i = 0; i < n; i++)
            {
                for (var j = i + 1; j < n; j++)
                {
                    var (ux, uy, distance) = Displacement(i, j, xs, ys);
                    var force = (k * k) / distance;

                    dx[i] -= ux * force;
                    dy[i] -= uy * force;
                    dx[j] += ux * force;
                    dy[j] += uy * force;
                }
            }

            // Hút: mọi cạnh, tỉ lệ thuận với bình phương khoảng cách (như lò xo).
            foreach (var (a, b) in edges)
            {
                var (ux, uy, distance) = Displacement(a, b, xs, ys);
                var force = (distance * distance) / k;

                dx[a] += ux * force;
                dy[a] += uy * force;
                dx[b] -= ux * force;
                dy[b] -= uy * force;
            }

            for (var i = 0; i < n; i++)
            {
                var length = Math.Sqrt((dx[i] * dx[i]) + (dy[i] * dy[i]));
                if (length < 1e-12)
                {
                    continue;
                }

                var step = Math.Min(length, temperature) / length;
                xs[i] += dx[i] * step;
                ys[i] += dy[i] * step;
            }

            temperature *= Cooling;
        }

        var (minX, maxX) = (xs.Min(), xs.Max());
        var (minY, maxY) = (ys.Min(), ys.Max());

        for (var i = 0; i < n; i++)
        {
            positions[ids[i]] = (Normalize(xs[i], minX, maxX), Normalize(ys[i], minY, maxY));
        }

        return new LayoutResult(Id, positions);
    }

    /// <summary>
    /// Vectơ đơn vị từ <paramref name="i"/> sang <paramref name="j"/> kèm khoảng cách. Hai đỉnh
    /// trùng nhau được đẩy theo hướng xác định bởi chỉ số của chúng — không phải hướng ngẫu
    /// nhiên, và không bao giờ chia cho 0.
    /// </summary>
    private static (double Ux, double Uy, double Distance) Displacement(
        int i,
        int j,
        double[] xs,
        double[] ys)
    {
        var vx = xs[j] - xs[i];
        var vy = ys[j] - ys[i];
        var distance = Math.Sqrt((vx * vx) + (vy * vy));

        if (distance < 1e-9)
        {
            var angle = 2 * Math.PI * ((i + j) % 7) / 7;
            return (Math.Cos(angle), Math.Sin(angle), 1e-9);
        }

        return (vx / distance, vy / distance, distance);
    }

    /// <summary>Co một trục về [Margin, 1 − Margin]; trục suy biến (mọi đỉnh bằng nhau) về giữa.</summary>
    private static double Normalize(double value, double min, double max)
    {
        var span = max - min;
        if (span < 1e-9)
        {
            return 0.5;
        }

        return Margin + ((1 - (2 * Margin)) * (value - min) / span);
    }
}
