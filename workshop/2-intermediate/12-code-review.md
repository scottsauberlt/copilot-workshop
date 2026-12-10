# 12. Copilot code review and PR classifiers

**Time:** 5 min · **Talk tip:** 9

## Problem: Writing faster, more to review

- Agents write far more code than before. The bottleneck is now code review.
- Reading every line of every PR with the same care doesn’t scale

## Solution: Stop reading every line

- Copilot reviews every PR first: /review and /security-review
- Classify by risk: 1 means AI can approve, 2 means one person, 3 means two senior people
- It doesn’t replace human review. It aims it.

## Lab

1. Turn on Copilot code review for your fork
2. Ask: if you had to review any PR in under 5 minutes, what would you change?
3. Write down what would make a PR a 1, a 2, or a 3 on your team

Then run the [/ship-it workflow](workflow-ship-it.md).

## Takeaway

Start: matching review depth to risk.
