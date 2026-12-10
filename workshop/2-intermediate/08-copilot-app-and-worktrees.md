# 8. Copilot App, sessions, and worktrees

**Time:** 10 min

## Problem

- One session at a time means you wait while the agent works.
- Two agents in one folder overwrite each other's changes.

## Solution

- Run several sessions at once in the Copilot App.
- Give each session its own git worktree so they can't collide.
- TODO: Projects, and when to use them
- TODO: Copilot Fusion, what it is and when it's worth the cost

## Lab

1. Open this repo in the Copilot App.
2. Start two sessions, each in its own worktree, on two different exercise ideas.
3. Watch both run. Check that neither touched the other's files.

## Takeaway

Start: one worktree per work item.
