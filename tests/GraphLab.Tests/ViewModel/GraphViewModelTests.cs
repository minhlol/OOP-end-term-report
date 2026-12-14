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
}
