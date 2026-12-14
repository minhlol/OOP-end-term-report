using System;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using GraphLab.App.Controls;
using GraphLab.App.ViewModels;
using GraphLab.Core.Model;
using GraphLab.Core.Services;

namespace GraphLab.App;

public partial class MainWindow : Window
{
    private GraphService _service = new();
    private readonly PlaybackController _playback = new();
    private GraphViewModel _viewModel = null!;
    private bool _syncingSlider;
    private Avalonia.Point? _panOrigin;

    public MainWindow()
    {
        InitializeComponent();
        Bootstrap();
    }

    /// <summary>
    /// Nạp đồ thị mẫu nếu tìm thấy; nếu không, mở với đồ thị rỗng để người dùng tự chọn tệp.
    /// Tìm bằng <see cref="Program.FindData"/> nên đi ngược được từ <c>bin/Debug/net10.0/</c>
    /// lên gốc repo, không chỉ nhìn đúng một thư mục cạnh tệp chạy.
    /// </summary>
    private void Bootstrap()
    {
        var candidate = Program.FindData("small-weighted.csv");
        string? loadError = null;
        Graph graph;

        try
        {
            graph = candidate is not null
                ? _service.Load(candidate)
                : new Graph("(chưa nạp)", isDirected: false);
        }
        catch (Exception ex)
        {
            graph = new Graph("(lỗi nạp)", isDirected: false);
            loadError = ex.Message;
        }

        // Service và ViewModel phải giữ cùng một đồ thị: nếu không, "Lưu" sẽ ghi đồ thị
        // của service chứ không phải đồ thị đang hiện trên màn hình.
        if (!ReferenceEquals(_service.Current, graph))
        {
            _service = new GraphService(graph);
        }

        _viewModel = new GraphViewModel(graph);
        DataContext = _viewModel;
        WireViewModel();

        if (loadError is null)
        {
            _viewModel.SetStatus($"Đã nạp {_viewModel.Graph}");
        }
        else
        {
            Fail($"Không nạp được dữ liệu mẫu: {loadError}");
        }
    }

    /// <summary>
    /// Nối ViewModel với thanh tua và đồng hồ phát lại. Tách riêng để cả nhánh nạp lỗi cũng
    /// được nối: nếu chỉ nối trong nhánh thành công thì sau một lần nạp lỗi, thanh tua đứng im.
    /// </summary>
    private void WireViewModel()
    {
        _viewModel.PropertyChanged += (_, e) =>
        {
            // Con trỏ đổi trong lúc phát thì không có thông báo TotalSteps nào cả, nên
            // phải nghe cả hai: nghe mỗi TotalSteps là thanh tua đứng im khi bấm Phát.
            if (e.PropertyName is nameof(GraphViewModel.TotalSteps) or nameof(GraphViewModel.CurrentIndex))
            {
                SyncSlider();
            }
        };

        // Phát hết bước: Advance() đã đặt IsPlaying = false nên không được gọi TogglePlay
        // thẳng (nó thấy IsAtEnd sẽ tua về 0 rồi bật cờ lên lại, kẹt ở trạng thái "đang phát").
        _playback.Finished += (_, _) =>
        {
            if (_viewModel.IsPlaying)
            {
                _viewModel.TogglePlay();
            }

            SyncSlider();
        };
    }

    private void SyncSlider()
    {
        _syncingSlider = true;
        TimelineSlider.Maximum = Math.Max(_viewModel.TotalSteps, 1);
        TimelineSlider.Value = _viewModel.CurrentIndex;
        _syncingSlider = false;
    }

    /// <summary>Dừng đồng hồ và trạng thái phát — gọi trước mọi việc người dùng tự điều khiển.</summary>
    private void StopPlayback()
    {
        _playback.Stop();
        _viewModel.StopPlayback();
    }

    /// <summary>Lỗi nạp/lưu: hiện ở cả thanh trạng thái lẫn panel kết quả, chỗ người dùng đang nhìn.</summary>
    private void Fail(string message)
    {
        _viewModel.SetStatus(message);
        _viewModel.Result.ShowError(message);
    }

    private async void OnOpen(object? sender, RoutedEventArgs e)
    {
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Mở đồ thị",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("Đồ thị GraphLab") { Patterns = new[] { "*.csv", "*.json" } },
                },
            });

            var path = files.FirstOrDefault()?.TryGetLocalPath();
            if (path is null)
            {
                return;
            }

            // BR9: GraphService chỉ đổi Current sau khi tệp đã phân tích xong.
            var loaded = _service.Load(path);
            StopPlayback();
            _viewModel.SetGraph(loaded);
            _viewModel.SetStatus($"Đã nạp {_viewModel.Graph}");
            SyncSlider();
        }
        catch (Exception ex)
        {
            Fail($"Lỗi nạp tệp: {ex.Message}");
        }
    }

    private async void OnSave(object? sender, RoutedEventArgs e)
    {
        try
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Lưu đồ thị",
                DefaultExtension = "csv",
                SuggestedFileName = "graph.csv",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } },
                    new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } },
                },
            });

            var path = file?.TryGetLocalPath();
            if (path is null)
            {
                return;
            }

            _service.Save(path);
            _viewModel.SetStatus($"Đã lưu {Path.GetFileName(path)}");
        }
        catch (Exception ex)
        {
            Fail($"Lỗi lưu tệp: {ex.Message}");
        }
    }

    private void OnRun(object? sender, RoutedEventArgs e)
    {
        StopPlayback();
        _viewModel.Run();
        SyncSlider();
        CanvasHost.Focus();
    }

    private void OnStepBack(object? sender, RoutedEventArgs e)
    {
        StopPlayback();
        _viewModel.StepBack();
        SyncSlider();
    }

    private void OnStepForward(object? sender, RoutedEventArgs e)
    {
        StopPlayback();
        _viewModel.StepForward();
        SyncSlider();
    }

    private void OnPlay(object? sender, RoutedEventArgs e)
    {
        _viewModel.TogglePlay();

        if (_viewModel.IsPlaying)
        {
            _playback.Start(_viewModel.Advance);
        }
        else
        {
            _playback.Stop();
        }

        // Trả tiêu điểm về khung vẽ để phím Space / ← / → luôn có tác dụng như nhãn ghi.
        CanvasHost.Focus();
    }

    private void OnTimelineSliderChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_syncingSlider || _viewModel is null)
        {
            return;
        }

        StopPlayback();
        _viewModel.Seek((int)Math.Round(e.NewValue));
    }

    private void OnExit(object? sender, RoutedEventArgs e) => Close();

    /// <summary>
    /// Phím tắt của vòng làm việc chính. Nhường phím cho ô chọn, thanh tua và nút đang có
    /// tiêu điểm: ở đó Space và các phím mũi tên đã có nghĩa riêng (mở danh sách, kéo, bấm nút).
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Handled)
        {
            base.OnKeyDown(e);
            return;
        }

        var ctrl = e.KeyModifiers.HasFlag(KeyModifiers.Control) && !e.KeyModifiers.HasFlag(KeyModifiers.Alt);

        if (ctrl && e.Key == Key.O)
        {
            e.Handled = true;
            OnOpen(this, new RoutedEventArgs());
            return;
        }

        if (ctrl && e.Key == Key.S)
        {
            e.Handled = true;
            OnSave(this, new RoutedEventArgs());
            return;
        }

        if (ctrl && e.Key == Key.D0)
        {
            e.Handled = true;
            GraphSurface.FitToView();
            return;
        }

        if (ctrl && e.Key is Key.Left or Key.Right or Key.Up or Key.Down)
        {
            const double panStep = 40;
            var dx = e.Key == Key.Left ? panStep : e.Key == Key.Right ? -panStep : 0;
            var dy = e.Key == Key.Up ? panStep : e.Key == Key.Down ? -panStep : 0;
            GraphSurface.PanBy(dx, dy);
            e.Handled = true;
            return;
        }

        var inField = FocusManager?.GetFocusedElement() is ComboBox or Slider or TextBox or Button or MenuItem;
        if (!inField && !ctrl)
        {
            var centre = new Avalonia.Point(GraphSurface.Bounds.Width / 2, GraphSurface.Bounds.Height / 2);
            switch (e.Key)
            {
                case Key.Space:
                    e.Handled = true;
                    OnPlay(this, new RoutedEventArgs());
                    return;
                case Key.Left:
                    e.Handled = true;
                    OnStepBack(this, new RoutedEventArgs());
                    return;
                case Key.Right:
                    e.Handled = true;
                    OnStepForward(this, new RoutedEventArgs());
                    return;
                case Key.OemPlus or Key.Add:
                    e.Handled = true;
                    GraphSurface.ZoomAt(centre, 1.15);
                    return;
                case Key.OemMinus or Key.Subtract:
                    e.Handled = true;
                    GraphSurface.ZoomAt(centre, 1 / 1.15);
                    return;
            }
        }

        base.OnKeyDown(e);
    }

    private void OnFitView(object? sender, RoutedEventArgs e) => GraphSurface.FitToView();

    /// <summary>Cuộn chuột: phóng quanh con trỏ, nên điểm đang xem không bị trôi.</summary>
    private void OnCanvasWheel(object? sender, PointerWheelEventArgs e)
    {
        var factor = e.Delta.Y >= 0 ? 1.15 : 1 / 1.15;
        GraphSurface.ZoomAt(e.GetPosition(GraphSurface), factor);
        e.Handled = true;
    }

    private void OnCanvasPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            GraphSurface.FitToView();
            return;
        }

        if (!e.GetCurrentPoint(CanvasHost).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _panOrigin = e.GetPosition(CanvasHost);
        e.Pointer.Capture(CanvasHost);
    }

    private void OnCanvasMoved(object? sender, PointerEventArgs e)
    {
        if (_panOrigin is not { } origin)
        {
            return;
        }

        var current = e.GetPosition(CanvasHost);
        GraphSurface.PanBy(current.X - origin.X, current.Y - origin.Y);
        _panOrigin = current;
    }

    private void OnCanvasReleased(object? sender, PointerReleasedEventArgs e)
    {
        _panOrigin = null;
        e.Pointer.Capture(null);
    }

    private void OnCanvasCaptureLost(object? sender, PointerCaptureLostEventArgs e) => _panOrigin = null;

    private async void OnAbout(object? sender, RoutedEventArgs e)
    {
        var close = new Button { Content = "OK", IsDefault = true, IsCancel = true, MinWidth = 80 };
        var window = new Window
        {
            Title = "Về GraphLab",
            Width = 420,
            Height = 220,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(16),
                Spacing = 14,
                Children =
                {
                    new TextBlock
                    {
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        Text = "GraphLab — trực quan hoá Dijkstra, A*, Ford–Fulkerson.\n" +
                               "Nhóm 69 · Đinh Thế Minh (202418942) · Đoàn Việt Hùng (202418910).",
                    },
                    close,
                },
            },
        };

        // Nút OK vừa nhận Enter (IsDefault) vừa nhận Esc (IsCancel) — hộp thoại đóng được bằng bàn phím.
        close.Click += (_, _) => window.Close();
        await window.ShowDialog(this);
    }

    protected override void OnClosed(EventArgs e)
    {
        _playback.Dispose();
        base.OnClosed(e);
    }
}
