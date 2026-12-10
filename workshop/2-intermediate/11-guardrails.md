# 11. The right guardrails

**Time:** 10 min · **Talk tip:** 6, 7, 8

## Problem: The same mistake twice

- The agent makes the same mistake twice and you fix it by hand twice
- “Follow our conventions” works most of the time. Most of the time isn’t a guardrail.

## Solution: Prefer deterministic checks

- First a deterministic check, then a better model, then an instruction
- Move rules out of AGENTS.md and into checks
- Have Copilot review your last 100 PRs for comments a check could catch

### Guardrails worth having

- Formatter and linter: dotnet format
- Treat warnings as errors
- 100% code coverage. Explicitly ignore what you won’t test.
- Cyclomatic complexity under 10
- CRAP score: complexity² × (1 − coverage)³ + complexity

Enforce the same check script in CI. Deterministic checks give the same answer every time.

## Lab

1. Add dotnet format --verify-no-changes and warnings-as-errors to verify
2. Add a code coverage threshold to verify
3. Run /chronicle and turn one finding into a check, not an instruction

## Takeaway

Stop: adding a line to AGENTS.md when a check could do the job.
