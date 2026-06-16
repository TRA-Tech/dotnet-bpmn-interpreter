using System.Xml.Linq;
using TraTech.BpmnInterpreter.Core;
using TraTech.BpmnInterpreter.Core.SequenceElements;
using BpmnTask = TraTech.BpmnInterpreter.Core.SequenceElements.Task;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class SequenceElementFactoryTests
{
    public static IEnumerable<object[]> KnownTypeMappings()
    {
        yield return [StartEvent.ElementTypeName, typeof(StartEvent)];
        yield return [EndEvent.ElementTypeName, typeof(EndEvent)];
        yield return [BpmnTask.ElementTypeName, typeof(BpmnTask)];
        yield return [ScriptTask.ElementTypeName, typeof(ScriptTask)];
        yield return [SubProcess.ElementTypeName, typeof(SubProcess)];
        yield return [ExclusiveGateway.ElementTypeName, typeof(ExclusiveGateway)];
        yield return [ParallelGateway.ElementTypeName, typeof(ParallelGateway)];
        yield return [IntermediateCatchEvent.ElementTypeName, typeof(IntermediateCatchEvent)];
    }

    [Fact]
    public void Create_WhenKnownTaskType_ReturnsTaskWithDefaultCollections()
    {
        var element = new XElement(BpmnTask.ElementTypeName, new XAttribute("id", "Task_1"));

        var result = SequenceElementFactory.Create(element);

        var task = Assert.IsType<BpmnTask>(result);
        Assert.Empty(task.PreviousElements);
        Assert.Empty(task.NextElements);
    }

    [Fact]
    public void Create_WhenKnownStartEventType_ReturnsStartEvent()
    {
        var element = new XElement(StartEvent.ElementTypeName, new XAttribute("id", "StartEvent_1"));

        var result = SequenceElementFactory.Create(element);

        Assert.IsType<StartEvent>(result);
    }

    [Fact]
    public void Create_WhenUnknownType_ReturnsBaseBpmnSequenceElement()
    {
        var element = new XElement("customNode", new XAttribute("id", "Custom_1"));

        var result = SequenceElementFactory.Create(element);

        Assert.IsType<BpmnSequenceElement>(result);
    }

    [Fact]
    public void Create_WhenTypeNameDiffersOnlyByCase_FallsBackToBaseType()
    {
        var element = new XElement("Task", new XAttribute("id", "Task_1"));

        var result = SequenceElementFactory.Create(element);

        Assert.IsNotType<BpmnTask>(result);
        Assert.IsType<BpmnSequenceElement>(result);
    }

    [Theory]
    [MemberData(nameof(KnownTypeMappings))]
    public void Create_WhenKnownElementType_IsMappedToExpectedConcreteType(string typeName, Type expectedType)
    {
        var element = new XElement(typeName, new XAttribute("id", "Element_1"));

        var result = SequenceElementFactory.Create(element);

        Assert.IsType(expectedType, result);
    }
}
