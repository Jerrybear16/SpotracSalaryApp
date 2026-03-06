# Claude Code Starter Kit — MLB Salary Tracker

Everything you need to build the project with Claude Code.

## What's In Here

```
CLAUDE.md                     ← Drop into your project root. Claude Code reads this automatically.
appsettings.template.json     ← Starter config. Gets generated into the project during Phase 0.
docs/
  prompts.md                  ← Phased build prompts with TDD workflow. One phase per CC session.
```

## How to Use This

### 1. Set up the repo

```bash
mkdir MlbSalaryTracker && cd MlbSalaryTracker
```

Copy `CLAUDE.md` into this directory. Copy `docs/` alongside it. Git init happens in Phase 0 — Claude Code handles it.

### 2. Save HTML samples BEFORE you start coding

This is the single most impactful prep step. Open the real Spotrac and ESPN pages in your browser, save the raw HTML:

```
tests/MlbSalaryTrackerTests/Fixtures/spotrac-sample.html
tests/MlbSalaryTrackerTests/Fixtures/espn-sample.html
```

You'll create the directory structure in Phase 0, then drop these files in before starting Phase 1. Claude Code builds and tests selectors against these fixtures instead of guessing at HTML structure or making live requests.

### 3. Work through the prompts

Open `docs/prompts.md`. Each phase follows TDD — Red, Green, Refactor — with git commits at each step:

| Phase | What | Commits |
|---|---|---|
| 0 | Repo init + scaffold | `chore: scaffold...` |
| 1 | Spotrac scraper | `test: red` → `feat: green` → `refactor` |
| 2 | ESPN scraper | `test: red` → `feat: green` → `refactor` |
| 3 | Player matcher | `test: red` → `feat: green` → `refactor` |
| 4 | CSV/XLSX export | `test: red` → `feat: green` → `refactor` |
| 5 | Wire up Program.cs | `feat: wire up...` |
| 6 | E2E integration test | `test: end-to-end...` |

**Between phases**: run `/clear` in Claude Code to reset context, start fresh.

### 4. Session tips

- **Use Plan Mode** (`Shift+Tab` twice) at the start of each phase
- **Use `ultrathink`** on Phase 1 and 2 — scraper selectors need deeper reasoning
- **Provide the HTML sample early**: "Read the fixture file and describe the table structure before writing tests"
- **Let CC run the tests** — it should run `dotnet test` after writing tests (Red), after implementation (Green), and after cleanup (Refactor)
- **Commit often** — the prompts include commit messages, but commit more frequently if a step is large
- **Use `/compact` at ~50%** context if a session runs long

### 5. When things break

Scraper selectors will break when sites change their HTML. The ad-hoc prompts at the bottom of `docs/prompts.md` handle this: save a fresh HTML copy to the Fixtures directory, then point Claude Code at it. The prompts are structured to update tests first (Red), then fix the code (Green).

## What the CLAUDE.md Does

Claude Code reads `CLAUDE.md` at the start of every session. It tells Claude:

- Solution structure (console app + test project)
- TDD workflow expectations (Red-Green-Refactor, tests before implementation)
- Git workflow (conventional commits, commit at each increment)
- Data model and SalarySource enum (so it doesn't invent its own)
- Matching rules and scraping constraints
- Hard boundaries (no database, no web server, no fuzzy matching)

It's ~90 lines. Every line competes for context window space, so there's no filler.

## Customizing

- **League minimum changes**: Update `LeagueMinimumSalary` in `appsettings.json` each season
- **Position mapping**: Populate the `PositionMappings` section in `appsettings.json` as mismatches surface in logs
- **Output schema changes**: Follow TDD — update exporter tests first, then implementation
