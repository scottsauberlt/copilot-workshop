# 3. Context and token management

**Time:** 10 min · **Talk tip:** 3

## Problem

- Every message resends the whole conversation plus your instructions.
- Too much context gives worse answers and costs more. Past roughly 250K tokens you're in the Dumb Zone.
- If you're autocompacting, you've gone too far.

## Solution

- Roughly 1 token is 4 characters.
- Keep context usage on screen at all times.
- Clear or start a new session often. New change to a shipped feature? New session, don't resume the old one.
- On a fixed Copilot budget, tokens are money. TODO: how premium requests and budgets work today

## Lab

1. Show current context usage. TODO: command
2. Put context usage in your status line. TODO: steps
3. Clear the session and confirm usage drops.

## Takeaway

Stop: resuming old sessions for new work.
