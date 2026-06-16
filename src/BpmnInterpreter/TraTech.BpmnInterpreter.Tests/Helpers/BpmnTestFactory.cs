using System.Xml.Linq;
using TraTech.BpmnInterpreter.Core;
using TraTech.BpmnInterpreter.Core.Elements;

namespace TraTech.BpmnInterpreter.Tests.Helpers;

internal static class BpmnTestFactory
{
    public static readonly XNamespace BpmnNs = "http://www.omg.org/spec/BPMN/20100524/MODEL";

    public static BpmnReader CreateReader()
    {
        return new BpmnReader(BpmnNs);
    }

    public static BpmnProcessReader CreateProcessReader()
    {
        return new BpmnProcessReader(BpmnNs);
    }

    public static XDocument CreateEmptyDefinitionsDocument()
    {
        return XDocument.Parse($"<definitions xmlns=\"{BpmnNs}\"></definitions>");
    }

    public static IEnumerable<BpmnElement> ReadElements(XDocument document)
    {
        return CreateReader().Read(document);
    }

    public static IEnumerable<BpmnElement> ReadElements(string diagramFile)
    {
        return ReadElements(DiagramLoader.Load(diagramFile));
    }

    public static Sequence CreateSequence(XDocument document)
    {
        return new Sequence(ReadElements(document));
    }

    public static Sequence CreateSequence(string diagramFile)
    {
        return new Sequence(ReadElements(diagramFile));
    }
}
