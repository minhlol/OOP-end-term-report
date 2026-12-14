using System;
using System.Collections.Generic;

namespace GraphLab.Core.Rendering;

/// <summary>
/// Hình học của một cạnh trên màn hình. Mọi đường — thẳng, cung song song, vòng tự thân —
/// đều biểu diễn bằng <b>một</b> đường Bezier bậc ba, nhờ vậy nơi vẽ chỉ có một công thức
/// cho điểm và tiếp tuyến, và không phải rẽ nhánh theo loại cạnh.
/// </summary>
public sealed class EdgeCurve
{
    private static readonly double[] LabelPositions = { 0.5, 0.35, 0.65, 0.2, 0.8 };

    private readonly Vector2 _p0;
    private readonly Vector2 _p1;
    private readonly Vector2 _p2;
    private readonly Vector2 _p3;

    public EdgeCurve(string edgeId, CurveKind kind, Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    {
        EdgeId = edgeId ?? throw new ArgumentNullException(nameof(edgeId));
        Kind = kind;
        _p0 = p0;
        _p1 = p1;
        _p2 = p2;
        _p3 = p3;
    }

    public string EdgeId { get; }

    public CurveKind Kind { get; }

    public Vector2 Start => _p0;

    public Vector2 End => _p3;

    public Vector2 Control1 => _p1;

    public Vector2 Control2 => _p2;

    /// <summary>Điểm trên đường tại tham số <paramref name="t"/> ∈ [0,1].</summary>
    public Vector2 PointAt(double t)
    {
        var s = Math.Clamp(t, 0, 1);
        var u = 1 - s;

        return (_p0 * (u * u * u))
             + (_p1 * (3 * u * u * s))
             + (_p2 * (3 * u * s * s))
             + (_p3 * (s * s * s));
    }

    /// <summary>Tiếp tuyến đơn vị tại <paramref name="t"/>; suy biến về hướng cạnh nếu đạo hàm bằng 0.</summary>
    public Vector2 TangentAt(double t)
    {
        var s = Math.Clamp(t, 0, 1);
        var u = 1 - s;

        var derivative = ((_p1 - _p0) * (3 * u * u))
                       + ((_p2 - _p1) * (6 * u * s))
                       + ((_p3 - _p2) * (3 * s * s));

        if (derivative.Length > 1e-9)
        {
            return derivative.Normalized();
        }

        var chord = _p3 - _p0;
        return chord.Length > 1e-9 ? chord.Normalized() : new Vector2(1, 0);
    }

    /// <summary>
    /// Các vị trí ưu tiên cho nhãn, kèm pháp tuyến để đẩy nhãn ra khỏi nét vẽ. Mỗi mốc trên
    /// đường sinh hai ứng viên ở hai phía đối diện của nét, nên nhãn có chỗ tránh khi một
    /// phía đã bị nhãn khác hoặc đỉnh chiếm mất.
    /// </summary>
    public IReadOnlyList<(Vector2 Point, Vector2 Normal)> LabelAnchors()
    {
        var anchors = new List<(Vector2, Vector2)>(LabelPositions.Length * 2);
        foreach (var t in LabelPositions)
        {
            var point = PointAt(t);
            var normal = TangentAt(t).Perpendicular;
            anchors.Add((point, normal));
            anchors.Add((point, normal * -1));
        }

        return anchors;
    }
}
