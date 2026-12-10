# Workflow: /ship-it

**Time:** 10 min · Puts modules 7 to 12 together.

One command takes a work item from idea to a green, review-ready PR.

## The workflow

1. You: grill on a GitHub issue, Jira issue, or free text
2. You: approve the plan, then switch to Autopilot
3. Agent: create a new worktree
4. Agent: implement the plan
5. Agent: run verify until it passes
6. Agent: code review and simplify. Ask about anything unsure.
7. Agent: security review. Unsure? Write a test that proves it.
8. Agent: run verify again
9. Agent: smoke test the running app
10. Agent: open a draft PR with the concise-pr skill
11. Agent: watch CI and fix failures
12. Agent: address Copilot code review comments
13. Agent: notify you when the PR is green
14. You: mark it ready, then approve or request changes

Steps that start with "You" are yours. Everything else runs on Autopilot.

## Lab

1. Create a ship-it skill that runs the steps above
2. Create a GitHub issue in your fork: paging on GET /api/employees
3. Start a new session in the App, run /ship-it on the issue, and step away

TODO: starter `SKILL.md` for `ship-it` to copy

## Done when

- A draft PR is open in your fork
- CI is green
- You were only asked about the plan and anything the agent was unsure of

## For the facilitator

- CI is needed for the "watch CI" steps. TODO: add a workflow that runs `scripts/verify.sh`, or have attendees build it
- This lab won't finish in 10 minutes. Start it, move to Part 3, and check back.
