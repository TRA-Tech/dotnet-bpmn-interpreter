using TraTech.BpmnInterpreter.Tests.Helpers;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class BpmnProcessReaderTests
{
    [Fact]
    public void Read_WhenNoProcessExists_ThrowsNullReferenceException()
    {
        var sut = BpmnTestFactory.CreateProcessReader();
        var document = BpmnTestFactory.CreateEmptyDefinitionsDocument();

        var action = () => sut.Read(document).ToList();

        Assert.Throws<NullReferenceException>(action);
    }

    [Fact]
    public void Read_WhenMultipleProcessesExist_UsesFirstProcessOnly()
    {
        var sut = BpmnTestFactory.CreateProcessReader();
        var document = DiagramLoader.Load("multi-process.bpmn");

        var elements = sut.Read(document).ToList();

        Assert.Contains(elements, e => e.Id == "Process_1");
        Assert.Contains(elements, e => e.Id == "StartEvent_1");
        Assert.DoesNotContain(elements, e => e.Id.EndsWith("_2", StringComparison.Ordinal));
    }
}
