using System;
using System.Collections.Generic;
using GraphLab.Core.Error;
using GraphLab.Core.Model;

namespace GraphLab.Core.Steps;

/// <summary>
/// Đổi sức chứa dư của một loạt cung trong mạng thặng dư — tức là một lần đẩy luồng.
/// Bước giữ bộ giá trị <em>trước</em> và <em>sau</em> của đúng những cung bị đổi, nên
/// hoàn tác không suy ra phép trừ nào và không bị trôi sau nhiều lần tua.
/// <para>
/// Áp dụng có tính nguyên tử: mọi cung được kiểm trạng thái TRƯỚC khi cung đầu tiên bị
/// sửa. Nếu một bước cũ bị áp lên trạng thái đã khác, nó ném ngoại lệ và mạng giữ
/// nguyên, thay vì để lại trạng thái nửa vời.
/// </para>
/// </summary>
public sealed class FlowStateStep : IGraphStep
{
    private const double Epsilon = 1e-9;

    private readonly IReadOnlyList<(ResidualArc Arc, double Before, double After)> _changes;

    public FlowStateStep(IEnumerable<(ResidualArc Arc, double Before, double After)> changes)
    {
        _changes = new List<(ResidualArc, double, double)>(changes);
        Description = $"Đẩy luồng trên {_changes.Count} cung";
    }

    public string Description { get; }

    public void Apply()
    {
        EnsureState(expectBefore: true);
        foreach (var (arc, _, after) in _changes)
        {
            arc.ResidualCapacity = after;
        }
    }

    public void Undo()
    {
        EnsureState(expectBefore: false);
        foreach (var (arc, before, _) in _changes)
        {
            arc.ResidualCapacity = before;
        }
    }

    private void EnsureState(bool expectBefore)
    {
        foreach (var (arc, before, after) in _changes)
        {
            var expected = expectBefore ? before : after;
            if (Math.Abs(arc.ResidualCapacity - expected) > Epsilon)
            {
                var wanted = expectBefore ? "trạng thái trước" : "trạng thái sau";
                throw new ValidationException(
                    $"BR10: cung '{arc.Id}' đang ở {arc.ResidualCapacity}, bước cần {wanted} {expected}.");
            }
        }
    }
}
