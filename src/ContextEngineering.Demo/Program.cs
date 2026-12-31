using ContextEngineering.Demo;

var root = FindRoot();
var samples = Path.Combine(root, "samples");
var document = File.ReadAllText(Path.Combine(samples, "long-document.md"));
var conversation = File.ReadAllText(Path.Combine(samples, "conversation.txt"));
var instructions = File.ReadAllText(Path.Combine(samples, "task-instructions.txt"));
const string task = "on-call failed order Order Intake runbook retry limit rollback error rate dead-letter queue correlation ID overnight handover";
var selected = ContextBuilder.SelectAndTrim(document, task, 150);
var summary = ContextBuilder.SummarizeConversation(conversation);
var context = ContextBuilder.Build(instructions, selected, summary);
var baseline = "Check the service logs, retry the failed job, and contact the support team if the issue continues.";
var engineered = "For Order Intake, capture the order ID and correlation ID, then inspect the application logs and dead-letter queue. Do not replay a message until the original failure reason is understood. After the issue is corrected, retry no more than 3 times. If the error rate remains above 5% for 10 minutes after deployment, roll back to the previous release. The overnight handover owner is still unconfirmed; confirm who is covering it before the handover.";
var checks = new[] { new EvaluationItem("Service identification", "Order Intake"), new EvaluationItem("Retry limit", "3 times"), new EvaluationItem("Rollback threshold", "above 5% for 10 minutes"), new EvaluationItem("Unresolved owner", "overnight handover owner is still unconfirmed") };
Console.WriteLine("=== SELECTED SECTIONS ===");
foreach (var section in selected) Console.WriteLine($"- {section.Heading} (relevance score: {section.Score})");
Console.WriteLine("\n=== BUILT CONTEXT ===\n" + context.Render());
Console.WriteLine("\n=== CONVERSATION SUMMARY ===\n" + summary);
Console.WriteLine("\n=== BASELINE ANSWER ===\n" + baseline); PrintScore(ContextBuilder.Evaluate(baseline, checks));
Console.WriteLine("\n=== ENGINEERED ANSWER ===\n" + engineered); PrintScore(ContextBuilder.Evaluate(engineered, checks));
static void PrintScore(EvaluationResult result) { Console.WriteLine($"Checklist score: {result.Score}/{result.Total}"); foreach (var c in result.Checks) Console.WriteLine($"  {(c.Passed ? "[PASS]" : "[MISS]")} {c.Name}"); }
static string FindRoot() { var d = new DirectoryInfo(AppContext.BaseDirectory); while (d is not null) { if (Directory.Exists(Path.Combine(d.FullName, "samples"))) return d.FullName; d = d.Parent; } var current = Directory.GetCurrentDirectory(); if (Directory.Exists(Path.Combine(current, "samples"))) return current; throw new DirectoryNotFoundException("Run from the repository root so the samples folder can be found."); }
