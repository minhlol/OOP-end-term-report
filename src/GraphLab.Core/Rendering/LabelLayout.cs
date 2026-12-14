using System;
using System.Collections.Generic;

namespace GraphLab.Core.Rendering;

/// <summary>
/// Chọn vị trí cho nhãn sao cho không đè lên vật đã có. Đây là phần <em>tính toán</em> của
/// việc chống chồng lấn: nó chỉ làm việc với hình chữ nhật và điểm, nên kiểm thử được bằng
/// số thuần — không cần dựng giao diện để biết nhãn có đè nhau hay không.
/// </summary>
public static class LabelLayout
{
    public const double DefaultPadding = 2;

    /// <summary>
    /// Chọn ứng viên đầu tiên không giao với hộp nào trong <paramref name="occupied"/>, ghi
    /// hộp đã chọn vào danh sách đó và trả về chỉ số ứng viên. Nếu mọi ứng viên đều vướng,
    /// dùng ứng viên đầu — thà nhãn hơi chen còn hơn biến mất.
    /// </summary>
    public static int Place(
        IReadOnlyList<Vector2> candidates,
        double width,
        double height,
        IList<LabelBox> occupied,
        double padding = DefaultPadding)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(occupied);

        if (candidates.Count == 0)
        {
            throw new ArgumentException("Cần ít nhất một vị trí ứng viên.", nameof(candidates));
        }

        var chosen = TryPlace(candidates, width, height, occupied, padding);
        if (chosen >= 0)
        {
            return chosen;
        }

        occupied.Add(Centered(candidates[0], width, height));
        return 0;
    }

    /// <summary>
    /// Như <see cref="Place"/> nhưng <b>không</b> đặt nhãn khi mọi ứng viên đều vướng: trả
    /// <c>-1</c> và không thêm hộp nào. Dùng cho nhãn trọng số — trên đồ thị dày, bỏ một
    /// nhãn đọc không nổi thì hình còn sạch hơn là đè chồng; phóng to sẽ làm nó xuất hiện lại
    /// vì vị trí nhãn được tính lại theo toạ độ màn hình.
    /// </summary>
    public static int TryPlace(
        IReadOnlyList<Vector2> candidates,
        double width,
        double height,
        IList<LabelBox> occupied,
        double padding = DefaultPadding)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(occupied);

        for (var i = 0; i < candidates.Count; i++)
        {
            var box = Centered(candidates[i], width, height);
            if (!Collides(box, occupied, padding))
            {
                occupied.Add(box);
                return i;
            }
        }

        return -1;
    }

    public static LabelBox Centered(Vector2 center, double width, double height) =>
        new(center.X - (width / 2), center.Y - (height / 2), width, height);

    public static bool Collides(LabelBox box, IList<LabelBox> occupied, double padding = DefaultPadding)
    {
        ArgumentNullException.ThrowIfNull(occupied);

        var padded = box.Inflate(padding);
        for (var i = 0; i < occupied.Count; i++)
        {
            if (padded.Intersects(occupied[i]))
            {
                return true;
            }
        }

        return false;
    }
}
