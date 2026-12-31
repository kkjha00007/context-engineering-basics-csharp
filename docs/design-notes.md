# Design notes

## Pipeline
1. Parse source material into heading-based sections.
2. Score sections against the task.
3. Keep high-value sections within a word budget.
4. Combine explicit instructions, selected excerpts, and a compact conversation summary.
5. Produce an answer using the prepared context.
6. Evaluate it against task-specific required phrases.

## Why deterministic logic?
The purpose is to make context engineering visible. A reviewer can inspect why a section was selected and trace the facts in the final context without relying on a hosted model.

## Trade-offs
Keyword matching is explainable but brittle. It may miss synonyms and can overvalue repeated terms. Word count does not equal model token count. The summarizer relies on explicit markers rather than interpreting arbitrary conversation language.

## Possible extensions
- Add a model-specific tokenizer abstraction.
- Add semantic retrieval and hybrid ranking.
- Preserve source IDs and line ranges for citations.
- Add prompt-injection examples and trust boundaries.
- Add multi-scenario regression benchmarks and human-reviewed expected answers.
