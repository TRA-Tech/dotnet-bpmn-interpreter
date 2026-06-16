using System.Xml.Linq;
using TraTech.BpmnInterpreter.Core.Elements;
using TraTech.BpmnInterpreter.Core.SequenceElements;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class ElementContractsTests
{
    private static readonly XNamespace BpmnNs = "http://www.omg.org/spec/BPMN/20100524/MODEL";

    [Fact]
    public void DataInputAssociation_Ctor_WhenValidSourceAndTargetChildrenExist_ParsesReferences()
    {
        var element = new XElement(BpmnNs + DataInputAssociation.ElementTypeName,
            new XAttribute("id", "DataInputAssociation_1"),
            new XElement(BpmnNs + "sourceRef", "DataObjectReference_1"),
            new XElement(BpmnNs + "targetRef", "Task_1"));

        var association = new DataInputAssociation(element);

        Assert.Equal("DataObjectReference_1", association.SourceRef);
        Assert.Equal("Task_1", association.TargetRef);
    }

    [Fact]
    public void DataInputAssociation_Ctor_WhenSourceRefChildMissing_ThrowsInvalidOperationException()
    {
        var element = new XElement(BpmnNs + DataInputAssociation.ElementTypeName,
            new XAttribute("id", "DataInputAssociation_1"),
            new XElement(BpmnNs + "targetRef", "Task_1"));

        var exception = Assert.Throws<InvalidOperationException>(() => new DataInputAssociation(element));

        Assert.Contains("sourceRef", exception.Message);
    }

    [Fact]
    public void DataInputAssociation_Ctor_WhenTargetRefChildMissing_ThrowsInvalidOperationException()
    {
        var element = new XElement(BpmnNs + DataInputAssociation.ElementTypeName,
            new XAttribute("id", "DataInputAssociation_1"),
            new XElement(BpmnNs + "sourceRef", "DataObjectReference_1"));

        var exception = Assert.Throws<InvalidOperationException>(() => new DataInputAssociation(element));

        Assert.Contains("targetRef", exception.Message);
    }

    [Fact]
    public void DataObjectReference_Ctor_WhenDataObjectRefAttributeExists_ParsesReference()
    {
        var element = new XElement(BpmnNs + DataObjectReference.ElementTypeName,
            new XAttribute("id", "DataObjectReference_1"),
            new XAttribute("dataObjectRef", "DataObject_1"));

        var reference = new DataObjectReference(element);

        Assert.Equal("DataObject_1", reference.DataObjectRef);
    }

    [Fact]
    public void DataObjectReference_Ctor_WhenDataObjectRefAttributeMissing_ThrowsInvalidOperationException()
    {
        var element = new XElement(BpmnNs + DataObjectReference.ElementTypeName,
            new XAttribute("id", "DataObjectReference_1"));

        var exception = Assert.Throws<InvalidOperationException>(() => new DataObjectReference(element));

        Assert.Contains("dataObjectRef", exception.Message);
    }

    [Fact]
    public void SequenceFlow_Ctor_WhenSourceAndTargetAttributesExist_ParsesReferences()
    {
        var element = new XElement(BpmnNs + SequenceFlow.ElementTypeName,
            new XAttribute("id", "Flow_1"),
            new XAttribute("sourceRef", "StartEvent_1"),
            new XAttribute("targetRef", "Task_1"));

        var flow = new SequenceFlow(element);

        Assert.Equal("StartEvent_1", flow.SourceRef);
        Assert.Equal("Task_1", flow.TargetRef);
    }

    [Fact]
    public void SequenceFlow_Ctor_WhenSourceRefAttributeMissing_ThrowsInvalidOperationException()
    {
        var element = new XElement(BpmnNs + SequenceFlow.ElementTypeName,
            new XAttribute("id", "Flow_1"),
            new XAttribute("targetRef", "Task_1"));

        var exception = Assert.Throws<InvalidOperationException>(() => new SequenceFlow(element));

        Assert.Contains("sourceRef", exception.Message);
    }

    [Fact]
    public void SequenceFlow_Ctor_WhenTargetRefAttributeMissing_ThrowsInvalidOperationException()
    {
        var element = new XElement(BpmnNs + SequenceFlow.ElementTypeName,
            new XAttribute("id", "Flow_1"),
            new XAttribute("sourceRef", "StartEvent_1"));

        var exception = Assert.Throws<InvalidOperationException>(() => new SequenceFlow(element));

        Assert.Contains("targetRef", exception.Message);
    }

    [Fact]
    public void BoundaryEvent_Ctor_WhenAttachedToRefAttributeExists_ParsesReference()
    {
        var element = new XElement(BpmnNs + BoundaryEvent.ElementTypeName,
            new XAttribute("id", "BoundaryEvent_1"),
            new XAttribute("attachedToRef", "Task_1"));

        var boundary = new BoundaryEvent(element);

        Assert.Equal("Task_1", boundary.AttachedToRef);
    }

    [Fact]
    public void BoundaryEvent_Ctor_WhenAttachedToRefAttributeMissing_ThrowsInvalidOperationException()
    {
        var element = new XElement(BpmnNs + BoundaryEvent.ElementTypeName,
            new XAttribute("id", "BoundaryEvent_1"));

        var exception = Assert.Throws<InvalidOperationException>(() => new BoundaryEvent(element));

        Assert.Contains("attachedToRef", exception.Message);
    }

    [Theory]
    [InlineData("process", "Process_1")]
    [InlineData("dataObject", "DataObject_1")]
    [InlineData("dataStoreReference", "DataStoreReference_1")]
    public void SimpleElementConstructors_WhenIdProvided_ExposeExpectedTypeAndId(string elementType, string id)
    {
        var element = new XElement(BpmnNs + elementType, new XAttribute("id", id));

        BpmnElement parsed;
        if (elementType == Process.ElementTypeName)
        {
            parsed = new Process(element);
        }
        else if (elementType == DataObject.ElementTypeName)
        {
            parsed = new DataObject(element);
        }
        else if (elementType == DataStoreReference.ElementTypeName)
        {
            parsed = new DataStoreReference(element);
        }
        else
        {
            throw new NotSupportedException($"Unsupported type '{elementType}'.");
        }

        Assert.Equal(elementType, parsed.Type);
        Assert.Equal(id, parsed.Id);
    }
}