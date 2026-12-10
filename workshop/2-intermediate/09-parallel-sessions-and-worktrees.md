# 9. Parallel sessions, worktrees, and Fusion

**Time:** 10 min

## Problem: Waiting on one agent

- One session at a time means you wait while the agent works
- Two agents in one folder overwrite each other’s changes

## Solution: Parallel sessions in worktrees

- Run several sessions side by side in the App, each in its own git worktree
- Stop hand-picking subagents. The harness decides that better than we do.
- Copilot Fusion: [what it does and when it’s worth the cost]

## Lab

1. Start two sessions, each in its own worktree, on two different exercises
2. Watch both from the App while they run
3. Check that neither session touched the other’s files

## Takeaway

Start: one worktree per work item, several at once.
