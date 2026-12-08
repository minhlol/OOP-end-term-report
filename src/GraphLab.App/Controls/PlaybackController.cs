using System;
using Avalonia.Threading;

namespace GraphLab.App.Controls;

/// <summary>
/// Điều khiển phát lại (UC6): một đồng hồ gọi <see cref="Func{TResult}"/> mỗi nhịp và tự
/// dừng khi hàm trả về false. Đặt ở tầng trình bày vì đồng hồ là khái niệm của UI; logic
/// timeline vẫn nằm trong <c>StepRecorder</c> ở Core.
/// </summary>
public sealed class PlaybackController : IDisposable
{
    private readonly DispatcherTimer _timer;
    private Func<bool>? _advance;

    public PlaybackController(TimeSpan? interval = null)
    {
        _timer = new DispatcherTimer { Interval = interval ?? TimeSpan.FromMilliseconds(350) };
        _timer.Tick += OnTick;
    }

    public bool IsRunning => _timer.IsEnabled;

    public event EventHandler? Finished;

    public void Start(Func<bool> advance)
    {
        _advance = advance ?? throw new ArgumentNullException(nameof(advance));
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
        _advance = null;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (_advance is null || !_advance())
        {
            Stop();
            Finished?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Dispose()
    {
        _timer.Tick -= OnTick;
        Stop();
    }
}
