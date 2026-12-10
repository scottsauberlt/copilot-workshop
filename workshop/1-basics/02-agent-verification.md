# 2. Agent verification

**Time:** 10 min · **Talk tip:** 2

## Problem

- Agents make assumptions if you let them.
- Agents don't know when they're done unless you tell them.

## Solution

Give the agent a way to check its own work:

- Automated tests
- Browser access
- One script that runs everything, so "done" means the script passes

## Lab

1. Ask Copilot to create `scripts/verify.sh` that builds and runs the tests.
2. Break a test on purpose. Ask Copilot to make verify pass and watch it find and fix the break.
3. TODO: give Copilot browser access and have it check a page in the running app

## Takeaway

Start: giving every repo one verify command the agent can run.
