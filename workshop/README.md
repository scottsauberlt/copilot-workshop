# GitHub Copilot: from Prompt to Pull Request

A 3-hour hands-on workshop. You start with a prompt and end with a software factory.

Every module follows the same shape as the talk [The 10 Most Common Agentic Coding Mistakes](https://github.com/scottsauber/talks/tree/main/2026-11-07-IowaCodeCamp-10MostCommonAgenticCodingMistakes):

1. **Problem**: the mistake most teams make
2. **Solution**: what to do instead
3. **Lab**: try it on the HR app in this repo
4. **Takeaway**: one thing to start or stop doing on Monday

Each part ends with a workflow that puts the modules together: Basic, then `/ship-it`, then the factory.

## Before you arrive

- A GitHub account
- A GitHub Copilot license
- The .NET SDK this repo pins in `global.json`
- Copilot CLI installed and signed in. See [Setup](0-setup.md).

## Agenda

| Time | Module | Talk tip |
| --- | --- | --- |
| 5:00 | Pizza, drinks, socializing | |
| 5:15 | [Setup check](0-setup.md) | |
| **Part 1** | **Basics** | |
| 5:20 | [1. Prompting, models, and effort](1-basics/01-prompting-models-effort.md) | |
| 5:35 | [2. Agent verification](1-basics/02-agent-verification.md) | Tip 2 |
| 5:45 | [3. Context and token management](1-basics/03-context-and-tokens.md) | Tip 3 |
| 5:55 | [4. Right-sizing AGENTS.md](1-basics/04-agents-md.md) | Tip 4 |
| 6:05 | [5. Plan mode and right-sizing work](1-basics/05-plan-mode-and-right-sizing-work.md) | Tip 5 |
| 6:10 | [Workflow: Basic](1-basics/workflow-basic.md) | Live demo |
| 6:25 | Break | |
| **Part 2** | **Intermediate** | |
| 6:35 | [6. Autopilot mode](2-intermediate/06-autopilot.md) | Tip 1 |
| 6:45 | [7. Built-in commands and skills](2-intermediate/07-commands-and-skills.md) | |
| 6:55 | [8. Copilot App, sessions, and worktrees](2-intermediate/08-copilot-app-and-worktrees.md) | |
| 7:05 | [9. MCP servers and CLIs](2-intermediate/09-mcp-and-clis.md) | |
| 7:15 | [10. The right guardrails](2-intermediate/10-guardrails.md) | Tips 6, 7, 8 |
| 7:25 | [11. Copilot code review and PR classifiers](2-intermediate/11-code-review.md) | Tip 9 |
| 7:30 | [Workflow: /ship-it](2-intermediate/workflow-ship-it.md) | Live demo |
| 7:40 | Break | |
| **Part 3** | **Advanced** | |
| 7:45 | [12. GitHub Agentic Workflows](3-advanced/12-agentic-workflows.md) | |
| 7:55 | [13. Software factory](3-advanced/13-software-factory.md) | Live demo |
| 8:10 | JetBrains giveaway | |

## For the facilitator

- The repo starts with no `AGENTS.md`, no verify script, and no skills on purpose. Attendees build them in the labs.
- Each part's workflow lab is the one to protect. If time runs short, cut module labs to demos and keep the workflow.
- Exact Copilot CLI commands change often. Check every command in these files against the current CLI the week of the workshop.
- Exercise ideas for the labs are in the [root README](../README.md#workshop-exercise-ideas).
