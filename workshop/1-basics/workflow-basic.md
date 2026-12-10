# Workflow: Basic

**Time:** 15 min · Puts modules 1 to 5 together.

## The workflow

1. Grill: have Copilot interview you about the work item
2. Approve the plan
3. Implement the plan
4. Run the verify script until it passes

## Lab

Work item: add a **phone number** field to employees, end to end (entity, DTO, form, details page, tests).

1. Start a new session.
2. Switch to plan mode. TODO: keystroke
3. Ask Copilot to interview you about the work item until nothing is unclear.
4. Read the plan. Push back on at least one thing.
5. Approve and let it build.
6. Confirm `./scripts/verify.sh` passes and the field shows in the running app.

## Done when

- Verify passes
- You can add an employee with a phone number in the browser

## Stretch

Pick another item from the [exercise ideas](../../README.md#workshop-exercise-ideas).
