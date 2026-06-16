using TraTech.BpmnInterpreter.Abstractions;
using TraTech.BpmnInterpreter.Core;
using TraTech.BpmnInterpreter.Core.SequenceElements;
using TraTech.BpmnInterpreter.Tests.Helpers;
using BpmnTask = TraTech.BpmnInterpreter.Core.SequenceElements.Task;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class SequenceProcessorBuilderTests
{
    [Fact]
    public void Build_GenericBuild_CreatesRequestedProcessorType()
    {
        var sut = new SequenceProcessorBuilder()
            .WithBpmnSequence(CreateLinearSequence());

        var processor = sut.Build<InspectableSequenceProcessor>();

        Assert.NotNull(processor);
        Assert.NotNull(processor.CapturedData.DataMap);
    }

    [Fact]
    public void Build_WithTypeNotAssignableToBaseSequenceProcessor_ThrowsArgumentException()
    {
        var sut = new SequenceProcessorBuilder();

        Action action = () => sut.Build(typeof(string));

        var exception = Assert.Throws<ArgumentException>(action);
        Assert.Contains("BaseSequenceProcessor", exception.Message);
    }

    [Fact]
    public void Build_WhenConfigured_UsesProvidedHandlersAndDependencies()
    {
        var dataMap = new DataMap();
        var elementHandler = new RecordingSequenceElementHandler(new List<string>());
        var boundaryHandler = new RecordingBoundaryEventHandler(new List<string>());

        var sut = new SequenceProcessorBuilder()
            .WithBpmnSequence(CreateLinearSequence())
            .WithDataMap(dataMap)
            .WithDefaultElementHandler(elementHandler)
            .WithDefaultBoundaryElementHandler(boundaryHandler)
            .UsingElementHandler(BpmnTask.ElementTypeName, elementHandler)
            .UsingBoundaryElementHandler(BoundaryEvent.ElementTypeName, boundaryHandler);

        var processor = sut.Build<InspectableSequenceProcessor>();

        Assert.Same(dataMap, processor.CapturedData.DataMap);
        Assert.Same(elementHandler, processor.CapturedData.DefaultElementHandler);
        Assert.Same(boundaryHandler, processor.CapturedData.DefaultBoundaryElementHandler);
        Assert.True(processor.CapturedData.ElementHandlerMap.ContainsKey(BpmnTask.ElementTypeName));
        Assert.True(processor.CapturedData.BoundaryElementHandlerMap.ContainsKey(BoundaryEvent.ElementTypeName));
    }

    [Fact]
    public void Clone_WhenModified_ReflectsChangesAcrossBuilders()
    {
        var elementHandler = new RecordingSequenceElementHandler(new List<string>());

        var sut = new SequenceProcessorBuilder()
            .WithBpmnSequence(CreateLinearSequence());

        var clone = sut.Clone();
        clone.WithDefaultElementHandler(elementHandler);

        var processor = sut.Build<InspectableSequenceProcessor>();

        Assert.Same(elementHandler, processor.CapturedData.DefaultElementHandler);
    }

    private static Sequence CreateLinearSequence()
    {
        return BpmnTestFactory.CreateSequence("linear-flow.bpmn");
    }

    private sealed class InspectableSequenceProcessor : BaseSequenceProcessor
    {
        public InspectableSequenceProcessor(BpmnSequenceProcessorData data)
            : base(data)
        {
            CapturedData = data;
        }

        public BpmnSequenceProcessorData CapturedData { get; }

        public override ISequenceElementHandlerContext SequenceElementHandlerContext => null!;

        public override System.Threading.Tasks.Task StartAsync(CancellationToken cancellationToken = default)
            => System.Threading.Tasks.Task.CompletedTask;

        public override void Stop()
        {
        }

        protected override void ResetRunState()
        {
        }
    }
}
