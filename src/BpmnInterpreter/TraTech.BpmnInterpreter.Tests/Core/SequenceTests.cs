using TraTech.BpmnInterpreter.Core;
using TraTech.BpmnInterpreter.Core.SequenceElements;
using TraTech.BpmnInterpreter.Tests.Helpers;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class SequenceTests
{
    [Fact]
    public void LoadSequence_WhenLinearFlow_CreatesPreviousAndNextConnections()
    {
        var sequence = BpmnTestFactory.CreateSequence("linear-flow.bpmn");

        var start = GetElement(sequence, "StartEvent_1");
        var task = GetElement(sequence, "Task_1");
        var end = GetElement(sequence, "EndEvent_1");

        Assert.Contains(task, start.NextElements);
        Assert.Contains(start, task.PreviousElements);
        Assert.Contains(end, task.NextElements);
        Assert.Contains(task, end.PreviousElements);
    }

    [Fact]
    public void LoadSequence_WhenBoundaryEventsExist_AttachesBoundariesToOwningElement()
    {
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");

        var joinTask = GetElement(sequence, "Task_4");

        Assert.Equal(2, joinTask.Boundaries.Count);
        Assert.Contains(joinTask.Boundaries, b => b.Id == "BoundaryEvent_1");
        Assert.Contains(joinTask.Boundaries, b => b.Id == "BoundaryEvent_2");
    }

    [Fact]
    public void LoadSequence_WhenElementNotInAnyFlow_ExcludesElementFromSequenceElements()
    {
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");

        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "Task_5");
    }

    [Fact]
    public void LoadSequence_WhenKnownElementTypesPresent_UsesConcreteElementTypes()
    {
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");

        var gateway = GetElement(sequence, "Gateway_1");
        var start = GetElement(sequence, "StartEvent_1");

        Assert.IsType<ExclusiveGateway>(gateway);
        Assert.IsType<StartEvent>(start);
    }

    [Fact]
    public void LoadSequence_WhenGatewayHasMultipleBranches_CreatesAllBranchConnections()
    {
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");

        var gateway = GetElement(sequence, "Gateway_1");
        var task2 = GetElement(sequence, "Task_2");
        var task3 = GetElement(sequence, "Task_3");
        var task4 = GetElement(sequence, "Task_4");

        Assert.Contains(task2, gateway.NextElements);
        Assert.Contains(task3, gateway.NextElements);
        Assert.Contains(task2, task4.PreviousElements);
        Assert.Contains(task3, task4.PreviousElements);
    }

    [Fact]
    public void LoadSequence_WhenBoundaryEventsExist_DoesNotIncludeBoundaryEventsInSequenceElements()
    {
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");

        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "BoundaryEvent_1");
        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "BoundaryEvent_2");
    }

    [Fact]
    public void LoadSequence_WhenSequenceFlowReferencesMissingElements_IgnoresBrokenLinksWithoutCrashing()
    {
        var sequence = BpmnTestFactory.CreateSequence("broken-sequence-flow-refs.bpmn");

        var start = GetElement(sequence, "StartEvent_1");
        var task = GetElement(sequence, "Task_1");
        var end = GetElement(sequence, "EndEvent_1");

        Assert.Single(start.NextElements);
        Assert.Contains(task, start.NextElements);

        Assert.Single(task.PreviousElements);
        Assert.Contains(start, task.PreviousElements);

        Assert.Single(task.NextElements);
        Assert.Contains(end, task.NextElements);
    }

    [Fact]
    public void LoadSequence_WhenBoundaryAttachedToMissingActivity_IgnoresBoundaryWithoutCrashing()
    {
        var sequence = BpmnTestFactory.CreateSequence("missing-boundary-attachment.bpmn");

        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "BoundaryEvent_MissingAttachment");
        Assert.All(sequence.BpmnSequenceElements, e => Assert.Empty(e.Boundaries));
    }

    [Fact]
    public void LoadSequence_WhenDuplicateFlowIdsExist_KeepsAllLinksForRepeatedFlows()
    {
        var sequence = BpmnTestFactory.CreateSequence("duplicate-parallel-flows.bpmn");

        var start = GetElement(sequence, "StartEvent_1");
        var task = GetElement(sequence, "Task_1");
        var end = GetElement(sequence, "EndEvent_1");

        Assert.Equal(3, sequence.SequenceFlowElements.Count());
        Assert.Equal(1, start.NextElements.Count(e => e.Id == "Task_1"));
        Assert.Equal(1, task.PreviousElements.Count(e => e.Id == "StartEvent_1"));

        Assert.Equal(2, task.NextElements.Count(e => e.Id == "EndEvent_1"));
        Assert.Equal(2, end.PreviousElements.Count(e => e.Id == "Task_1"));
    }

    [Fact]
    public void LoadSequence_WhenParallelFlowsHaveDistinctIds_KeepsParallelLinks()
    {
        var sequence = BpmnTestFactory.CreateSequence("parallel-distinct-flows.bpmn");

        var start = GetElement(sequence, "StartEvent_1");
        var task = GetElement(sequence, "Task_1");

        Assert.Equal(3, sequence.SequenceFlowElements.Count());
        Assert.Equal(2, start.NextElements.Count(e => e.Id == "Task_1"));
        Assert.Equal(2, task.PreviousElements.Count(e => e.Id == "StartEvent_1"));
    }

    [Fact]
    public void LoadSequence_WhenProcessHasNoStartEvent_HasAStartIsFalse()
    {
        var sequence = BpmnTestFactory.CreateSequence("no-start-event.bpmn");

        Assert.False(sequence.HasAStart);
        Assert.True(sequence.HasAnEnd);
    }

    [Fact]
    public void LoadSequence_WhenProcessHasNoEndEvent_HasAnEndIsFalse()
    {
        var sequence = BpmnTestFactory.CreateSequence("no-end-event.bpmn");

        Assert.True(sequence.HasAStart);
        Assert.False(sequence.HasAnEnd);
    }

    [Fact]
    public void LoadSequence_WhenUnknownElementTypeIsInFlow_FallsBackToBaseBpmnSequenceElement()
    {
        var sequence = BpmnTestFactory.CreateSequence("unknown-element-in-flow.bpmn");

        var unknown = GetElement(sequence, "Custom_1");

        Assert.IsType<BpmnSequenceElement>(unknown);
    }

    [Fact]
    public void ElementsOfType_WhenGatewayBoundaryDiagramLoaded_ReturnsExactTypeCounts()
    {
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");

        Assert.Equal(4, sequence.ElementsOfType<TraTech.BpmnInterpreter.Core.SequenceElements.Task>().Count());
        Assert.Single(sequence.ElementsOfType<ExclusiveGateway>());
        Assert.Single(sequence.ElementsOfType<StartEvent>());
        Assert.Single(sequence.ElementsOfType<EndEvent>());
    }

    [Fact]
    public void LoadSequence_WhenCalledTwice_ReplacesElementsAndLinksWithoutLeakingPreviousState()
    {
        var sequence = BpmnTestFactory.CreateSequence("gateway-boundary.bpmn");

        var secondDocument = DiagramLoader.Load("linear-flow.bpmn");
        sequence.LoadSequence(BpmnTestFactory.ReadElements(secondDocument));

        Assert.Equal(3, sequence.BpmnSequenceElements.Count());
        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "Task_4");

        var start = GetElement(sequence, "StartEvent_1");
        var task = GetElement(sequence, "Task_1");
        var end = GetElement(sequence, "EndEvent_1");

        Assert.Single(start.NextElements);
        Assert.Contains(task, start.NextElements);
        Assert.Empty(task.Boundaries);
        Assert.Single(task.NextElements);
        Assert.Contains(end, task.NextElements);
    }

    [Fact]
    public void LoadSequence_WhenSelfLoopExists_CreatesStableSelfReferenceLinks()
    {
        var sequence = BpmnTestFactory.CreateSequence("self-loop.bpmn");

        var task = GetElement(sequence, "Task_1");

        Assert.Contains(task, task.NextElements);
        Assert.Contains(task, task.PreviousElements);
        Assert.Equal(2, task.NextElements.Count);
        Assert.Equal(2, task.PreviousElements.Count);
    }

    [Fact]
    public void LoadSequence_WhenTwoNodeCycleExists_CreatesDeterministicCycleLinks()
    {
        var sequence = BpmnTestFactory.CreateSequence("two-node-cycle.bpmn");

        var start = GetElement(sequence, "StartEvent_1");
        var task1 = GetElement(sequence, "Task_1");
        var task2 = GetElement(sequence, "Task_2");
        var end = GetElement(sequence, "EndEvent_1");

        Assert.Contains(task1, start.NextElements);
        Assert.Contains(task2, task1.NextElements);
        Assert.Contains(task1, task2.NextElements);
        Assert.Contains(end, task2.NextElements);

        Assert.Equal(2, task1.PreviousElements.Count);
        Assert.Single(task1.NextElements);
        Assert.Single(task2.PreviousElements);
        Assert.Equal(2, task2.NextElements.Count);
    }

    [Fact]
    public void LoadSequence_WhenNoSequenceFlowsExist_ProducesEmptySequenceElementsAndNoStartOrEnd()
    {
        var sequence = BpmnTestFactory.CreateSequence("no-sequence-flows.bpmn");

        Assert.Empty(sequence.SequenceFlowElements);
        Assert.Empty(sequence.BpmnSequenceElements);
        Assert.False(sequence.HasAStart);
        Assert.False(sequence.HasAnEnd);
    }

    [Fact]
    public void LoadSequence_WhenBoundaryAttachedToElementExcludedFromFlow_DoesNotAttachBoundary()
    {
        var sequence = BpmnTestFactory.CreateSequence("boundary-attached-to-excluded-element.bpmn");

        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "Task_Excluded");
        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "BoundaryEvent_ExcludedOwner");

        var task = GetElement(sequence, "Task_1");
        Assert.Empty(task.Boundaries);
    }

    [Fact]
    public void LoadSequence_WhenFlowReferencesDifferOnlyByCase_TreatsIdsCaseSensitively()
    {
        var sequence = BpmnTestFactory.CreateSequence("case-sensitive-ids.bpmn");

        var start = GetElement(sequence, "StartEvent_1");
        var end = GetElement(sequence, "EndEvent_1");

        Assert.DoesNotContain(sequence.BpmnSequenceElements, e => e.Id == "Task_1");
        Assert.Empty(start.NextElements);
        Assert.Empty(end.PreviousElements);
    }

    private static BpmnSequenceElement GetElement(Sequence sequence, string id)
    {
        return sequence.BpmnSequenceElements.Single(e => e.Id == id);
    }
}
