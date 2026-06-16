using TraTech.BpmnInterpreter.Abstractions;
using TraTech.BpmnInterpreter.Core;
using TraTech.BpmnInterpreter.Core.SequenceElements;
using TraTech.BpmnInterpreter.Tests.Helpers;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class SequenceProcessorTests
{
    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenLinearFlowAndDefaultDecision_ProcessesElementsInSequence()
    {
        var callLog = new List<string>();
        var processor = BuildProcessor("linear-flow.bpmn", callLog);

        await processor.StartAsync();

        AssertCallLog(callLog, "StartEvent_1", "Task_1", "EndEvent_1");
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenGatewayOverridesNext_MarksNonChosenBranchAsDontProcess()
    {
        var callLog = new List<string>();
        var boundaryCallLog = new List<string>();
        SequenceNextDecision Decision(BpmnSequenceElement element)
            => element.Id == "Gateway_1"
                ? SequenceNextDecision.WithNext(element.NextElements.Single(e => e.Id == "Task_2"))
                : SequenceNextDecision.UseDefault();

        var processor = BuildProcessor("gateway-boundary.bpmn", callLog, boundaryCallLog, Decision);

        await processor.StartAsync();

        Assert.DoesNotContain("Task_3", callLog);
        Assert.Contains("Task_2", callLog);
        Assert.Contains("Task_4", callLog);
        Assert.Contains("EndEvent_1", callLog);
        AssertCallLogContains(boundaryCallLog, "BoundaryEvent_1", "BoundaryEvent_2");
        Assert.Equal(2, boundaryCallLog.Count);
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenHandlerReturnsNone_DoesNotScheduleNextElements()
    {
        var callLog = new List<string>();
        SequenceNextDecision Decision(BpmnSequenceElement element)
            => element.Id == "StartEvent_1"
                ? SequenceNextDecision.None()
                : SequenceNextDecision.UseDefault();

        var processor = BuildProcessor("linear-flow.bpmn", callLog, decisionFactory: Decision);

        await processor.StartAsync();

        AssertCallLog(callLog, "StartEvent_1");
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenCalledTwice_ResetsExecutionStateAndProcessesAgain()
    {
        var callLog = new List<string>();
        var processor = BuildProcessor("linear-flow.bpmn", callLog);

        await processor.StartAsync();
        await processor.StartAsync();

        AssertCallLog(callLog, "StartEvent_1", "Task_1", "EndEvent_1", "StartEvent_1", "Task_1", "EndEvent_1");
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenSequenceHasNoStartEvent_ThrowsInvalidOperationException()
    {
        var processor = BuildProcessor("no-start-event.bpmn", []);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => processor.StartAsync());

        Assert.Contains("does not have a StartEvent", exception.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenSequenceHasNoEndEvent_ThrowsInvalidOperationException()
    {
        var processor = BuildProcessor("no-end-event.bpmn", []);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => processor.StartAsync());

        Assert.Contains("does not have an EndEvent", exception.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenCancellationAlreadyRequested_ThrowsOperationCanceledException()
    {
        var callLog = new List<string>();
        var processor = BuildProcessor("linear-flow.bpmn", callLog);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => processor.StartAsync(cts.Token));
        Assert.Empty(callLog);
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenHandlerCallsStop_StopsProcessingRemainingElements()
    {
        var callLog = new List<string>();
        var sequence = BpmnTestFactory.CreateSequence("linear-flow.bpmn");
        var stopHandler = new StopOnFirstElementHandler(callLog);

        var processor = new SequenceProcessorBuilder()
            .WithBpmnSequence(sequence)
            .WithDefaultElementHandler(stopHandler)
            .WithDefaultBoundaryElementHandler(new RecordingBoundaryEventHandler([]))
            .Build<SequenceProcessor>();

        await processor.StartAsync();

        AssertCallLog(callLog, "StartEvent_1");
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenElementHandlerMissing_ThrowsKeyNotFoundException()
    {
        var sequence = BpmnTestFactory.CreateSequence("linear-flow.bpmn");
        var processor = new SequenceProcessorBuilder()
            .WithBpmnSequence(sequence)
            .Build<SequenceProcessor>();

        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => processor.StartAsync());

        Assert.Contains("ElementHandler", exception.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenBoundaryHandlerMissing_ThrowsKeyNotFoundException()
    {
        var callLog = new List<string>();
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");
        var processor = new SequenceProcessorBuilder()
            .WithBpmnSequence(sequence)
            .WithDefaultElementHandler(new RecordingSequenceElementHandler(callLog))
            .Build<SequenceProcessor>();

        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => processor.StartAsync());

        Assert.Contains("BoundaryElementHandler", exception.Message);
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenCanceledDuringHandler_ThrowsOperationCanceledExceptionAndStopsFurtherProcessing()
    {
        var callLog = new List<string>();
        var sequence = BpmnTestFactory.CreateSequence("linear-flow.bpmn");
        var startProcessingSignal = new System.Threading.Tasks.TaskCompletionSource<bool>(
            System.Threading.Tasks.TaskCreationOptions.RunContinuationsAsynchronously);

        var processor = new SequenceProcessorBuilder()
            .WithBpmnSequence(sequence)
            .WithDefaultElementHandler(new DelayAndObserveCancellationHandler(callLog, startProcessingSignal))
            .WithDefaultBoundaryElementHandler(new RecordingBoundaryEventHandler([]))
            .Build<SequenceProcessor>();

        using var cts = new CancellationTokenSource();
        var runTask = processor.StartAsync(cts.Token);

        await startProcessingSignal.Task;
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => runTask);
        AssertCallLog(callLog, "StartEvent_1");
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenOverrideNextTargetsNonOutgoingElement_DoesNotFollowDefaultOutgoingPath()
    {
        var callLog = new List<string>();
        SequenceNextDecision Decision(BpmnSequenceElement element)
            => element.Id == "StartEvent_1"
                ? SequenceNextDecision.WithNext(element.NextElements.Single(e => e.Id == "Task_1").NextElements.Single(e => e.Id == "EndEvent_1"))
                : SequenceNextDecision.UseDefault();

        var processor = BuildProcessor("linear-flow.bpmn", callLog, decisionFactory: Decision);

        await processor.StartAsync();

        AssertCallLog(callLog, "StartEvent_1");
    }

    [Fact]
    public async System.Threading.Tasks.Task StartAsync_WhenHandlerUsesContext_ProvidesConfiguredProcessorSequenceAndDataMap()
    {
        var callLog = new List<string>();
        var dataMap = new DataMap();
        var sequence = BpmnTestFactory.CreateSequence("linear-flow.bpmn");
        var capturingHandler = new CapturingContextHandler(callLog);

        var processor = new SequenceProcessorBuilder()
            .WithBpmnSequence(sequence)
            .WithDataMap(dataMap)
            .WithDefaultElementHandler(capturingHandler)
            .WithDefaultBoundaryElementHandler(new RecordingBoundaryEventHandler([]))
            .Build<SequenceProcessor>();

        await processor.StartAsync();

        Assert.Same(processor, capturingHandler.LastContext!.SequenceProcessor);
        Assert.Same(sequence, capturingHandler.LastContext.Sequence);
        Assert.Same(dataMap, capturingHandler.LastContext.DataMap);
        Assert.True(dataMap.TryGet("LastHandledElementId", out string? lastHandled));
        Assert.Equal("EndEvent_1", lastHandled);
    }

    private static SequenceProcessor BuildProcessor(
        string diagramFile,
        ICollection<string> callLog,
        ICollection<string>? boundaryCallLog = null,
        Func<BpmnSequenceElement, SequenceNextDecision>? decisionFactory = null)
    {
        var sequence = BpmnTestFactory.CreateSequence(diagramFile);
        var elementHandler = new RecordingSequenceElementHandler(callLog, decisionFactory);
        var boundaryHandler = new RecordingBoundaryEventHandler(boundaryCallLog ?? []);

        return new SequenceProcessorBuilder()
            .WithBpmnSequence(sequence)
            .WithDefaultElementHandler(elementHandler)
            .WithDefaultBoundaryElementHandler(boundaryHandler)
            .Build<SequenceProcessor>();
    }

    private static void AssertCallLog(ICollection<string> callLog, params string[] expected)
    {
        Assert.Equal(expected.Length, callLog.Count);
        Assert.Equal(expected, callLog);
    }

    private static void AssertCallLogContains(ICollection<string> callLog, params string[] expected)
    {
        foreach (var entry in expected)
        {
            Assert.Contains(entry, callLog);
        }
    }

    private sealed class StopOnFirstElementHandler : ISequenceElementHandler
    {
        private readonly ICollection<string> _callLog;

        public StopOnFirstElementHandler(ICollection<string> callLog)
        {
            _callLog = callLog;
        }

        public System.Threading.Tasks.Task<SequenceNextDecision> ProcessAsync(
            BpmnSequenceElement currentElement,
            ISequenceElementHandlerContext context,
            CancellationToken cancellationToken = default)
        {
            _callLog.Add(currentElement.Id);
            context.SequenceProcessor.Stop();
            return System.Threading.Tasks.Task.FromResult(SequenceNextDecision.UseDefault());
        }
    }

    private sealed class DelayAndObserveCancellationHandler : ISequenceElementHandler
    {
        private readonly ICollection<string> _callLog;
        private readonly System.Threading.Tasks.TaskCompletionSource<bool> _startProcessingSignal;

        public DelayAndObserveCancellationHandler(
            ICollection<string> callLog,
            System.Threading.Tasks.TaskCompletionSource<bool> startProcessingSignal)
        {
            _callLog = callLog;
            _startProcessingSignal = startProcessingSignal;
        }

        public async System.Threading.Tasks.Task<SequenceNextDecision> ProcessAsync(
            BpmnSequenceElement currentElement,
            ISequenceElementHandlerContext context,
            CancellationToken cancellationToken = default)
        {
            _callLog.Add(currentElement.Id);
            _startProcessingSignal.TrySetResult(true);

            await System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            return SequenceNextDecision.UseDefault();
        }
    }

    private sealed class CapturingContextHandler : ISequenceElementHandler
    {
        private readonly ICollection<string> _callLog;

        public CapturingContextHandler(ICollection<string> callLog)
        {
            _callLog = callLog;
        }

        public ISequenceElementHandlerContext? LastContext { get; private set; }

        public System.Threading.Tasks.Task<SequenceNextDecision> ProcessAsync(
            BpmnSequenceElement currentElement,
            ISequenceElementHandlerContext context,
            CancellationToken cancellationToken = default)
        {
            _callLog.Add(currentElement.Id);
            LastContext = context;
            context.DataMap.Set("LastHandledElementId", currentElement.Id);
            return System.Threading.Tasks.Task.FromResult(SequenceNextDecision.UseDefault());
        }
    }
}
