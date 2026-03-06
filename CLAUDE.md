# MLB Salary Tracker

C# .NET 8 console app that scrapes ESPN fantasy baseball player pools and cross-references Spotrac MLB salary data to produce a CSV/XLSX for roster spreadsheet salary lookups.

## Build & Run

```bash
dotnet build
dotnet test
dotnet run --project src/MlbSalaryTracker -- [options]
```

## Solution Structure

```
MlbSalaryTracker.sln
├── src/MlbSalaryTracker/          ← Console app
│   ├── Models/
│   ├── Services/
│   ├── appsettings.json
│   └── Program.cs
└── tests/MlbSalaryTrackerTests/   ← xUnit test project
    ├── Unit/
    └── Integration/
```

- Entry point: `Program.cs` with top-level statements
- Scraping services in `Services/` — one class per source (`EspnScraper`, `SpotracScraper`), each behind an interface
- Matching logic in `Services/PlayerMatcher.cs`
- Export logic in `Services/CsvExporter.cs` (and `XlsxExporter.cs` if needed)
- Configuration via `appsettings.json`
- Logging: Serilog throughout

## Test Project

`MlbSalaryTrackerTests` is a separate xUnit project referencing the main project. Organize tests:
- `Unit/` — matcher logic, position normalization, export formatting, model validation. No HTTP, no file I/O.
- `Integration/` — scraper parsing against saved HTML fixtures in `tests/MlbSalaryTrackerTests/Fixtures/`. No live HTTP in CI — use fixture files.

## TDD Workflow

Follow Red-Green-Refactor for all new logic:
1. **Red** — Write a failing test that defines the expected behavior
2. **Green** — Write the minimum code to make the test pass
3. **Refactor** — Clean up the implementation without changing behavior, re-run tests to confirm

When implementing a new feature or fixing a bug:
- Write the test(s) FIRST, run them to confirm they fail
- Then implement, run tests to confirm they pass
- Then refactor if needed, run tests again
- Do NOT write implementation code without a corresponding test

## Git Workflow

- Initialize a git repo at project creation
- Commit after each meaningful increment (scaffold, each new feature, each test suite)
- Use conventional commit messages: `feat:`, `test:`, `fix:`, `refactor:`, `chore:`
- Commit tests and implementation together when developed as a TDD pair
- Create a `.gitignore` for .NET projects (bin/, obj/, logs/, output/)

## Key Libraries

- `HtmlAgilityPack` or `AngleSharp` for HTML parsing
- `CsvHelper` for CSV export
- `ClosedXML` for XLSX export (if needed)
- `Serilog` + `Serilog.Sinks.Console` + `Serilog.Sinks.File`
- `Microsoft.Extensions.Configuration` for appsettings
- `xUnit` + `FluentAssertions` + `NSubstitute` for testing

## Data Model

Every player record includes: Name, Team, Position(s), Salary (current year payroll from Spotrac),  SalarySource enum.

`SalarySource` values:
- `Spotrac` — salary found directly
- `LeagueMinimum_FreeAgent` — on Spotrac, no salary, free agent
- `LeagueMinimum_Arbitration` — on Spotrac, no salary, arbitration-eligible
- `LeagueMinimum_TeamControl` — on Spotrac, no salary, pre-arb/team control
- `LeagueMinimum_NotFound` — not found on Spotrac at all

## Matching Rules

- **Exact match only** on name + team + normalized position — no fuzzy matching
- Position normalization is required (ESPN and Spotrac use different position codes). Maintain a configurable mapping in `appsettings.json`
- When a match fails, log which field(s) caused the mismatch

## Scraping Rules

- Spotrac: scrape the single full MLB salary list page, not individual player pages
- ESPN: scrape the full fantasy-eligible player pool
- Add configurable delays between HTTP requests (default in appsettings.json)
- Both scrapers must be behind interfaces for testability

## What NOT to Do

- Don't add a database, web server, API, or UI
- Don't use fuzzy name matching — surface mismatches in logs instead
- Don't hardcode the MLB league minimum — it's in appsettings.json
- Don't assume ESPN has a public API
- Don't write implementation code without a failing test first
