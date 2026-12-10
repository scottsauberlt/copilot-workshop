# Workflow: /ship-it

**Time:** 10 min · Puts modules 6 to 11 together.

One command takes a work item from idea to a green, review-ready PR.

## The workflow

1. Grill on a GitHub issue, Jira issue, or free text
2. Approve the plan, then switch to Autopilot
3. Create a new worktree
4. Implement the plan
5. Run verify until it passes
6. Code review and simplify. Fix what it's confident in. Ask about the rest.
7. Security review. Fix what it's confident in. Unsure? Write a test that proves the issue.
8. Run verify again
9. Smoke test the running app
10. Open a draft PR using the `concise-pr` skill
11. Watch CI and fix failures. Flaky test? Find the root cause.
12. Address Copilot code review comments
13. Notify you when the PR is green with no open comments
14. You mark it ready, then approve or request changes

## Lab

1. Create a `ship-it` skill that runs the steps above. TODO: starter `SKILL.md` to copy
2. Create a GitHub issue in your fork for **paging on `GET /api/employees`**.
3. Run `/ship-it` on the issue and step away.

## Done when

- A draft PR is open in your fork
- CI is green
- You were only asked about the plan and anything the agent was unsure of

## For the facilitator

- CI is needed for steps 11 to 13. TODO: add a workflow that runs `scripts/verify.sh`, or have attendees build it
- This lab won't finish in 10 minutes. Start it, move to Part 3, and check back.
