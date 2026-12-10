# 9. MCP servers and CLIs

**Time:** 10 min

## Problem

- The agent can only see your repo. Your issues, pipelines, and browser are out of reach.
- Every MCP server you add puts its tool descriptions in your context, used or not.

## Solution

- If a CLI exists (`gh`, `az`, `dotnet`), prefer it. It costs no context until used.
- Add an MCP server when there's no good CLI, or the agent needs something like a browser.
- Audit what's connected. Remove what you don't use.

## Lab

1. Ask Copilot to list the open issues in your fork using `gh`.
2. Add a browser MCP server and have Copilot check a page in the running app. TODO: which server and the config
3. Compare context usage before and after adding the server.

## Takeaway

Start: reaching for a CLI before an MCP server.
