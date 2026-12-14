using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Algorithms;
using GraphLab.Core.Layout;
using GraphLab.Core.Model;
using GraphLab.Core.Steps;

namespace GraphLab.App.ViewModels;

/// <summary>
/// ViewModel chính (MVVM). Giữ <em>trạng thái giao diện</em>: đồ thị đang mở, thuật toán và
/// tham số đang chọn, kiểu bố trí, vị trí con trỏ timeline, đang phát hay tạm dừng.
/// Nó <b>không</b> chạy thuật toán và <b>không</b> đọc/ghi tệp — hai việc đó thuộc Core.
/// <para>
/// Không tham chiếu Avalonia: nhờ vậy kiểm thử được mà không cần dựng giao diện. Đồng hồ
/// phát lại do tầng View điều khiển bằng cách gọi <see cref="Advance"/>.
/// </para>
/// </summary>
public sealed class GraphViewModel : ObservableObjectBase, IStepObserver
{
    private Graph _graph;
    private LayoutResult _layout;
    private TimelineSnapshot _snapshot = TimelineSnapshot.Empty;

    private string _statusText = "Chưa nạp đồ thị.";
    private string _selectedAlgorithmId = "dijkstra";
    private string _selectedLayoutId = "radial";
    private string _selectedHeuristicId = "euclid";
    private string _sourceId = string.Empty;
    private string _targetId = string.Empty;
    private int _currentIndex;
    private int _totalSteps;
    private bool _isPlaying;

    public GraphViewModel(Graph graph)
    {
        _graph = graph ?? throw new ArgumentNullException(nameof(graph));
        _layout = LayoutFactory.Create(_selectedLayoutId).Compute(_graph);
        Recorder = new StepRecorder(new VisualizationState());
        Recorder.Subscribe(this);
        Recorder.Subscribe(Result);
        PickDefaultEndpoints();
    }

    public StepRecorder Recorder { get; }

    /// <summary>Observer thứ hai — panel kết quả tự cập nhật từ cùng một snapshot.</summary>
    public ResultViewModel Result { get; } = new();

    public Graph Graph => _graph;

    public LayoutResult Layout => _layout;

    public TimelineSnapshot Snapshot => _snapshot;

    public IReadOnlyList<string> AlgorithmIds => AlgorithmFactory.SupportedIds;

    public IReadOnlyList<string> LayoutIds { get; } = LayoutFactory.SupportedIds;

    public IReadOnlyList<string> HeuristicIds => HeuristicFactory.SupportedIds;

    public IReadOnlyList<string> VertexIds =>
        _graph.Vertices.Select(v => v.Id).ToArray();

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public int CurrentIndex
    {
        get => _currentIndex;
        private set
        {
            if (SetProperty(ref _currentIndex, value))
            {
                NotifyTimelineState();
            }
        }
    }

    public int TotalSteps
    {
        get => _totalSteps;
        private set
        {
            if (SetProperty(ref _totalSteps, value))
            {
                NotifyTimelineState();
            }
        }
    }

    public string StepLabel => $"{CurrentIndex}/{TotalSteps}";

    /// <summary>Thanh tua và nút Phát chỉ có nghĩa khi đã chạy ra ít nhất một bước.</summary>
    public bool CanPlay => TotalSteps > 0;

    public bool CanStepBack => CurrentIndex > 0;

    public bool CanStepForward => CurrentIndex < TotalSteps;

    public bool IsPlaying
    {
        get => _isPlaying;
        private set
        {
            if (SetProperty(ref _isPlaying, value))
            {
                OnPropertyChanged(nameof(PlayLabel));
            }
        }
    }

    /// <summary>Chữ trên nút phát: đổi theo trạng thái để biết bấm lần nữa là tạm dừng.</summary>
    public string PlayLabel => IsPlaying ? "Tạm dừng" : "Phát";

    private void NotifyTimelineState()
    {
        OnPropertyChanged(nameof(StepLabel));
        OnPropertyChanged(nameof(CanPlay));
        OnPropertyChanged(nameof(CanStepBack));
        OnPropertyChanged(nameof(CanStepForward));
    }

    public string SelectedAlgorithmId
    {
        get => _selectedAlgorithmId;
        set
        {
            if (SetProperty(ref _selectedAlgorithmId, value))
            {
                OnPropertyChanged(nameof(ShowHeuristic));
            }
        }
    }

    /// <summary>
    /// Ô chọn heuristic chỉ có nghĩa với A* — <c>AlgorithmFactory</c> bỏ qua tham số này cho
    /// Dijkstra và Ford–Fulkerson. Hiện nó ở mọi lúc chỉ khiến người dùng tưởng nó có tác dụng.
    /// </summary>
    public bool ShowHeuristic =>
        string.Equals(SelectedAlgorithmId, "astar", StringComparison.OrdinalIgnoreCase);

    public string SelectedHeuristicId
    {
        get => _selectedHeuristicId;
        set => SetProperty(ref _selectedHeuristicId, value);
    }

    public string SelectedLayoutId
    {
        get => _selectedLayoutId;
        set
        {
            if (SetProperty(ref _selectedLayoutId, value))
            {
                ApplyLayout();
            }
        }
    }

    /// <summary>
    /// Nguồn và đích. Không cho nhận <c>null</c>: combo box ghi null ngược lại mỗi khi danh
    /// sách đỉnh đổi và lựa chọn cũ không còn trong danh sách — nếu để lọt thì BR6 báo
    /// "đỉnh nguồn '' không có trong đồ thị" ngay sau khi vừa nạp đồ thị mới.
    /// </summary>
    public string SourceId
    {
        get => _sourceId;
        set => SetProperty(ref _sourceId, value ?? string.Empty);
    }

    public string TargetId
    {
        get => _targetId;
        set => SetProperty(ref _targetId, value ?? string.Empty);
    }

    /// <summary>UC4: chạy thuật toán đang chọn trên đồ thị đang mở.</summary>
    public void Run()
    {
        IsPlaying = false;

        try
        {
            Recorder.Clear();
            var algorithm = AlgorithmFactory.Create(SelectedAlgorithmId, SelectedHeuristicId);
            var parameters = new AlgorithmParameters(SourceId, TargetId, SelectedHeuristicId);
            var run = algorithm.Solve(_graph, parameters, Recorder);
            StatusText = run.Summary;
            Recorder.SeekTo(0);
        }
        catch (Exception ex) when (ex is GraphLab.Core.Error.GraphLabException or ArgumentException)
        {
            Recorder.Clear();
            StatusText = ex.Message;
            Result.ShowError(ex.Message);
        }
    }

    /// <summary>UC5: tua một bước.</summary>
    public bool StepForward() => Recorder.StepForward();

    public bool StepBack() => Recorder.StepBack();

    public void Seek(int index) => Recorder.SeekTo(index);

    /// <summary>UC6: tầng View gọi hàm này theo nhịp đồng hồ.</summary>
    public bool Advance()
    {
        if (!Recorder.StepForward())
        {
            IsPlaying = false;
            return false;
        }

        return true;
    }

    public void TogglePlay()
    {
        // Timeline rỗng: không có gì để phát, và bật cờ lên chỉ khiến đồng hồ chạy một nhịp vô ích.
        if (Recorder.Count == 0)
        {
            return;
        }

        if (Recorder.IsAtEnd)
        {
            Recorder.SeekTo(0);
        }

        IsPlaying = !IsPlaying;
    }

    /// <summary>Dừng phát lại; gọi lại bao nhiêu lần cũng được (đổi việc giữa chừng thì dừng).</summary>
    public void StopPlayback() => IsPlaying = false;

    /// <summary>UC1: thay đồ thị đang mở (do <c>GraphService</c> nạp thành công).</summary>
    public void SetGraph(Graph graph)
    {
        _graph = graph ?? throw new ArgumentNullException(nameof(graph));
        IsPlaying = false;
        Recorder.Clear();
        ApplyLayout();

        // Thứ tự quan trọng: phải báo đổi danh sách đỉnh TRƯỚC khi chọn nguồn/đích mặc định.
        // Nếu không, lúc chọn thì combo vẫn giữ danh sách đỉnh cũ, không có id mới ⇒ combo
        // xoá lựa chọn và ghi null ngược vào SourceId/TargetId, rồi Chạy báo BR6.
        OnPropertyChanged(nameof(VertexIds));
        OnPropertyChanged(nameof(Graph));
        PickDefaultEndpoints();
    }

    /// <summary>UC7: đổi kiểu bố trí — không được đổi kết quả thuật toán.</summary>
    public void ApplyLayout()
    {
        _layout = LayoutFactory.Create(SelectedLayoutId).Compute(_graph);
        OnPropertyChanged(nameof(Layout));
    }

    public void SetStatus(string text) => StatusText = text;

    /// <summary>Observer: cập nhật vị trí con trỏ và đẩy ảnh chụp cho tầng vẽ.</summary>
    public void OnTimelineChanged(TimelineSnapshot snapshot)
    {
        _snapshot = snapshot;
        CurrentIndex = snapshot.CurrentIndex;
        TotalSteps = snapshot.TotalSteps;
        OnPropertyChanged(nameof(Snapshot));
    }

    private void PickDefaultEndpoints()
    {
        var ids = _graph.Vertices.Select(v => v.Id).ToArray();
        SourceId = ids.FirstOrDefault() ?? string.Empty;
        TargetId = ids.Length > 1 ? ids[^1] : SourceId;
    }
}
