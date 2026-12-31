using ContextEngineering.Demo;
using Xunit;

namespace ContextEngineering.Tests;

public class ContextEngineeringTests
{
    [Fact]
    public void ParseSections_SplitsMarkdownHeadings()
    {
        var result = ContextBuilder.ParseSections("## First\nAlpha text\n## Second\nBeta text");
        Assert.Equal(2, result.Count); Assert.Equal("First", result[0].Heading); Assert.Equal("Beta text", result[1].Content);
    }

    [Fact]
    public void SelectAndTrim_ReturnsRelevantSectionsWithinBudget()
    {
        const string source = "## Office Facilities\nMeeting rooms and cafeteria details.\n## Retry Policy\nRetry a failed message no more than 3 times after correction.\n## Rollback Procedure\nRoll back if the error rate remains above 5 percent.";
        var result = ContextBuilder.SelectAndTrim(source, "retry failed message", 20);
        Assert.NotEmpty(result); Assert.Contains(result, s => s.Heading == "Retry Policy");
        Assert.True(result.Sum(s => s.Heading.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length + s.Content.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length) <= 20);
    }

    [Fact] public void SelectAndTrim_ZeroBudgetReturnsNoSections() => Assert.Empty(ContextBuilder.SelectAndTrim("## Runbook\nCheck logs.", "runbook logs", 0));

    [Fact]
    public void SummarizeConversation_PreservesDecisionAndOpenQuestion()
    {
        var summary = ContextBuilder.SummarizeConversation("User: Decision: Retry only after the cause is fixed.\nUser: Open question: Who owns the overnight shift?");
        Assert.Contains(summary.Decisions, x => x.Contains("Retry only")); Assert.Contains(summary.OpenQuestions, x => x.Contains("overnight shift"));
    }

    [Fact]
    public void SummarizeConversation_DoesNotInventUnknownOwner()
    {
        var summary = ContextBuilder.SummarizeConversation("User: The overnight handover owner is still unknown.");
        Assert.Contains(summary.OpenQuestions, x => x.Contains("Who is covering"));
    }

    [Fact]
    public void Evaluate_CountsRequiredPhrases()
    {
        var result = ContextBuilder.Evaluate("Order Intake can be retried 3 times.", new[] { new EvaluationItem("Service", "Order Intake"), new EvaluationItem("Retry", "3 times") });
        Assert.Equal(2, result.Score); Assert.Equal(2, result.Total);
    }
}
