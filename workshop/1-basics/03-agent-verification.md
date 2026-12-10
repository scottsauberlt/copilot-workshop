# 3. Agent verification

**Time:** 10 min · **Talk tip:** 2

## Problem: Agents will just do things

- Agents make assumptions if you let them
- Agents don’t know when they’re done unless you tell them

## Solution: Give agents a way to verify

- Automated tests the agent can run, and a browser so it can see the app
- One check script that runs everything, so done means the script passes
- A way to verify its work is the biggest productivity boost you can give an agent

## Lab

1. Ask Copilot to create scripts/verify.sh that builds and runs the tests
2. Break a test on purpose
3. Ask Copilot to make verify pass. Watch it find and fix the break.

## Takeaway

Start: giving every repo one verify command the agent can run.
