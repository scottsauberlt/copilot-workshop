# 4. Context and token management

**Time:** 10 min · **Talk tip:** 3

## Problem: Agents need context

- Every message resends the whole conversation plus your instructions
- Past roughly 250K tokens you’re in the Dumb Zone
- If you’re autocompacting, you’ve gone too far

## Solution: Manage your context

- Keep context usage on screen at all times
- Start a new session often. In the App it’s one click.
- New change to a shipped feature? New session, don’t resume the old one.

## Lab

1. Find the context usage for your current session in the App
2. Start a new session and confirm usage starts near zero
3. Compare the cost of your two sessions so far

## Takeaway

Stop: resuming old sessions for new work.
