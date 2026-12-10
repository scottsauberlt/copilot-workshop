# 13. GitHub Agentic Workflows

**Time:** 10 min

## “We’re out of stories”

- Do this well and you will run out of ready work, fast
- Pay down the technical debt you never had time for
- Get the docs up to date and the error logs to zero
- Turn old PR comments into automated checks

While product catches up, agents can do the work you always skipped.

## Problem: Everything needs you to start it

- Everything so far needs you at a keyboard to start it
- Triage, stale docs, and CI failures pile up while you’re busy

## Solution: Agents on events and schedules

- Run agents on GitHub events and schedules, not just from the App
- Example: on every PR, compare the change to the docs and flag the gaps
- Start read-only: triage and reports before anything that writes code

## Lab

1. Add an agentic workflow that labels and triages new issues
2. Open an issue in your fork
3. Watch the workflow run and check the labels it chose

## Takeaway

Start: with one read-only workflow and earn trust from there.
