using System;
using System.Linq;
using GraphLab.Core.Steps;

namespace GraphLab.App.ViewModels;

/// <summary>
/// Observer thứ hai: panel kết quả. Sự tồn tại của hai observer độc lập (view đồ thị và
/// panel kết quả) là bằng chứng chạy được cho mẫu Observer — cả hai cùng nhận một
/// <see cref="TimelineSnapshot"/> mà nguồn không biết chúng là ai.
/// </summary>
public sealed class ResultViewModel : ObservableObjectBase, IStepObserver
{
    private string _summary = "—";
    private string _cost = "—";
    private string _stepText = "0/0";

    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public string Cost
    {
        get => _cost;
        private set => SetProperty(ref _cost, value);
    }

    public string StepText
    {
        get => _stepText;
        private set => SetProperty(ref _stepText, value);
    }

    public void OnTimelineChanged(TimelineSnapshot snapshot)
    {
        StepText = $"{snapshot.CurrentIndex}/{snapshot.TotalSteps}";
        Summary = string.IsNullOrEmpty(snapshot.Description) ? "—" : snapshot.Description;

        Cost = snapshot.Metrics.TryGetValue("Chi phí", out var cost)
            ? $"Chi phí: {cost}"
            : snapshot.Metrics.TryGetValue("Luồng", out var flow)
                ? $"Luồng: {flow}"
                : "—";
    }

    /// <summary>
    /// Lần chạy bị từ chối: panel kết quả là chỗ người dùng đang nhìn, nên lý do phải hiện ở
    /// đây chứ không chỉ ở thanh trạng thái dưới cùng màn hình.
    /// </summary>
    public void ShowError(string message)
    {
        StepText = "0/0";
        Summary = message;
        Cost = "—";
    }
}
