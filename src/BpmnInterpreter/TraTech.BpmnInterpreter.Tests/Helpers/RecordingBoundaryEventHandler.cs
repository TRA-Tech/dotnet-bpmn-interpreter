using TraTech.BpmnInterpreter.Abstractions;
using TraTech.BpmnInterpreter.Core.SequenceElements;

namespace TraTech.BpmnInterpreter.Tests.Helpers;

internal sealed class RecordingBoundaryEventHandler : IBoundaryEventHandler
{
    public RecordingBoundaryEventHandler(ICollection<string> callLog)
    {
        CallLog = callLog;
    }

    public ICollection<string> CallLog { get; }

    public System.Threading.Tasks.Task ProcessAsync(
        BoundaryEvent boundaryElement,
        ISequenceElementHandlerContext context,
        CancellationToken cancellationToken = default)
    {
        CallLog.Add(boundaryElement.Id);
        return System.Threading.Tasks.Task.CompletedTask;
    }
}
