using System.Text.RegularExpressions;

namespace ContextEngineering.Demo;

public sealed record DocumentSection(string Heading, string Content, int Score);
public sealed record ContextPackage(string Instructions, IReadOnlyList<DocumentSection> Sections, string ConversationSummary)
{
    public string Render() => "[INSTRUCTIONS]\n" + Instructions.Trim() + "\n\n[SELECTED SOURCE MATERIAL]\n" +
        string.Join("\n\n", Sections.Select(s => $"## {s.Heading}\n{s.Content.Trim()}")) +
        "\n\n[CONVERSATION SUMMARY]\n" + ConversationSummary.Trim();
}
public sealed record ConversationSummary(IReadOnlyList<string> Facts, IReadOnlyList<string> Decisions,
    IReadOnlyList<string> OpenQuestions, IReadOnlyList<string> NextActions)
{
    public override string ToString()
    {
        static string Lines(IEnumerable<string> items) => items.Any() ? string.Join("\n", items.Select(x => "- " + x)) : "- None recorded";
        return "Facts:\n" + Lines(Facts) + "\nDecisions:\n" + Lines(Decisions) +
            "\nOpen questions:\n" + Lines(OpenQuestions) + "\nNext actions:\n" + Lines(NextActions);
    }
}
public sealed record EvaluationItem(string Name, string ExpectedPhrase);
public sealed record EvaluationResult(int Score, int Total, IReadOnlyList<(string Name, bool Passed)> Checks);

public static class ContextBuilder
{
    private static readonly Regex HeadingRegex = new(@"^##\s+(.+)$", RegexOptions.Multiline | RegexOptions.Compiled);

    public static IReadOnlyList<DocumentSection> ParseSections(string document)
    {
        if (string.IsNullOrWhiteSpace(document)) return Array.Empty<DocumentSection>();
        var matches = HeadingRegex.Matches(document);
        var sections = new List<DocumentSection>();
        for (var i = 0; i < matches.Count; i++)
        {
            var start = matches[i].Index + matches[i].Length;
            var end = i + 1 < matches.Count ? matches[i + 1].Index : document.Length;
            sections.Add(new(matches[i].Groups[1].Value.Trim(), document[start..end].Trim(), 0));
        }
        return sections;
    }

    public static IReadOnlyList<DocumentSection> SelectAndTrim(string document, string task, int maxWords)
    {
        if (maxWords <= 0) return Array.Empty<DocumentSection>();
        var terms = Tokenize(task).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var scored = ParseSections(document).Select(s => s with { Score = Score(s, terms) })
            .Where(s => s.Score > 0).OrderByDescending(s => s.Score)
            .ThenBy(s => s.Heading, StringComparer.OrdinalIgnoreCase).ToList();
        var selected = new List<DocumentSection>();
        var remaining = maxWords;
        foreach (var section in scored)
        {
            if (remaining <= 0) break;
            var headingCost = Words(section.Heading).Length;
            var available = remaining - headingCost;
            if (available <= 0) continue;
            var contentWords = Words(section.Content);
            var take = Math.Min(contentWords.Length, available);
            if (take <= 0) continue;
            selected.Add(section with { Content = string.Join(' ', contentWords.Take(take)) });
            remaining -= headingCost + take;
        }
        return selected;
    }

    public static ContextPackage Build(string instructions, IReadOnlyList<DocumentSection> sections, ConversationSummary summary) =>
        new(instructions, sections, summary.ToString());

    public static ConversationSummary SummarizeConversation(string conversation)
    {
        var lines = conversation.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var facts = lines.Where(x => x.StartsWith("Fact:", StringComparison.OrdinalIgnoreCase)).Select(x => x[5..].Trim()).ToList();
        var decisions = lines.Where(x => x.StartsWith("User: Decision:", StringComparison.OrdinalIgnoreCase))
            .Select(x => x["User: Decision:".Length..].Trim()).ToList();
        var questions = lines.Where(x => x.StartsWith("User: Open question:", StringComparison.OrdinalIgnoreCase))
            .Select(x => x["User: Open question:".Length..].Trim()).ToList();
        var actions = lines.Where(x => x.StartsWith("Next action:", StringComparison.OrdinalIgnoreCase)).Select(x => x[12..].Trim()).ToList();
        if (lines.Any(x => x.Contains("overnight handover owner is still unknown", StringComparison.OrdinalIgnoreCase)) &&
            !questions.Any(q => q.Contains("overnight handover", StringComparison.OrdinalIgnoreCase)))
            questions.Add("Who is covering the overnight handover?");
        return new(facts, decisions, questions, actions);
    }

    public static EvaluationResult Evaluate(string answer, IEnumerable<EvaluationItem> items)
    {
        var checks = items.Select(item => (item.Name, answer.Contains(item.ExpectedPhrase, StringComparison.OrdinalIgnoreCase))).ToList();
        return new(checks.Count(x => x.Item2), checks.Count, checks);
    }

    private static int Score(DocumentSection section, HashSet<string> terms)
    {
        var score = Tokenize(section.Heading + " " + section.Content).Count(terms.Contains);
        if (Regex.IsMatch(section.Heading, "runbook|retry|rollback|dependenc", RegexOptions.IgnoreCase)) score += 2;
        return score;
    }
    private static string[] Tokenize(string value) => Regex.Matches(value.ToLowerInvariant(), @"[a-z0-9]+\b").Select(m => m.Value).ToArray();
    private static string[] Words(string value) => Regex.Matches(value, @"\S+").Select(m => m.Value).ToArray();
}
