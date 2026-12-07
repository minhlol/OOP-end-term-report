namespace GraphLab.Core.Steps;

/// <summary>
/// Người quan sát timeline (mẫu Observer). ViewModel cài giao diện này; Core không
/// biết giao diện nào tồn tại, và không phụ thuộc Avalonia.
/// </summary>
public interface IStepObserver
{
    void OnTimelineChanged(TimelineSnapshot snapshot);
}
