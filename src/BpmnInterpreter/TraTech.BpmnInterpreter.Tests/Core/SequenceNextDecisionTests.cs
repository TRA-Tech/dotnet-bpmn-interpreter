using System.Xml.Linq;
using TraTech.BpmnInterpreter.Abstractions;
using TraTech.BpmnInterpreter.Core.SequenceElements;
using BpmnTask = TraTech.BpmnInterpreter.Core.SequenceElements.Task;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class SequenceNextDecisionTests
{
    [Fact]
    public void UseDefault_ReturnsDefaultDecision()
    {
        var decision = SequenceNextDecision.UseDefault();

        Assert.IsType<SequenceNextDecision.Default>(decision);
    }

    [Fact]
    public void None_ReturnsNoNextDecision()
    {
        var decision = SequenceNextDecision.None();

        Assert.IsType<SequenceNextDecision.NoNext>(decision);
    }

    [Fact]
    public void WithNext_WhenElementsProvided_ReturnsOverrideNextWithSameElementsInOrder()
    {
        var first = CreateTask("Task_1");
        var second = CreateTask("Task_2");

        var decision = SequenceNextDecision.WithNext(first, second);

        var overrideDecision = Assert.IsType<SequenceNextDecision.OverrideNext>(decision);
        Assert.Equal(2, overrideDecision.Next.Count);
        Assert.Same(first, overrideDecision.Next[0]);
        Assert.Same(second, overrideDecision.Next[1]);
    }

    [Fact]
    public void WithNext_WhenNoElementsProvided_ReturnsOverrideNextWithEmptyCollection()
    {
        var decision = SequenceNextDecision.WithNext();

        var overrideDecision = Assert.IsType<SequenceNextDecision.OverrideNext>(decision);
        Assert.Empty(overrideDecision.Next);
    }

    [Fact]
    public void RecordEquality_DefaultAndNoNextInstancesWithSameShape_AreEqual()
    {
        Assert.Equal(new SequenceNextDecision.Default(), new SequenceNextDecision.Default());
        Assert.Equal(new SequenceNextDecision.NoNext(), new SequenceNextDecision.NoNext());
    }

    [Fact]
    public void RecordEquality_OverrideNext_UsesUnderlyingCollectionReference()
    {
        IReadOnlyList<BpmnSequenceElement> shared = [CreateTask("Task_1")];

        var left = new SequenceNextDecision.OverrideNext(shared);
        var rightWithSameReference = new SequenceNextDecision.OverrideNext(shared);
        var rightWithDifferentReference = new SequenceNextDecision.OverrideNext([CreateTask("Task_1")]);

        Assert.Equal(left, rightWithSameReference);
        Assert.NotEqual(left, rightWithDifferentReference);
    }

    [Fact]
    public void PatternMatching_DecisionsMapToExpectedLabels()
    {
        var decisions = new SequenceNextDecision[]
        {
            SequenceNextDecision.UseDefault(),
            SequenceNextDecision.WithNext(CreateTask("Task_1")),
            SequenceNextDecision.None()
        };

        var labels = decisions
            .Select(static d => d switch
            {
                SequenceNextDecision.Default => "default",
                SequenceNextDecision.OverrideNext => "override",
                SequenceNextDecision.NoNext => "none",
                _ => throw new InvalidOperationException("Unexpected decision type")
            })
            .ToArray();

        Assert.Equal(["default", "override", "none"], labels);
    }

    private static BpmnTask CreateTask(string id)
        => new(new XElement(BpmnTask.ElementTypeName, new XAttribute("id", id)));
}
