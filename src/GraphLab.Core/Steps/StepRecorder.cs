using System;
using System.Collections.Generic;
using System.Linq;

namespace GraphLab.Core.Steps;

/// <summary>
/// Bộ gọi (invoker) của mẫu Command và chủ thể (subject) của mẫu Observer.
/// Giữ danh sách bước và con trỏ; chỉ nó được đổi con trỏ, nhờ vậy một bước không bị
/// áp dụng hai lần trong cùng một lượt tiến.
/// </summary>
public sealed class StepRecorder
{
    private readonly VisualizationState _state;
    private readonly List<IGraphStep> _steps = new();
    private readonly List<IStepObserver> _observers = new();

    public StepRecorder(VisualizationState state)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
    }

    public VisualizationState State => _state;

    /// <summary>Số bước đã áp dụng (0..<see cref="Count"/>).</summary>
    public int Cursor { get; private set; }

    public int Count => _steps.Count;

    public bool IsAtStart => Cursor == 0;

    public bool IsAtEnd => Cursor == _steps.Count;

    public string CurrentDescription => Cursor == 0 ? string.Empty : _steps[Cursor - 1].Description;

    /// <summary>
    /// Ghi một bước vừa xảy ra: cắt phần "tương lai" nếu đang tua lui, áp dụng bước,
    /// rồi thông báo. Thuật toán chỉ tạo bước và gọi hàm này — nó không biết timeline.
    /// </summary>
    public void Record(IGraphStep step)
    {
        ArgumentNullException.ThrowIfNull(step);

        if (Cursor < _steps.Count)
        {
            _steps.RemoveRange(Cursor, _steps.Count - Cursor);
        }

        step.Apply();
        _steps.Add(step);
        Cursor = _steps.Count;
        Notify();
    }

    public bool StepForward()
    {
        if (Cursor >= _steps.Count)
        {
            return false;
        }

        _steps[Cursor].Apply();
        Cursor++;
        Notify();
        return true;
    }

    public bool StepBack()
    {
        if (Cursor == 0)
        {
            return false;
        }

        _steps[Cursor - 1].Undo();
        Cursor--;
        Notify();
        return true;
    }

    /// <summary>Tua tới chỉ số bất kỳ; đi lùi bằng <c>Undo</c>, đi tới bằng <c>Apply</c>.</summary>
    public void SeekTo(int index)
    {
        var target = Math.Clamp(index, 0, _steps.Count);
        while (Cursor > target)
        {
            StepBack();
        }

        while (Cursor < target)
        {
            StepForward();
        }
    }

    public void Reset() => SeekTo(0);

    public void Clear()
    {
        _steps.Clear();
        Cursor = 0;
        _state.Clear();
        Notify();
    }

    public void Subscribe(IStepObserver observer)
    {
        if (observer is not null && !_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IStepObserver observer) => _observers.Remove(observer);

    public TimelineSnapshot Snapshot() => new(
        Cursor,
        _steps.Count,
        CurrentDescription,
        _state.HighlightedPath.ToArray(),
        new Dictionary<string, VertexVisualState>(_state.Vertices),
        new Dictionary<string, EdgeVisualState>(_state.Edges),
        new Dictionary<string, double>(_state.Metrics));

    private void Notify()
    {
        if (_observers.Count == 0)
        {
            return;
        }

        // Sao chép danh sách: một observer tự huỷ đăng ký trong lúc được gọi không làm hỏng vòng lặp.
        var snapshot = Snapshot();
        foreach (var observer in _observers.ToArray())
        {
            observer.OnTimelineChanged(snapshot);
        }
    }
}
