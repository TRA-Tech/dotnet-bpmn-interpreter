using TraTech.BpmnInterpreter.Abstractions;
using TraTech.BpmnInterpreter.Core.SequenceElements;

namespace TraTech.BpmnInterpreter.Tests.Helpers;

internal sealed class RecordingSequenceElementHandler : ISequenceElementHandler
{
    private readonly Func<BpmnSequenceElement, SequenceNextDecision>? _decisionFactory;

    public RecordingSequenceElementHandler(ICollection<string> callLog, Func<BpmnSequenceElement, SequenceNextDecision>? decisionFactory = null)
    {
        CallLog = callLog;
        _decisionFactory = decisionFactory;
    }

    public ICollection<string> CallLog { get; }

    public System.Threading.Tasks.Task<SequenceNextDecision> ProcessAsync(
        BpmnSequenceElement currentElement,
        ISequenceElementHandlerContext context,
        CancellationToken cancellationToken = default)
    {
        CallLog.Add(currentElement.Id);
        var decision = _decisionFactory?.Invoke(currentElement) ?? SequenceNextDecision.UseDefault();
        return System.Threading.Tasks.Task.FromResult(decision);
    }
}
