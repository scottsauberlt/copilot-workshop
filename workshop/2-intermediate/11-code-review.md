# 11. Copilot code review and PR classifiers

**Time:** 5 min, then straight into the [/ship-it workflow](workflow-ship-it.md) · **Talk tip:** 9

## Problem

- Agents write far more code than before. Review is now the bottleneck.
- Reading every line of every PR with the same care doesn't scale, and you never really did it anyway.

## Solution

- AI reviews every PR first.
- Ask: if you had to review any PR in under 5 minutes, what would you change? Most answers are "enforce quality in the pipeline".
- Classify PRs by risk, impact, error detection, and rollback cost:
  - 1: AI can approve
  - 2: one person approves
  - 3: two senior people approve
- Attach evidence to the PR: screenshots and GIFs through `gh`.

## Lab

Covered in the [/ship-it workflow](workflow-ship-it.md).

1. Turn on Copilot code review for your fork. TODO: steps
2. TODO: starter PR classifier prompt

## Takeaway

Start: matching review depth to risk.
