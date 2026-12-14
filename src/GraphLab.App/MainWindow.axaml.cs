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
    private readonly GraphService _service = new();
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
        try
        {
            var graph = candidate is not null
                ? _service.Load(candidate)
                : new Graph("(chưa nạp)", isDirected: false);

            _viewModel = new GraphViewModel(graph);
            DataContext = _viewModel;
            _viewModel.SetStatus($"Đã nạp {_viewModel.Graph}");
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
        catch (Exception ex)
        {
            _viewModel = new GraphViewModel(new Graph("(lỗi nạp)", isDirected: false));
            DataContext = _viewModel;
            _viewModel.SetStatus($"Không nạp được dữ liệu mẫu: {ex.Message}");
        }
    }

    private void SyncSlider()
    {
        _syncingSlider = true;
        TimelineSlider.Maximum = Math.Max(_viewModel.TotalSteps, 1);
        TimelineSlider.Value = _viewModel.CurrentIndex;
        _syncingSlider = false;
    }

    private async void OnOpen(object? sender, RoutedEventArgs e)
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

        try
        {
            // BR9: GraphService chỉ đổi Current sau khi tệp đã phân tích xong.
            _viewModel.SetGraph(_service.Load(path));
            _viewModel.SetStatus($"Đã nạp {_viewModel.Graph}");
            SyncSlider();
        }
        catch (Exception ex)
        {
            _viewModel.SetStatus($"Lỗi nạp tệp: {ex.Message}");
        }
    }

    private async void OnSave(object? sender, RoutedEventArgs e)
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

        try
        {
            _service.Save(path);
            _viewModel.SetStatus($"Đã lưu {Path.GetFileName(path)}");
        }
        catch (Exception ex)
        {
            _viewModel.SetStatus($"Lỗi lưu tệp: {ex.Message}");
        }
    }

    private void OnRun(object? sender, RoutedEventArgs e)
    {
        _viewModel.Run();
        SyncSlider();
    }

    private void OnStepBack(object? sender, RoutedEventArgs e)
    {
        _viewModel.StepBack();
        SyncSlider();
    }

    private void OnStepForward(object? sender, RoutedEventArgs e)
    {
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
    }

    private void OnTimelineSliderChanged(object? sender, Avalonia.Controls.Primitives.RangeBaseValueChangedEventArgs e)
    {
        if (_syncingSlider || _viewModel is null)
        {
            return;
        }

        _viewModel.Seek((int)Math.Round(e.NewValue));
    }

    private void OnExit(object? sender, RoutedEventArgs e) => Close();

    /// <summary>
    /// Phím tắt của vòng làm việc chính. Bỏ qua khi tiêu điểm đang ở ô chọn hoặc thanh tua:
    /// ở đó Space và các phím mũi tên đã có nghĩa riêng của chính ô đó.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Handled)
        {
            base.OnKeyDown(e);
            return;
        }

        var ctrl = e.KeyModifiers == KeyModifiers.Control;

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

        var inField = FocusManager?.GetFocusedElement() is ComboBox or Slider or TextBox;
        if (!inField && !ctrl)
        {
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
        var window = new Window
        {
            Title = "Về GraphLab",
            Width = 420,
            Height = 200,
            Content = new TextBlock
            {
                Margin = new Avalonia.Thickness(16),
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                Text = "GraphLab — trực quan hoá Dijkstra, A*, Ford–Fulkerson.\n" +
                       "Nhóm 69 · Đinh Thế Minh (202418942) · Đoàn Việt Hùng (202418910).",
            },
        };

        await window.ShowDialog(this);
    }

    protected override void OnClosed(EventArgs e)
    {
        _playback.Dispose();
        base.OnClosed(e);
    }
}
