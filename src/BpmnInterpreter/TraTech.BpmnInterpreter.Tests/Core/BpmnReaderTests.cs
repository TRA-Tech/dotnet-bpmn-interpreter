using TraTech.BpmnInterpreter.Tests.Helpers;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class BpmnReaderTests
{
    [Fact]
    public void Read_WhenProcessElementMissing_ThrowsNullReferenceException()
    {
        var sut = BpmnTestFactory.CreateReader();
        var document = BpmnTestFactory.CreateEmptyDefinitionsDocument();

        var action = () => sut.Read(document).ToList();

        Assert.Throws<NullReferenceException>(action);
    }

    [Fact]
    public void Read_WhenValidDocument_ReturnsProcessAndElementsWithIds()
    {
        var sut = BpmnTestFactory.CreateReader();
        var document = DiagramLoader.Load("gateway-boundary.bpmn");

        var elements = sut.Read(document).ToList();

        Assert.Contains(elements, e => e.Id == "Process_1");
        Assert.Contains(elements, e => e.Id == "StartEvent_1");
        Assert.Contains(elements, e => e.Id == "SequenceFlow_7");
        Assert.Contains(elements, e => e.Id == "BoundaryEvent_2");
    }
}
