# 5. Right-sizing AGENTS.md

**Time:** 10 min · **Talk tip:** 4

## Problem: You have instructions

- Instructions are sent on every message, so every line costs tokens forever
- Agents are smart, ambitious juniors. They copy the patterns they see, good or bad.

## Solution: Audit your instructions

- Delete your AGENTS.md and start over. Models are much better than a year ago.
- Keep it short: mostly don’ts learned from real mistakes
- Set up good patterns in one seam, then point the agent at that seam

## Lab

1. Ask Copilot to generate an AGENTS.md. Note how long it is.
2. Delete everything Copilot could work out from the code
3. Add one line: run ./scripts/verify.sh before calling any change complete

## Takeaway

Stop: describing your codebase. Start: listing only what the agent gets wrong.
