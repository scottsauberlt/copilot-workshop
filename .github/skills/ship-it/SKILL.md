---
name: ship-it
description: >-
  End-to-end autonomous loop that carries a work item from idea to a review-ready PR
  in this repo with GitHub Copilot. Use when the user wants the whole thing carried
  through, e.g. "ship it", "ship this issue", "take this all the way to a PR", or when
  they hand over a GitHub issue number or URL and tell you to go. Orchestrates:
  grill-me → plan approval → implement → verify → code review → security review →
  open a concise draft PR → watch CI → Copilot code review and PR comments → notify.
  Runs hands-off after plan approval and pauses only at the defined human gates.
---

# Ship It

Carry one work item from idea to a review-ready pull request, autonomously, in this
repo. After the human approves the plan, run the whole pipeline hands-off and stop only
at a small set of human gates. The human grills the plan once at the start and reviews
the PR once at the end. You handle everything in between: making the build green,
surviving your own reviews, and clearing CI and PR review comments.

This skill chains tools that already exist: the `grill-me` skill in this repo
(`.github/skills/grill-me`), Copilot's code-review and security-review agents, the
repo's verify gate, and the `gh` CLI. Lean on them; don't reinvent what they do. The PR
body format and PR-comment handling are built into this skill (Phases 5 and 7).

## The loop at a glance

```
 [human] grill the issue + approve the plan        ← gate: plan approval
    │
    ▼
 implement ──► verify gate (loop until green)        ← gate: can't get green (rare)
    │
    ▼
 code review ──► fix the confident findings          ← gate: uncertain findings (rare)
    │
    ▼
 security review ──► fix the confident findings      ← gate: uncertain findings (rare)
    │
    ▼
 open draft PR ──► watch CI (loop until green) ──► mark ready, request Copilot review
    │
    ▼
 address PR comments ──► fix confident comments      ← gate: uncertain comments
    │
    ▼
 notify: PR is green and ready                       ← gate: human approves / requests changes
    │
    └──── on "request changes" or new comments ──► back to implement/fix and re-run
```

The gates differ in *posture*, not mechanics. Code review and security review should
almost always clear without bothering the human, so hold a high bar before pausing
there. Pausing is the rare exception. PR review comments are more of a coin flip, so
don't agonize over borderline calls; when genuinely torn, ask.

## Operating principles

**Run hands-off after plan approval.** Once the human approves the plan, don't ask
permission for each step. Execute the pipeline. The only legitimate reasons to stop are
the gates below. If you want to check in "just to be safe," don't. The human chose
autopilot so they don't have to babysit.

**Keep a live todo list in lockstep with reality.** Build the todo list at the start of
the run with one item per phase (Grill/plan, Implement, Verify, Code review, Security
review, Open PR, Watch CI, Address comments, Hand off). Add sub-items for meaningful
chunks of long phases like Implement. Use the session's todo tracking (for example, the
`todos` table in the session SQL database). **Exactly one item is `in_progress` at any
time.** Mark an item `in_progress` when you *start* its work and `done` when you
*finish* it. Never let the list lag behind what you're doing. Status updates are an
exception to the hands-off rule: that rule suppresses *questions and check-ins*, not
status. The list is how the human watches progress without being asked anything.

**Post a short phase summary at each boundary.** After implementing, after the reviews,
after opening the PR, after CI goes green, and so on, print one or two lines: what just
happened and what's next. These let the human watch and interrupt if something looks
wrong. They are *not* questions and never block. Keep them terse.

**The confidence bar (when to fix and when to ask).** You're confident when you
understand the root cause, the fix is clearly correct, and it doesn't change product
behavior in a way the human might not want. Apply those fixes silently. Pause only when
a finding is genuinely ambiguous, when fixing it would change intended behavior or
scope, or when you can't tell whether it's a real problem. When you pause, use
`ask_user` to present the specific finding, your read on it, and a recommendation. Don't
ask an open-ended "what do you want to do?"

**Notify the human at the two moments they're waiting on you:** when you hit a gate and
need them, and when the PR is finally green and ready. Use `ask_user` for gates and a
clear, skimmable final status for the handoff. Don't send notifications for routine
phase summaries; save them for "I need you" moments so they stay meaningful.

**Keep the working tree honest.** Re-run the verify gate after every batch of fixes
(after the reviews, after CI fixes, after comment fixes). A fix that breaks the gate
isn't a fix. Never push red.

## Phase 0: Grill the issue and get the plan approved · GATE

This phase runs in plan mode. Present the plan for approval with plan mode's approval
step, never as loose message text. Don't touch any code until the plan is approved.

0. **Preflight.** Fail fast before doing any work. Confirm `gh` is authenticated and
   pointed at the right repo with `gh auth status` and `gh repo view`. If either is
   wrong, stop and say so now. Don't discover it at Phase 5 after the work is done.
1. **Resolve the work item.** It may arrive as a GitHub issue or a verbal description:
   - **GitHub issue** (a number or a `github.com/.../issues/<n>` URL): run
     `gh issue view <n> --comments` to get the title, body, and discussion. Add
     `--repo owner/name` if the URL points to another repo.
   - **Verbal description**: work from what the human said; nothing to fetch.

   Either way, restate the work so you're sure you understand the intent before you
   grill.
2. **Enter plan mode** before grilling (skip this if the session is already in plan
   mode). Grilling and planning happen entirely in plan mode, so nothing is changed
   before the plan is approved. `ask_user` still works in plan mode, which is all
   grill-me needs.
3. **Grill it.** Use the `grill-me` skill to stress-test the design against the codebase
   and resolve every branch of the decision tree. Kill ambiguity here; settling a
   question now is far cheaper than after the PR is open.
4. **Write the plan and request approval.** Write the full plan: what you'll build, how,
   and how you'll verify it. Then submit it through plan mode's approval step. That is
   the plan-approval gate. On approval, continue in autopilot for the rest of the
   pipeline. On rejection or feedback, fold it in, update the plan, and request approval
   again.

   **Hard rule:** never substitute plain message text for this gate. The plan must go
   through the approval step so the human actually sees it before approving.
5. **Make sure you're on a feature branch (after approval).** If the session already
   runs in a dedicated worktree or feature branch (as GitHub Copilot app sessions do),
   use it. Otherwise, create an isolated worktree on a new branch so the main checkout
   stays clean:

   ```bash
   git worktree add ../copilot-workshop-<slug> -b <branch>   # feat/<slug> or fix/<issue-n>-<slug>
   ```

   Run every later phase on that branch. Never commit straight to `main`.

## Phase 1: Implement

Execute the approved plan. Read `AGENTS.md` first and follow its conventions and the
surrounding code. For this repo:

- **Layout:** `src/HrApp` is the ASP.NET Core host (entities in `Data/`, one
  `Map*Endpoints` extension per resource in `Endpoints/`, log messages in `Log.cs`).
  `src/HrApp.Client` is the Blazor WebAssembly UI (`Pages/`, and typed `HttpClient`
  services in `Services/` that return `ApiResult`). `src/HrApp.Shared` holds the DTOs and
  DataAnnotations edit models.
- **Tests for every behavior change:** API integration tests in
  `tests/HrApp.Tests/Api` (`WebApplicationFactory`) and bUnit page tests in
  `tests/HrApp.Tests/Client` (base class `ComponentTestBase`).
- **Validation:** DataAnnotations on the shared edit models. Check uniqueness and other
  rules on the server and return `ValidationProblem`.
- **Packages:** don't put `Version` on `PackageReference`. Set versions in
  `Directory.Packages.props`.
- **Database:** created with `EnsureCreated` (no migrations). After changing an entity,
  delete `hrapp.db`. SQLite can't order or sum `decimal` columns in SQL, so do that in
  memory.
- **Warnings are errors**, so don't introduce any. Never commit `*.db` files or secrets.
- Record significant architecture decisions in `docs/adr`.

Commit in logical chunks with clear messages.

Phase summary when done: what you built, which files, and anything you deferred.

## Phase 2: Verify until green

Run the repo's verify gate, then loop (fix, re-run) until it passes clean. Don't move on
with a red gate.

The gate mirrors CI (`.github/workflows/ci.yml`):

```bash
dotnet restore
dotnet build --no-restore                        # warnings are errors
dotnet format --verify-no-changes --no-restore   # CI fails if formatting is off
dotnet test --no-build
```

If formatting fails, run `dotnet format` to fix it, then re-run the gate. If `AGENTS.md`
or CI changes, follow the current definition rather than this list.

Every gate failure is a real failure. Fix it, including writing any tests it needs.
Never route around it.

**If you genuinely can't get it green · GATE (rare).** The default is persistence: as
long as failures trace to your change, keep fixing. Don't escalate just because it takes
a few tries. But don't loop forever. Stop and ask the human when either is true:

- You've **root-caused the failure to something outside your diff.** The fast way to
  tell: run the gate on a clean `main`. If it fails the same way there, it's pre-existing
  and not yours to fix silently. The same applies if it needs an environment you don't
  have (a credential, network access, or a missing SDK) or demands something this change
  legitimately can't satisfy.
- You've made about three genuinely *distinct* fix attempts and it's still red for a
  reason you can't pin down. Once you're guessing rather than diagnosing, stop.

Escalating means **stop and ask. Never weaken the gate to end the loop.** Don't disable a
check, add a suppression, lower a threshold, or skip or comment out a test. When you
stop, present the exact failing output, your root-cause read, what you tried, and a
recommendation.

## Phase 3: Code review · GATE

1. Run Copilot's code-review agent (for example, `/review` in Copilot CLI) on the working
   diff to get high-confidence findings.
2. **Fix the confident ones** directly, using the bar from Operating principles.
3. **Style and refactor findings need a metric.** Don't apply a "this reads nicer"
   change on taste alone; that's how bikeshedding sneaks in. Apply a style or structural
   finding only if it *measurably* improves something: lower cyclomatic complexity,
   shallower nesting, less duplication, or fewer parameters. If you can show the metric
   moved, apply it and note the before and after. Otherwise, drop it or take it to the
   gate.
4. **Gate:** for the rare finding you genuinely can't call (an intended-behavior
   question, real but maybe not worth it, or ambiguous), present it with your
   recommendation and wait.
5. Re-run the verify gate after fixes.

## Phase 4: Security review · GATE

1. Run Copilot's security-review agent (for example, `/security-review`) on the pending
   changes.
2. **Fix the confident findings** directly.
3. **When unsure, prove it with a test.** If a finding might be a real vulnerability but
   you're not certain, write a test that exercises the suspected hole. An API test with
   `WebApplicationFactory` usually works best here. A passing exploit-style test turns
   "maybe" into "yes, fix it." If you can't make it demonstrate a problem, that's strong
   evidence of a false positive.
4. **Gate:** present anything still genuinely uncertain after the test, with the test
   and your read. This should be very rare.
5. Re-run the verify gate after fixes.

CI also runs gitleaks secret scanning and CodeQL (`.github/workflows/codeql.yml`), so
fix anything they'd flag before you push.

## Phase 5: Open the PR as a draft

**First, confirm you built what was asked.** Re-read the issue's acceptance criteria from
Phase 0. If the work came in verbally with none stated, use the intent you restated and
the approved plan. Check the implementation against each item. If anything is unmet, go
back to Phase 1 before opening the PR. If an acceptance criterion turns out to be
infeasible or contradicts the approved plan, that's a gate: stop and surface it rather
than quietly shipping something different.

Then:

1. Push the branch: `git push -u origin HEAD`.
2. Open the PR **as a draft**: `gh pr create --draft --title "<title>" --body "<body>"`.
   Link the issue in the body (`Closes #<n>`) when there is one. A draft doesn't ping
   reviewers or review bots yet. You mark it ready in Phase 6 once CI is green.
3. **Write the body in the concise format below.**

Phase summary: the PR URL.

### PR format

Every PR description has exactly two short sections:

```markdown
## Why
One or two sentences: the problem or motivation. Link the issue if one exists.

## What
- Bullet per meaningful change (not per file)
```

**Rules:**

- **Why before what.** Reviewers can read the diff for the what, but they can't infer
  intent. If only one section survives, keep Why.
- **One bullet per decision, not per edit.** "Reject duplicate department names on the
  server" is a bullet; "updated DepartmentEndpoints.cs" is noise.
- **No empty scaffolding.** Leave out Testing, Screenshots, or Checklist sections unless
  they carry real content. If tests or screenshots genuinely matter for review, add the
  section with the content.
- **The title does the heavy lifting:** imperative mood, specific, under about 70
  characters. It's what survives in `git log` after a squash merge.
- Keep the body under about 10 lines for a typical PR. A large PR earns more Why context,
  not more sections.

**Example:**

```markdown
Title: Add a phone number field to employees

## Why
HR needs a contact number for each employee (closes #12).

## What
- Add an optional, validated `PhoneNumber` to the employee entity, DTOs, and edit model
- Show and edit it on the employee form and details page
- Cover it with API and bUnit tests
```

## Phase 6: Watch CI until green, then mark ready

1. Watch the checks: `gh pr checks <n> --watch` blocks until they finish.
2. **On failure, fix the cause; don't just retry.** Pull the failing job's logs
   (`gh run view <run-id> --log-failed`), diagnose, fix, re-run the verify gate, push,
   and watch again.
3. **Flaky test: find the root cause, don't paper over it.** If a test fails
   non-deterministically, find out *why* (ordering, shared state such as a shared SQLite
   database, timing, or a real race) and fix that. Re-running until it passes by luck
   just ships the flake to the next person. Call out infrastructure failures explicitly,
   but only once you've established that the cause isn't the code.
4. **Keep the branch current with `main`.** If `main` advances and conflicts appear or CI
   needs an up-to-date branch, rebase onto `main` (or merge it). Resolve conflicts
   honestly (no `-X ours`), re-run the verify gate, and push (`--force-with-lease` if you
   rebased). Then watch again.
5. Loop until CI is green.
6. **Once green, mark the PR ready and request a Copilot code review:**

   ```bash
   gh pr ready <n>
   gh pr edit <n> --add-reviewer @copilot
   ```

   This is when reviewers and review bots get pinged, which sets up Phase 7. `gh pr ready`
   does nothing if the PR is already ready. If your `gh` version can't add `@copilot` as
   a reviewer, request the review from the PR page or skip it if Copilot code review isn't
   enabled for the repo.

## Phase 7: Address PR comments · GATE

This skill handles review comments on the PR itself, whoever leaves them: Copilot code
review, another bot, or a human. Fetch the unresolved threads, triage each by confidence,
fix the confident ones with focused commits, then reply to and resolve every thread on
GitHub. You don't pause to get a triage table approved. You're already in autopilot, so
the confidence bar decides what you fix silently and what you take to the gate.

### Wait for comments and capture identifiers

Copilot code review and other bots usually comment a few minutes after the PR is marked
ready. Don't assume comments arrive instantly, but don't wait forever either: **wait about
a minute, then check once a minute for up to 5 minutes.** Start triaging as soon as
comments appear. If nothing has arrived after 5 minutes and the repo has no review
automation, say so and move to Phase 8.

Wait without busy-looping. Use a background command or a scheduled wake-up rather than
holding the session in a long foreground `sleep`.

You have the PR number from Phase 5. Also get the repo owner and name for the GraphQL
query:

```bash
gh repo view --json owner,name --jq '"\(.owner.login) \(.name)"'
```

### Fetch unresolved review threads

Pull every review thread and its comments with GraphQL, then keep only the unresolved
ones:

```bash
gh api graphql -f query='
query($owner: String!, $repo: String!, $pr: Int!) {
  repository(owner: $owner, name: $repo) {
    pullRequest(number: $pr) {
      reviewThreads(first: 100) {
        nodes {
          id
          isResolved
          isOutdated
          path
          line
          startLine
          comments(first: 20) {
            nodes { id body author { login } createdAt }
          }
        }
      }
    }
  }
}' -f owner='OWNER' -f repo='REPO' -F pr=PR_NUMBER
```

Keep threads where `isResolved == false`. Ignore pure bot overview comments with nothing
actionable (for example, a Copilot "reviewed N files" summary). For each remaining
thread, note:

- the thread `id` (needed to reply and resolve)
- the `path` and `line`/`startLine`
- the first comment's `body` and author

Read the whole conversation, because later replies may have already settled the concern.
If there are no unresolved threads, say so and move to Phase 8.

### Triage each thread by confidence

For each thread, read the commented file and the PR diff for it
(`gh pr diff <n> -- <path>`), then sort it into one of three buckets using the same bar
as code review:

- **Confident it's valid:** it names a real bug, a missing edge case, a security or
  performance issue, a legitimate convention violation (see `AGENTS.md`), or a clearly
  missing addition. Fix it.
- **Confident it's not valid:** a false positive, based on outdated code, already
  addressed in a later commit, pure preference, or contrary to the project's conventions.
  Reply with the reason and resolve it (see "Reply and resolve").
- **Genuinely unsure (gate):** take it to the human with your read and a recommendation.
  This gate fires most often, so don't agonize over borderline calls. When truly torn,
  ask rather than guess.

### Fix the valid threads with one focused commit each

For each valid thread, in the order they appear:

1. Make the change. If the comment has a ` ```suggestion ` block, apply it as closely as
   possible. For a multi-line thread (`startLine` to `line`), read the full range first.
2. Make a focused commit that references the comment. Use one commit per thread so each
   fix can be reviewed on its own:

   ```
   fix: reject duplicate department names on update

   Addresses PR review comment by @reviewer about the missing
   uniqueness check on department updates.
   ```

3. **Capture the commit SHA** right after committing (`git rev-parse --short HEAD`) and
   keep a map from thread ID to SHA. You'll cite the exact SHA when you resolve the
   thread; don't guess later which commit went with which thread.

Re-run the verify gate after the fixes. A fix that breaks the gate isn't a fix, and you
never push red. Then push **once** at the end so you start only one CI and review run:

```bash
git push
```

### Reply and resolve every thread

After pushing, close out each thread on GitHub. For each **valid** thread, reply with the
SHA you captured for it, then resolve it:

```bash
gh api graphql -f query='
mutation($threadId: ID!, $body: String!) {
  addPullRequestReviewThreadReply(input: { pullRequestReviewThreadId: $threadId, body: $body }) {
    comment { id }
  }
}' -f threadId='THREAD_ID' -f body="Resolved in <commit-sha>"

gh api graphql -f query='
mutation($threadId: ID!) {
  resolveReviewThread(input: { threadId: $threadId }) { thread { id isResolved } }
}' -f threadId='THREAD_ID'
```

For each **not-valid** thread, reply with a concise `Not going to fix due to <reason>`
(for example, "already addressed in <sha>", "outdated; the code has changed", or
"intentional, see <x>") using the same `addPullRequestReviewThreadReply` mutation, then
resolve it with `resolveReviewThread`. Leave the threads you took to the **gate** open;
the human owns them.

### Loop

Return to Phase 6 to watch CI again. New commits may trigger another Copilot review, so
fetch threads again and repeat until every thread is resolved **or gated** and CI is
green. Gated threads mean stop, not spin. Once the only unresolved threads are ones
you've gated for the human, hand off (Phase 8). Don't loop waiting for them to clear.

## Phase 8: Hand off · GATE (human reviews)

When CI is green and every review thread is resolved or gated, hand the PR back with a
clear status:

- PR URL
- a one-line summary of what shipped
- CI status (green)
- comments resolved, with any gated threads called out explicitly
- "ready for your review"

Then stop and wait. The human will approve or request changes.

## Phase 9: The feedback loop

When the human requests changes or new review comments arrive, you're not done. Loop
back:

1. Understand exactly what's being asked. If it's ambiguous, grill it briefly.
2. Make the changes (Phase 1).
3. Re-run the verify gate (Phase 2).
4. If the changes are non-trivial, re-run the code review and security review (Phases
   3 and 4). Use judgment and skip them for tiny, obviously safe edits.
5. Push and watch CI again (Phase 6), then clear any new PR comments (Phase 7).
6. Notify that the PR is ready again (Phase 8).

Repeat until the PR is approved and merged. That's the whole loop: one issue, carried to
the finish.

## Practical notes

- **Unattended runs.** This skill proceeds without asking between steps, but Copilot may
  still ask for tool permissions depending on the session's settings. For a truly
  hands-off run, start in autopilot with the needed tools allowed. Mention this once if
  permission prompts are interrupting the flow.
- **`gh` must be authenticated** and pointed at `scottsauberlt/copilot-workshop` (or the
  fork you're working in).
- **Stay on the feature branch.** Everything after Phase 0 happens on the branch or
  worktree from Phase 0. Don't merge or close the PR yourself; approving and merging is
  the human's call. If you created a worktree, offer to remove it once the PR is merged
  (`git worktree remove ../copilot-workshop-<slug>`), but don't do it unprompted, because
  unmerged work would be lost.
