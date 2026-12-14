using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using GraphLab.App.ViewModels;
using GraphLab.Core.Rendering;

namespace GraphLab.App.Controls;

/// <summary>
/// Khung vẽ đồ thị. Chỉ giữ <em>trạng thái khung nhìn</em> (hệ toạ độ hiện tại) và chuyển
/// thao tác chuột thành lời gọi <see cref="ViewportTransform"/>; mọi phép vẽ nằm ở
/// <see cref="GraphRenderer"/> và mọi phép tính toạ độ nằm ở Core. Nhờ vậy zoom/pan không
/// đụng tới nghiệp vụ, và bố trí không cần biết tới khung nhìn.
/// </summary>
public sealed class GraphCanvas : Control
{
    public static readonly StyledProperty<GraphViewModel?> ViewModelProperty =
        AvaloniaProperty.Register<GraphCanvas, GraphViewModel?>(nameof(ViewModel));

    private readonly GraphRenderer _renderer = new();

    private ViewportTransform _view = ViewportTransform.Identity;
    private bool _viewInitialised;
    private string? _viewSignature;
    private DispatcherTimer? _pulseTimer;
    private double _pulse;

    public GraphCanvas()
    {
        ViewModelProperty.Changed.AddClassHandler<GraphCanvas>((canvas, _) => canvas.OnViewModelChanged());
        ClipToBounds = true;
    }

    public GraphViewModel? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <summary>Hệ số phóng hiện tại.</summary>
    public double Zoom => _view.Scale;

    /// <summary>Đặt khung nhìn lại để toàn bộ đồ thị nằm trong khung.</summary>
    public void FitToView()
    {
        if (ViewModel is null || Bounds.Width <= 0 || Bounds.Height <= 0)
        {
            return;
        }

        _view = ComputeFit();
        _viewInitialised = true;
        MarkManualView();
        InvalidateVisual();
    }

    /// <summary>Phóng quanh một điểm trên màn hình (thường là vị trí con trỏ).</summary>
    public void ZoomAt(Point anchor, double factor)
    {
        if (ViewModel is null || Bounds.Width <= 0 || Bounds.Height <= 0)
        {
            return;
        }

        _view = _view.ZoomAt(factor, new Vector2(anchor.X, anchor.Y), Bounds.Width, Bounds.Height);
        MarkManualView();
        InvalidateVisual();
    }

    public void PanBy(double dx, double dy)
    {
        if (ViewModel is null)
        {
            return;
        }

        _view = _view.Pan(dx, dy);
        MarkManualView();
        InvalidateVisual();
    }

    /// <summary>
    /// Ghi nhận khung nhìn do người dùng đặt: đóng dấu chữ ký để lần vẽ sau không tự fit lại
    /// và xoá mất thao tác zoom/pan vừa thực hiện.
    /// </summary>
    private void MarkManualView()
    {
        _viewInitialised = true;
        _viewSignature = ViewModel is { } vm ? SignatureOf(vm) : null;
    }

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width;
        var height = Bounds.Height;
        if (width <= 0 || height <= 0 || ViewModel is not { } vm)
        {
            return;
        }

        var signature = SignatureOf(vm);
        if (!_viewInitialised || !string.Equals(_viewSignature, signature, StringComparison.Ordinal))
        {
            _view = ComputeFit();
            _viewInitialised = true;
            _viewSignature = signature;
        }

        _renderer.Draw(context, vm.Graph, vm.Layout, vm.Snapshot, _view, width, height, _pulse);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _pulseTimer?.Stop();
        _pulseTimer = null;
        base.OnDetachedFromVisualTree(e);
    }

    private ViewportTransform ComputeFit()
    {
        var positions = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
        foreach (var vertex in ViewModel!.Graph.Vertices)
        {
            positions[vertex.Id] = ViewModel.Layout.PositionOf(vertex.Id);
        }

        return ViewportTransform.Fit(positions, Bounds.Width, Bounds.Height, 72);
    }

    private static string SignatureOf(GraphViewModel vm) =>
        $"{vm.Graph.Name}|{vm.Graph.VertexCount}|{vm.Graph.EdgeCount}|{vm.Layout.StrategyId}";

    private void OnViewModelChanged()
    {
        if (ViewModel is { } vm)
        {
            vm.PropertyChanged += (_, e) =>
            {
                switch (e.PropertyName)
                {
                    case nameof(GraphViewModel.Snapshot):
                        StartPulse();
                        break;
                    case nameof(GraphViewModel.Layout):
                    case nameof(GraphViewModel.Graph):
                        InvalidateVisual();
                        break;
                }
            };
        }

        _viewInitialised = false;
        InvalidateVisual();
    }

    /// <summary>
    /// Nhịp sáng ngắn sau mỗi bước mới. Đồng hồ nằm ở tầng trình bày vì thời gian là khái
    /// niệm của giao diện; Core chỉ phát ảnh chụp bất biến và không biết có ai đang phát lại.
    /// </summary>
    private void StartPulse()
    {
        _pulse = 1;

        _pulseTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(45) };
        _pulseTimer.Tick -= OnPulseTick;
        _pulseTimer.Tick += OnPulseTick;
        _pulseTimer.Start();

        InvalidateVisual();
    }

    private void OnPulseTick(object? sender, EventArgs e)
    {
        _pulse -= 0.25;
        if (_pulse <= 0)
        {
            _pulse = 0;
            _pulseTimer?.Stop();
        }

        InvalidateVisual();
    }
}
