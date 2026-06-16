using System.Xml.Linq;
using TraTech.BpmnInterpreter.Core.Elements;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class BpmnElementTests
{
    private static readonly XNamespace Ns = "http://www.omg.org/spec/BPMN/20100524/MODEL";
    private static readonly XNamespace ExtNs = "urn:test:ext";

    [Fact]
    public void Ctor_WhenSelfIsNull_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new BpmnElement(null!));

        Assert.Equal("self", exception.ParamName);
    }

    [Fact]
    public void Ctor_WhenIdMissing_ThrowsInvalidOperationException()
    {
        var element = new XElement(Ns + "task");

        var exception = Assert.Throws<InvalidOperationException>(() => new BpmnElement(element));

        Assert.Contains("id", exception.Message);
    }

    [Fact]
    public void ExtensionElements_WhenPresent_AreDetectedAndQueryable()
    {
        var element = new BpmnElement(
            new XElement(Ns + "task",
                new XAttribute("id", "Task_1"),
                new XElement(Ns + "extensionElements",
                    new XElement(ExtNs + "customExtension"))));

        Assert.True(element.HasExtensionElements);
        Assert.Single(element.ExtensionElements);
        Assert.True(element.HasExtensionElementOf("customExtension", ExtNs));
    }

    [Fact]
    public void EventDefinitions_WhenPresent_AreDetectedAndQueryable()
    {
        var element = new BpmnElement(
            new XElement(Ns + "startEvent",
                new XAttribute("id", "StartEvent_1"),
                new XElement(Ns + "timerEventDefinition")));

        Assert.True(element.HasEventDefinitions);
        Assert.Single(element.EventDefinitions);
        Assert.True(element.HasEventDefinitionOf("timerEventDefinition", Ns));
    }

    [Fact]
    public void ParseExtensionElement_WhenTypeMetadataIsValid_ReturnsParsedValue()
    {
        var element = new BpmnElement(
            new XElement(Ns + "task",
                new XAttribute("id", "Task_1"),
                new XElement(Ns + "extensionElements",
                    new XElement(ExtNs + "customExtension",
                        new XAttribute("value", "ok")))));

        var parsed = element.ParseExtensionElement<TestExtension>();

        Assert.Equal("ok", parsed.Value);
    }

    [Fact]
    public void ParseExtensionElement_WhenRequestedExtensionElementDoesNotExist_ThrowsInvalidOperationException()
    {
        var element = new BpmnElement(
            new XElement(Ns + "task",
                new XAttribute("id", "Task_1"),
                new XElement(Ns + "extensionElements",
                    new XElement(ExtNs + "anotherExtension"))));

        Assert.Throws<InvalidOperationException>(() => element.ParseExtensionElement<TestExtension>());
    }

    [Fact]
    public void ParseExtensionElement_WhenElementTypeNameFieldMissing_ThrowsException()
    {
        var element = new BpmnElement(
            new XElement(Ns + "task",
                new XAttribute("id", "Task_1"),
                new XElement(Ns + "extensionElements",
                    new XElement(ExtNs + "customExtension"))));

        var exception = Assert.Throws<Exception>(() => element.ParseExtensionElement<TestExtensionWithoutElementTypeName>());

        Assert.Contains("ElementTypeName", exception.Message);
    }

    [Fact]
    public void ParseExtensionElement_WhenParseMethodMissing_ThrowsException()
    {
        var element = new BpmnElement(
            new XElement(Ns + "task",
                new XAttribute("id", "Task_1"),
                new XElement(Ns + "extensionElements",
                    new XElement(ExtNs + "customExtension"))));

        var exception = Assert.Throws<Exception>(() => element.ParseExtensionElement<TestExtensionWithoutParseMethod>());

        Assert.Contains("Parse", exception.Message);
    }

    [Fact]
    public void ParseEventDefinition_WhenTypeMetadataIsValid_ReturnsParsedValue()
    {
        var element = new BpmnElement(
            new XElement(Ns + "startEvent",
                new XAttribute("id", "StartEvent_1"),
                new XElement(Ns + "timerEventDefinition",
                    new XAttribute("kind", "timer"))));

        var parsed = element.ParseEventDefinition<TestEventDefinition>();

        Assert.Equal("timer", parsed.Kind);
    }

    [Fact]
    public void ParseEventDefinition_WhenRequestedEventDefinitionDoesNotExist_ThrowsInvalidOperationException()
    {
        var element = new BpmnElement(
            new XElement(Ns + "startEvent",
                new XAttribute("id", "StartEvent_1"),
                new XElement(Ns + "messageEventDefinition")));

        Assert.Throws<InvalidOperationException>(() => element.ParseEventDefinition<TestEventDefinition>());
    }

    [Fact]
    public void ParseEventDefinition_WhenEventDefinitionTypeNameFieldMissing_ThrowsException()
    {
        var element = new BpmnElement(
            new XElement(Ns + "startEvent",
                new XAttribute("id", "StartEvent_1"),
                new XElement(Ns + "timerEventDefinition")));

        var exception = Assert.Throws<Exception>(() => element.ParseEventDefinition<TestEventDefinitionWithoutTypeName>());

        Assert.Contains("EventDefinitionTypeName", exception.Message);
    }

    [Fact]
    public void ParseEventDefinition_WhenParseMethodMissing_ThrowsException()
    {
        var element = new BpmnElement(
            new XElement(Ns + "startEvent",
                new XAttribute("id", "StartEvent_1"),
                new XElement(Ns + "timerEventDefinition")));

        var exception = Assert.Throws<Exception>(() => element.ParseEventDefinition<TestEventDefinitionWithoutParseMethod>());

        Assert.Contains("Parse", exception.Message);
    }

    [Fact]
    public void HasChildOf_WhenChildExists_ReturnsTrue()
    {
        var element = new BpmnElement(
            new XElement(Ns + "task",
                new XAttribute("id", "Task_1"),
                new XElement(Ns + "incoming", "Flow_1")));

        Assert.True(element.HasChildOf("incoming", Ns));
        Assert.False(element.HasChildOf("outgoing", Ns));
    }

    [Fact]
    public void Equals_WhenSameTypeAndId_ReturnsTrue()
    {
        var left = new BpmnElement(new XElement(Ns + "task", new XAttribute("id", "Task_1")));
        var right = new BpmnElement(new XElement(Ns + "task", new XAttribute("id", "Task_1")));

        Assert.Equal(left, right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    private sealed class TestExtension
    {
        public static readonly string ElementTypeName = "customExtension";

        public required string Value { get; init; }

        public static TestExtension Parse(XElement element)
            => new() { Value = element.Attribute("value")?.Value ?? string.Empty };
    }

    private sealed class TestEventDefinition
    {
        public static readonly string EventDefinitionTypeName = "timerEventDefinition";

        public required string Kind { get; init; }

        public static TestEventDefinition Parse(XElement element)
            => new() { Kind = element.Attribute("kind")?.Value ?? string.Empty };
    }

    private sealed class TestExtensionWithoutElementTypeName
    {
        public static TestExtensionWithoutElementTypeName Parse(XElement _)
            => new();
    }

    private sealed class TestExtensionWithoutParseMethod
    {
        public static readonly string ElementTypeName = "customExtension";
    }

    private sealed class TestEventDefinitionWithoutTypeName
    {
        public static TestEventDefinitionWithoutTypeName Parse(XElement _)
            => new();
    }

    private sealed class TestEventDefinitionWithoutParseMethod
    {
        public static readonly string EventDefinitionTypeName = "timerEventDefinition";
    }
}
