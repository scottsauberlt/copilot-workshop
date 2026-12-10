# 4. Right-sizing AGENTS.md

**Time:** 10 min · **Talk tip:** 4

## Problem

- Instructions are sent on every message, so every line costs tokens forever.
- Most instruction files were written for older, weaker models and are out of date.

## Solution

- Use `AGENTS.md`. It works across tools.
- Keep it short. Mostly "don'ts" learned from real mistakes.
- Instructions are a last resort. If a linter or test can enforce it, use that.

## Lab

1. Ask Copilot to generate an `AGENTS.md` for this repo. Note how long it is.
2. Delete everything Copilot could work out from the code.
3. Add one line: run `./scripts/verify.sh` before calling any change complete.
4. TODO: example of a good "don't" for this codebase

## Takeaway

Stop: describing your codebase to the agent. Start: listing only what it gets wrong.
