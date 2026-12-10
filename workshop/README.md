# GitHub Copilot: from Prompt to Pull Request

A 3-hour hands-on workshop in the **Copilot App**. You start with a prompt and end with a software factory.

Every module follows the same shape as the talk [The 10 Most Common Agentic Coding Mistakes](https://github.com/scottsauber/talks/tree/main/2026-11-07-IowaCodeCamp-10MostCommonAgenticCodingMistakes):

1. **Problem**: the mistake most teams make
2. **Solution**: what to do instead
3. **Lab**: try it on the HR app in this repo
4. **Takeaway**: one thing to start or stop doing on Monday

Each part ends with a workflow that puts the modules together: Basic, then `/ship-it`, then the factory.

Slides: [PowerPoint](slides/GitHub%20Copilot%20-%20From%20Prompt%20to%20Pull%20Request.pptx), or open [slides/index.html](slides/index.html) in a browser and use the arrow keys. The module numbers match.

## Before you arrive

- A GitHub account
- A GitHub Copilot license
- The .NET SDK this repo pins in `global.json`
- The Copilot App installed and signed in. See [Setup](0-setup.md).

## Agenda

| Time | Module | Talk tip |
| --- | --- | --- |
| 5:00 | Pizza, drinks, socializing | |
| 5:15 | Intro and [setup check](0-setup.md) | |
| **Part 1** | **Basics** | |
| 5:25 | [1. Meet the Copilot App](1-basics/01-copilot-app.md) |  |
| 5:35 | [2. Prompting, models, and effort](1-basics/02-prompting-models-effort.md) |  |
| 5:45 | [3. Agent verification](1-basics/03-agent-verification.md) | Tip 2 |
| 5:55 | [4. Context and token management](1-basics/04-context-and-tokens.md) | Tip 3 |
| 6:05 | [5. Right-sizing AGENTS.md](1-basics/05-agents-md.md) | Tip 4 |
| 6:15 | [6. Plan mode and right-sizing work](1-basics/06-plan-mode-and-right-sizing-work.md) | Tip 5 |
| 6:20 | [Workflow: Basic](1-basics/workflow-basic.md) | Live demo |
| 6:35 | Break | |
| **Part 2** | **Intermediate** | |
| 6:40 | [7. Autopilot mode](2-intermediate/07-autopilot.md) | Tip 1 |
| 6:50 | [8. Built-in commands and skills](2-intermediate/08-commands-and-skills.md) |  |
| 7:00 | [9. Parallel sessions, worktrees, and Fusion](2-intermediate/09-parallel-sessions-and-worktrees.md) |  |
| 7:10 | [10. MCP servers and CLIs](2-intermediate/10-mcp-and-clis.md) |  |
| 7:20 | [11. The right guardrails](2-intermediate/11-guardrails.md) | Tips 6, 7, 8 |
| 7:30 | [12. Copilot code review and PR classifiers](2-intermediate/12-code-review.md) | Tip 9 |
| 7:35 | [Workflow: /ship-it](2-intermediate/workflow-ship-it.md) | Live demo |
| 7:45 | Break | |
| **Part 3** | **Advanced** | |
| 7:50 | [13. GitHub Agentic Workflows](3-advanced/13-agentic-workflows.md) |  |
| 8:00 | [14. Software factory](3-advanced/14-software-factory.md) | Live demo |
| 8:10 | JetBrains giveaway | |

## For the facilitator

- The repo starts with no `AGENTS.md`, no verify script, and no skills on purpose. Attendees build them in the labs.
- Each part's workflow lab is the one to protect. If time runs short, cut module labs to demos and keep the workflow.
- Text in [square brackets] or marked TODO is a placeholder for a Copilot App detail to confirm the week of the workshop.
- Exercise ideas for the labs are in the [root README](../README.md#workshop-exercise-ideas).
