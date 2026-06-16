using System.Xml.Linq;
using TraTech.BpmnInterpreter.Extensions;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class XElementExtensionsTests
{
    private static readonly XNamespace BpmnNs = "http://www.omg.org/spec/BPMN/20100524/MODEL";
    private static readonly XNamespace AlternateNs = "urn:test:alternate";

    [Fact]
    public void GetOutgoings_WhenElementsExistInElementNamespace_ReturnsOutgoingValuesInOrder()
    {
        var element = new XElement(BpmnNs + "task",
            new XAttribute("id", "Task_1"),
            new XElement(BpmnNs + "outgoing", "Flow_1"),
            new XElement(BpmnNs + "outgoing", "Flow_2"));

        var outgoings = element.GetOutgoings().ToList();

        Assert.Equal(["Flow_1", "Flow_2"], outgoings);
    }

    [Fact]
    public void GetIncomings_WhenElementsExistInElementNamespace_ReturnsIncomingValuesInOrder()
    {
        var element = new XElement(BpmnNs + "task",
            new XAttribute("id", "Task_1"),
            new XElement(BpmnNs + "incoming", "Flow_1"),
            new XElement(BpmnNs + "incoming", "Flow_2"));

        var incomings = element.GetIncomings().ToList();

        Assert.Equal(["Flow_1", "Flow_2"], incomings);
    }

    [Fact]
    public void GetOutgoings_WhenExplicitNamespaceProvided_UsesProvidedNamespace()
    {
        var element = new XElement(BpmnNs + "task",
            new XAttribute("id", "Task_1"),
            new XElement(AlternateNs + "outgoing", "Flow_Alternate"),
            new XElement(BpmnNs + "outgoing", "Flow_Bpmn"));

        var outgoings = element.GetOutgoings(AlternateNs).ToList();

        Assert.Equal(["Flow_Alternate"], outgoings);
    }

    [Fact]
    public void GetIncomings_WhenExplicitNamespaceProvided_UsesProvidedNamespace()
    {
        var element = new XElement(BpmnNs + "task",
            new XAttribute("id", "Task_1"),
            new XElement(AlternateNs + "incoming", "Flow_Alternate"),
            new XElement(BpmnNs + "incoming", "Flow_Bpmn"));

        var incomings = element.GetIncomings(AlternateNs).ToList();

        Assert.Equal(["Flow_Alternate"], incomings);
    }
}