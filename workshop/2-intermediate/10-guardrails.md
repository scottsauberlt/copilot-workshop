# 10. The right guardrails

**Time:** 10 min · **Talk tips:** 6, 7, 8

## Problem

- The agent makes the same mistake twice and you fix it by hand twice.
- "Follow our conventions" in an instruction file works most of the time. Most of the time isn't a guardrail.

## Solution

Got a bad result? Make it never happen again, in this order:

1. A deterministic check: formatter, linter, test, coverage, complexity limit
2. A better model
3. An instruction, as a last resort

Guardrails worth having:

- Formatter and linter (`dotnet format`)
- Warnings as errors
- Code coverage threshold
- Cyclomatic complexity under 10
- CRAP score: `comp² × (1 − cov)³ + comp`

Review past sessions for repeat mistakes with `/chronicle`.

## Lab

1. Ask Copilot to add `dotnet format --verify-no-changes` and warnings-as-errors to `scripts/verify.sh`.
2. Add a coverage threshold to verify. TODO: tool and threshold for this repo
3. Run `/chronicle` and turn one finding into a check, not an instruction.

## Takeaway

Stop: adding a line to AGENTS.md when a check could do the job.
