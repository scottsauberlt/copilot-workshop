# 10. MCP servers and CLIs

**Time:** 10 min

## Problem: The agent only sees your repo

- The agent only sees your repo. Issues, pipelines, and the browser are out of reach.
- Every MCP server adds its tool descriptions to your context, used or not

## Solution: CLIs first, then MCP

- Connect your whole delivery cycle: Jira, Figma, GitHub, Azure
- If a CLI exists (gh, az, dotnet), prefer it. No context cost until used.
- Add an MCP server when there’s no good CLI, like a browser

## Lab

1. Ask Copilot to list the open issues in your fork using gh
2. Add a browser MCP server and have Copilot check a page in the running app
3. Compare context usage before and after adding the server

## Takeaway

Start: reaching for a CLI before an MCP server.
