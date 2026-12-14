using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.App.ViewModels;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Tests.TestSupport;

namespace GraphLab.Tests.ViewModel;

public class GraphViewModelTests
{
    private static Graph Load(string file) => new CsvGraphRepository().Load(TestData.Path(file));

    [Fact]
    [Trait("Owner", "Minh")]
    public void SetGraph_AnnouncesNewVertexListBeforeNewEndpoints()
    {
        // Giao diện dựa vào thứ tự này: combo Nguồn/Đích phải nhận danh sách đỉnh MỚI trước
        // khi SourceId/TargetId đổi sang id mới. Nếu không, combo (đang giữ danh sách cũ)
        // xoá lựa chọn và ghi null ngược vào ViewModel ⇒ Chạy báo BR6 ngay sau khi nạp đồ thị.
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));
        var events = new List<string>();
        viewModel.PropertyChanged += (_, e) => events.Add(e.PropertyName ?? string.Empty);

        viewModel.SetGraph(Load("grid-consistent.csv"));

        var listIndex = events.IndexOf(nameof(GraphViewModel.VertexIds));
        var endpointIndex = events.IndexOf(nameof(GraphViewModel.SourceId));
        Assert.True(listIndex >= 0, "phải báo đổi danh sách đỉnh");
        Assert.True(endpointIndex >= 0, "phải chọn lại nguồn mặc định");
        Assert.True(listIndex < endpointIndex, $"thứ tự sự kiện: {string.Join(", ", events)}");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void SetGraph_ChoosesEndpointsOfTheNewGraph_AndRunUsesThem()
    {
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));
        Assert.Equal("A", viewModel.SourceId);
        Assert.Equal("E", viewModel.TargetId);

        viewModel.SetGraph(Load("grid-consistent.csv"));

        Assert.Equal("00", viewModel.SourceId);
        Assert.Equal("34", viewModel.TargetId);

        viewModel.Run();

        Assert.Contains("700", viewModel.StatusText);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void NullFromComboBox_IsCoercedToEmptyString_InsteadOfClearingTheEndpoint()
    {
        // ComboBox ghi null ngược lại khi lựa chọn cũ không còn trong danh sách. Giữ null thì
        // mọi thông điệp lỗi in ra "đỉnh nguồn '' "; ép về chuỗi rỗng để trạng thái luôn là string.
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));

        viewModel.SourceId = null!;
        viewModel.TargetId = null!;

        Assert.Equal(string.Empty, viewModel.SourceId);
        Assert.Equal(string.Empty, viewModel.TargetId);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void HeuristicChoice_OnlyShowsUpForAStar()
    {
        // Chỉ A* đọc heuristic (AlgorithmFactory.Create); để ô chọn hiện với Dijkstra và
        // Ford–Fulkerson là hứa một tham số không có tác dụng.
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));
        var events = new List<string>();
        viewModel.PropertyChanged += (_, e) => events.Add(e.PropertyName ?? string.Empty);

        Assert.False(viewModel.ShowHeuristic);

        viewModel.SelectedAlgorithmId = "astar";
        Assert.True(viewModel.ShowHeuristic);

        viewModel.SelectedAlgorithmId = "ford-fulkerson";
        Assert.False(viewModel.ShowHeuristic);

        Assert.Contains(nameof(GraphViewModel.ShowHeuristic), events);

    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void TogglePlay_WithoutSteps_LeavesIsPlayingFalse()
    {
        // Timeline rỗng (chưa chạy, hoặc lần chạy bị từ chối): Phát không được đổi cờ,
        // nếu không đồng hồ chạy một nhịp rồi tự tắt và nút đứng ở chữ "Tạm dừng".
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));
        Assert.Equal(0, viewModel.TotalSteps);

        viewModel.TogglePlay();

        Assert.False(viewModel.IsPlaying);
        Assert.Equal("Phát", viewModel.PlayLabel);
        Assert.False(viewModel.CanPlay);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void PlayLabel_FollowsIsPlaying_AndRunStopsPlayback()
    {
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));
        viewModel.Run();
        var events = new List<string>();
        viewModel.PropertyChanged += (_, e) => events.Add(e.PropertyName ?? string.Empty);

        viewModel.TogglePlay();
        Assert.True(viewModel.IsPlaying);
        Assert.Equal("Tạm dừng", viewModel.PlayLabel);

        // Bấm Chạy giữa lúc đang phát: cờ phải tắt, nếu không đồng hồ phát tiếp lần chạy mới.
        viewModel.Run();
        Assert.False(viewModel.IsPlaying);
        Assert.Equal("Phát", viewModel.PlayLabel);
        Assert.Contains(nameof(GraphViewModel.PlayLabel), events);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void StepButtons_AreDisabledAtTimelineEnds()
    {
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));
        viewModel.Run();

        Assert.True(viewModel.CanPlay);
        Assert.False(viewModel.CanStepBack);
        Assert.True(viewModel.CanStepForward);

        while (viewModel.StepForward())
        {
        }

        Assert.False(viewModel.CanStepForward);
        Assert.True(viewModel.CanStepBack);
        Assert.True(viewModel.CanPlay, "ở bước cuối vẫn bấm Phát được để xem lại từ đầu");
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void SetGraph_StopsPlayback_AndStopPlaybackIsIdempotent()
    {
        var viewModel = new GraphViewModel(Load("small-weighted.csv"));
        viewModel.Run();
        viewModel.TogglePlay();
        Assert.True(viewModel.IsPlaying);

        viewModel.SetGraph(Load("grid-consistent.csv"));
        Assert.False(viewModel.IsPlaying);

        viewModel.StopPlayback();
        viewModel.StopPlayback();
        Assert.False(viewModel.IsPlaying);
    }
}
