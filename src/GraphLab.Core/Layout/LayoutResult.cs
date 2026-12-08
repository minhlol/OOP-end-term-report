using System;
using System.Collections.Generic;

namespace GraphLab.Core.Layout;

/// <summary>
/// Kết quả bố trí: vị trí <em>chuẩn hoá</em> trong khoảng [0,1] cho mỗi đỉnh.
/// Dùng toạ độ chuẩn hoá để cùng một bố trí hiển thị đúng ở mọi cỡ cửa sổ, và để
/// kiểm thử được mà không cần dựng giao diện.
/// </summary>
public sealed class LayoutResult
{
    private readonly IReadOnlyDictionary<string, (double X, double Y)> _positions;

    public LayoutResult(string strategyId, IReadOnlyDictionary<string, (double X, double Y)> positions)
    {
        StrategyId = strategyId;
        _positions = positions ?? throw new ArgumentNullException(nameof(positions));
    }

    public string StrategyId { get; }

    public IReadOnlyDictionary<string, (double X, double Y)> Positions => _positions;

    public (double X, double Y) PositionOf(string vertexId) =>
        _positions.TryGetValue(vertexId, out var p)
            ? p
            : throw new KeyNotFoundException($"Bố trí không có đỉnh '{vertexId}'.");
}
