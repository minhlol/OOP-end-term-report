using System.Collections.Generic;
using GraphLab.Core.Model;
using GraphLab.Core.Steps;
using Xunit;

namespace GraphLab.Tests.Steps;

public class StepRecorderTests
{
    private sealed class CollectingObserver : IStepObserver
    {
        public List<TimelineSnapshot> Snapshots { get; } = new();

        public void OnTimelineChanged(TimelineSnapshot snapshot) => Snapshots.Add(snapshot);
    }

    private static (VisualizationState, StepRecorder) Create()
    {
        var state = new VisualizationState();
        return (state, new StepRecorder(state));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR10_VertexStep_UndoRestoresPreviousState()
    {
        var (state, recorder) = Create();
        var before = new VertexVisualState();
        var after = new VertexVisualState("5", IsHighlighted: true, IsSettled: true);

        recorder.Record(new VertexStateStep(state, "a", before, after));
        Assert.Equal(after, state.GetVertex("a"));

        recorder.StepBack();
        Assert.Equal(before, state.GetVertex("a"));

        recorder.StepForward();
        Assert.Equal(after, state.GetVertex("a"));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR10_EdgeStep_UndoRestoresPreviousState()
    {
        var (state, recorder) = Create();
        var before = new EdgeVisualState();
        var after = new EdgeVisualState("4/7", IsHighlighted: true);

        recorder.Record(new EdgeStateStep(state, "e1", before, after));
        Assert.Equal(after, state.GetEdge("e1"));

        recorder.StepBack();
        Assert.Equal(before, state.GetEdge("e1"));
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR10_MetricStep_UndoRestoresPreviousValue()
    {
        var (state, recorder) = Create();
        state.SetMetric("luồng", 10);

        recorder.Record(new MetricUpdateStep(state, "luồng", before: 10, after: 23));
        Assert.Equal(23d, state.GetMetric("luồng")!.Value);

        recorder.StepBack();
        Assert.Equal(10d, state.GetMetric("luồng")!.Value);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR10_FlowStep_UndoRestoresResidualCapacity()
    {
        var (state, recorder) = Create();
        var a = new Vertex("s");
        var b = new Vertex("t");
        var forward = new ResidualArc("e1+", a, b, isReverse: false, residualCapacity: 7);
        var reverse = new ResidualArc("e1-", b, a, isReverse: true, residualCapacity: 0);

        recorder.Record(new FlowStateStep(new[]
        {
            (forward, 7.0, 3.0),
            (reverse, 0.0, 4.0),
        }));

        Assert.Equal(3, forward.ResidualCapacity);
        Assert.Equal(4, reverse.ResidualCapacity);

        recorder.StepBack();

        Assert.Equal(7, forward.ResidualCapacity);
        Assert.Equal(0, reverse.ResidualCapacity);
        _ = state;
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void BR10_HighlightPathStep_UndoRestoresPreviousPath()
    {
        var (state, recorder) = Create();
        state.SetHighlightedPath(new[] { "s", "t" });

        recorder.Record(new HighlightPathStep(state, new[] { "s", "t" }, new[] { "s", "m", "t" }));
        Assert.Equal(new[] { "s", "m", "t" }, state.HighlightedPath);

        recorder.StepBack();
        Assert.Equal(new[] { "s", "t" }, state.HighlightedPath);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void Record_AppliesStepAndAdvancesCursor()
    {
        var (state, recorder) = Create();

        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState(), new VertexVisualState("1")));
        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState("1"), new VertexVisualState("2")));

        Assert.Equal(2, recorder.Count);
        Assert.Equal(2, recorder.Cursor);
        Assert.True(recorder.IsAtEnd);
        Assert.Equal("2", state.GetVertex("a").Label);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void SeekTo_ReplaysAndRewinds()
    {
        var (state, recorder) = Create();
        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState(), new VertexVisualState("1")));
        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState("1"), new VertexVisualState("2")));
        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState("2"), new VertexVisualState("3")));

        recorder.SeekTo(0);
        Assert.Equal(new VertexVisualState(), state.GetVertex("a"));

        recorder.SeekTo(2);
        Assert.Equal("2", state.GetVertex("a").Label);

        recorder.SeekTo(99);
        Assert.Equal("3", state.GetVertex("a").Label);
        Assert.True(recorder.IsAtEnd);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void Record_AfterRewind_TruncatesFutureSteps()
    {
        var (state, recorder) = Create();
        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState(), new VertexVisualState("1")));
        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState("1"), new VertexVisualState("2")));

        recorder.SeekTo(1);
        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState("1"), new VertexVisualState("9")));

        Assert.Equal(2, recorder.Count);
        Assert.Equal("9", state.GetVertex("a").Label);
        recorder.SeekTo(1);
        Assert.Equal("1", state.GetVertex("a").Label);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void Observer_ReceivesSnapshotOnEveryChange()
    {
        var (state, recorder) = Create();
        var observer = new CollectingObserver();
        recorder.Subscribe(observer);

        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState(), new VertexVisualState("1")));
        recorder.StepBack();

        Assert.Equal(2, observer.Snapshots.Count);
        Assert.Equal(1, observer.Snapshots[0].CurrentIndex);
        Assert.Equal(0, observer.Snapshots[1].CurrentIndex);
    }

    [Fact]
    [Trait("Owner", "Minh")]
    public void Unsubscribe_StopsNotifications()
    {
        var (state, recorder) = Create();
        var observer = new CollectingObserver();
        recorder.Subscribe(observer);
        recorder.Unsubscribe(observer);

        recorder.Record(new VertexStateStep(state, "a", new VertexVisualState(), new VertexVisualState("1")));

        Assert.Empty(observer.Snapshots);
    }
}
