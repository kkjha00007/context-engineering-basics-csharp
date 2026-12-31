# Context Engineering Basics (C#)

A small, vendor-neutral .NET 8 console project demonstrating how to build a useful context window from long documents and conversation history.

> **AI-assisted project disclosure:** This repository was prepared with assistance from an AI coding assistant. See [AI-ASSISTANCE.md](AI-ASSISTANCE.md). Review, run, and adapt the code before relying on it.

## What it demonstrates

1. **Select relevant sections** from a long document using task terms and section-level scoring.
2. **Trim context** to a configurable word budget.
3. **Build context** by combining selected source material, explicit instructions, and conversation history.
4. **Summarize a conversation** into facts, decisions, open questions, and next actions.
5. **Compare baseline and engineered answers** using a transparent checklist-based evaluation.

The project does not call an LLM API. Its deterministic logic makes the mechanics repeatable and inspectable without credentials or cloud services.

## Requirements

- .NET 8 SDK
- Visual Studio, Visual Studio Code, or Rider

## Run it

From the repository root:

```bash
dotnet restore
dotnet run --project src/ContextEngineering.Demo
```

Run the tests:

```bash
dotnet test
```

## Example scenario

The sample is a fictional support handover for an order-processing service. The source document contains operational details, unrelated policy material, and important constraints. A conversation adds a decision and an unresolved question.

The demo prints:
- selected document sections and their relevance scores;
- the assembled context package;
- a compact conversation summary;
- a baseline answer and a context-engineered answer;
- a checklist scorecard.

## Before/after evaluation

The engineered answer is expected to include four task-specific facts that the baseline omits:

| Required fact | Baseline | Engineered |
|---|---:|---:|
| Service name: Order Intake | No | Yes |
| Retry limit: 3 times | No | Yes |
| Rollback threshold: above 5% for 10 minutes | No | Yes |
| Unconfirmed overnight owner | No | Yes |

The score is 0–4. It is a small phrase-presence demonstration, not a general measure of truth, reasoning, or language quality. See [docs/evaluation.md](docs/evaluation.md).

## Project layout

```text
.
├── README.md
├── AI-ASSISTANCE.md
├── LICENSE
├── ContextEngineering.sln
├── docs/
│   ├── design-notes.md
│   └── evaluation.md
├── samples/
│   ├── long-document.md
│   ├── conversation.txt
│   └── task-instructions.txt
├── src/
│   └── ContextEngineering.Demo/
│       ├── ContextEngineering.Demo.csproj
│       ├── Program.cs
│       └── ContextEngineering.cs
└── tests/
    └── ContextEngineering.Tests/
        ├── ContextEngineering.Tests.csproj
        └── ContextEngineeringTests.cs
```

## Design choices

- **Section-based selection:** Markdown sections are scored against terms from the task. Operational headings such as Runbook, Retry, Rollback, and Dependencies receive a small bonus.
- **Budget-aware trimming:** relevant sections are added in score order until the word budget is used.
- **Explicit context boundaries:** instructions, selected source excerpts, and conversation summary are labelled separately.
- **No invented owner:** the sample summary preserves the unknown handover owner as an open question.
- **Inspectable evaluation:** required phrases are checked case-insensitively.

## Limitations

This is an educational implementation, not a production retrieval system. It does not use embeddings, semantic search, model-generated summaries, tokenizers, access controls, or prompt-injection classification. Word count is a readable approximation of context size; real models use tokenizers and model-specific token budgets.

Keyword scoring is explainable but brittle. It can miss synonyms and overvalue repeated words. The conversation summarizer expects explicit markers rather than interpreting arbitrary natural language.

For production, consider hybrid retrieval, source citations, document versioning, model-specific token counting, prompt-injection handling, and human review for high-impact decisions.

## Try changing it

1. Change `samples/task-instructions.txt` to describe a different task.
2. Add relevant and irrelevant sections to `samples/long-document.md`.
3. Adjust the word budget in `src/ContextEngineering.Demo/Program.cs`.
4. Run the demo and tests again.
5. Compare the selected sections and evaluation score.

## License

MIT. See [LICENSE](LICENSE).
