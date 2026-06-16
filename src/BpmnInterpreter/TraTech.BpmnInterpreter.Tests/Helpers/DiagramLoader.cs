using System.Xml.Linq;

namespace TraTech.BpmnInterpreter.Tests.Helpers;

internal static class DiagramLoader
{
    public static XDocument Load(string diagramFileName)
    {
        if (string.IsNullOrWhiteSpace(diagramFileName))
        {
            throw new ArgumentException("Diagram file name cannot be null or empty.", nameof(diagramFileName));
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Diagrams", diagramFileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Diagram fixture '{diagramFileName}' was not found at '{path}'.", path);
        }

        return XDocument.Load(path);
    }
}
