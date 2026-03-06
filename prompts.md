# Claude Code Prompt Plan

Use these prompts in sequence. Each prompt is one Claude Code session — run `/clear` between phases to keep context fresh. Commit after each phase.

---

## Phase 0: Repo Init + Project Scaffold

```
Initialize a git repo and create a .NET 8 solution called MlbSalaryTracker with two projects:

1. src/MlbSalaryTracker — console application
2. tests/MlbSalaryTrackerTests — xUnit test project referencing the console app

Solution structure per the CLAUDE.md spec. Add a .gitignore for .NET (bin/, obj/, logs/, output/, *.user, .vs/).

In the console app:
- Create Models/ and Services/ directories
- Add appsettings.json with sections for: LeagueMinimumSalary (int, default 740000), RequestDelayMs (int, default 2000), output file path, and PositionMappings (empty dictionary for now)
- Add NuGet packages: HtmlAgilityPack, CsvHelper, ClosedXML, Serilog, Serilog.Sinks.Console, Serilog.Sinks.File, Microsoft.Extensions.Configuration.Json
- Wire up Serilog in Program.cs with console + file sinks
- Wire up IConfiguration from appsettings.json
- Create the Player model and SalarySource enum per the CLAUDE.md spec
- Create empty interface stubs: IEspnScraper, ISpotracScraper, IPlayerMatcher, ICsvExporter

In the test project:
- Create Unit/ and Integration/ directories and a Fixtures/ directory for HTML samples
- Add NuGet packages: xUnit, FluentAssertions, NSubstitute, Microsoft.NET.Test.Sdk
- Add one placeholder test that asserts true so we can verify the test runner works

Verify: `dotnet build` succeeds, `dotnet test` runs the placeholder test.

Commit: `chore: scaffold solution with console app and test project`
```

---

## Phase 1: Spotrac Scraper (TDD)

### Step 1 — Write failing tests first

```
We're going to build the Spotrac scraper using TDD. Start with the tests.

Create tests/MlbSalaryTrackerTests/Integration/SpotracScraperTests.cs. I have a saved copy of the Spotrac MLB salary list page at tests/MlbSalaryTrackerTests/Fixtures/spotrac-sample.html. Write tests against this fixture file (not live HTTP).

Write these tests — they should all FAIL (Red) since SpotracScraper doesn't exist yet:

1. ParsesAllPlayersFromFixture — parses the fixture HTML and asserts the total player count is reasonable (> 500)
2. ParsesPlayerName — picks a known player from the fixture and asserts the name is parsed correctly
3. ParsesPlayerTeam — asserts team abbreviation is parsed for a known player
4. ParsesPlayerSalary — asserts salary is parsed as an integer for a known player with a contract
5. ParsesContractStatus — asserts contract status fields are populated for a known player
6. HandlesRowWithMissingData — asserts that a malformed row doesn't crash the parser, it gets skipped and logged

Before writing selectors, read tests/MlbSalaryTrackerTests/Fixtures/spotrac-sample.html and describe the HTML table structure you see. Then write the tests based on actual player data in the fixture.

Run `dotnet test` — all 6 tests should fail. Commit: `test: red — Spotrac scraper integration tests`
```

### Step 2 — Make them pass

```
Now implement SpotracScraper : ISpotracScraper to make all the Spotrac tests pass (Green).

The scraper should:
- Accept HTML content (string) for testability, with a separate method that fetches via HttpClient for production use
- Parse each row into a SpotracPlayer record: Name, Team, Position, Salary, ContractStatus, ContractYearsRemaining, ContractTotalValue
- Use the configured request delay between HTTP calls
- Log total player count and any rows that failed to parse
- Return a List<SpotracPlayer>

Run `dotnet test` — all 6 tests should pass. Commit: `feat: green — Spotrac scraper implementation`
```

### Step 3 — Refactor

```
Review SpotracScraper.cs for cleanup opportunities: extract parsing helpers, improve error handling, simplify LINQ chains. Don't change behavior — run `dotnet test` after each change to confirm tests still pass.

Commit: `refactor: clean up Spotrac scraper`
```

---

## Phase 2: ESPN Scraper (TDD)

### Step 1 — Red

```
Same TDD approach for the ESPN scraper. I have a saved copy of the ESPN fantasy player pool page at tests/MlbSalaryTrackerTests/Fixtures/espn-sample.html.

Create tests/MlbSalaryTrackerTests/Integration/EspnScraperTests.cs with tests:

1. ParsesAllPlayersFromFixture — total player count is reasonable
2. ParsesPlayerName — known player name is correct
3. ParsesPlayerTeam — team abbreviation is correct
4. ParsesPlayerPositions — positions are parsed (some players have multiple)
5. HandlesPagination — if the fixture has pagination indicators, test that the scraper recognizes there are more pages (mock or fixture-based)
6. HandlesRowWithMissingData — malformed row is skipped gracefully

Read the ESPN fixture HTML first to understand the structure before writing tests.

Run `dotnet test` — new tests fail, old tests still pass. Commit: `test: red — ESPN scraper integration tests`
```

### Step 2 — Green

```
Implement EspnScraper : IEspnScraper to make all ESPN tests pass.

Same pattern as Spotrac: accept HTML string for testing, separate HTTP fetch for production. Handle pagination if the player list spans multiple pages. Parse each entry into EspnPlayer: Name, Team, Position(s). Log totals and failures.

Run `dotnet test` — all tests pass. Commit: `feat: green — ESPN scraper implementation`
```

### Step 3 — Refactor

```
Review and clean up EspnScraper.cs. Run tests after changes. Commit: `refactor: clean up ESPN scraper`
```

---

## Phase 3: Player Matcher (TDD)

### Step 1 — Red

```
Create tests/MlbSalaryTrackerTests/Unit/PlayerMatcherTests.cs. These are pure unit tests — no HTML, no HTTP. Use hand-crafted EspnPlayer and SpotracPlayer objects.

Write tests for each scenario:

1. ExactMatch_ReturnsSalaryFromSpotrac — name, team, position all match; salary populated
2. MatchWithNoSalary_FreeAgent — matched but no salary, contract status is free agent → LeagueMinimum_FreeAgent
3. MatchWithNoSalary_Arbitration — same but arbitration → LeagueMinimum_Arbitration
4. MatchWithNoSalary_TeamControl — same but pre-arb → LeagueMinimum_TeamControl
5. NoMatch_NotFound — no Spotrac player matches → LeagueMinimum_NotFound, salary = league minimum
6. TeamMismatch_DoesNotMatch — same name and position but different team → no match
7. PositionMismatch_DoesNotMatch — same name and team but no position overlap → no match
8. MultiplePositions_MatchesOnOverlap — ESPN lists "2B, SS", Spotrac lists "SS" → match succeeds

Run `dotnet test` — new tests fail. Commit: `test: red — PlayerMatcher unit tests`
```

### Step 2 — Green

```
Implement PlayerMatcher : IPlayerMatcher to make all matcher tests pass.

- Accept List<EspnPlayer> and List<SpotracPlayer>
- Exact name + exact team + position set intersection
- Populate SalarySource based on match outcome and contract status
- Log structured mismatch details: player name, team, positions, which field(s) prevented match
- Log near-misses where name matched but team or position didn't
- Return List<PlayerRecord>

Run `dotnet test` — all pass. Commit: `feat: green — PlayerMatcher implementation`
```

### Step 3 — Refactor

```
Clean up PlayerMatcher. Run tests. Commit: `refactor: clean up PlayerMatcher`
```

---

## Phase 4: CSV/XLSX Export (TDD)

### Step 1 — Red

```
Create tests/MlbSalaryTrackerTests/Unit/CsvExporterTests.cs:

1. WritesHeaderRow — output CSV has the correct column headers in order
2. WritesPlayerData — a known PlayerRecord produces the expected CSV row
3. HandlesSpecialCharactersInName — names with commas, quotes, accents don't break CSV format
4. WritesAllRecords — given N records, output has N+1 lines (header + data)

Write to a temp file in the test, read it back, assert contents. Clean up in Dispose/teardown.

Run tests — fail. Commit: `test: red — CSV exporter unit tests`
```

### Step 2 — Green

```
Implement CsvExporter : ICsvExporter using CsvHelper. Output columns:
Name, Team, Position, Salary, ContractStatus, ContractYearsRemaining, ContractTotalValue, SalarySource

Also implement XlsxExporter with the same schema using ClosedXML (tests optional for now — the CSV tests cover the data mapping logic).

Run tests — pass. Commit: `feat: green — CSV and XLSX exporters`
```

### Step 3 — Refactor

```
Clean up exporters. Run tests. Commit: `refactor: clean up exporters`
```

---

## Phase 5: Wire It Up

```
Wire everything together in Program.cs:
1. Load configuration
2. Run SpotracScraper
3. Run EspnScraper
4. Run PlayerMatcher
5. Run CsvExporter (and optionally XlsxExporter based on config/CLI arg)
6. Log summary stats: total ESPN players, total matched, total league-minimum fallbacks by source type, total not-found

Add basic CLI argument parsing — support: --output-format csv|xlsx|both and --output-path <path>.

Run the full test suite to make sure nothing broke. Commit: `feat: wire up end-to-end pipeline in Program.cs`
```

---

## Phase 6: End-to-End Integration Test

```
Create tests/MlbSalaryTrackerTests/Integration/PipelineTests.cs:

1. FullPipeline_ProducesExpectedOutput — feed both scrapers fixture HTML, run through matcher and exporter, assert the output CSV contains expected rows for known players (a matched player, a league-minimum player, a not-found player)

This test uses the fixture files and exercises the full flow without live HTTP.

Run full suite. Commit: `test: end-to-end pipeline integration test`
```

---

## Ad-Hoc Prompts (use as needed)

**When Spotrac HTML structure changes:**
```
The Spotrac scraper is broken. I've saved a fresh copy of their page to tests/MlbSalaryTrackerTests/Fixtures/spotrac-sample.html. Read that file, update the failing tests to reflect the new structure if needed, then fix SpotracScraper.cs selectors. Red-green-refactor: update tests first, confirm they fail against current code, then fix the code.
```

**When ESPN HTML structure changes:**
```
Same as above but for ESPN — fresh page saved to tests/MlbSalaryTrackerTests/Fixtures/espn-sample.html. Update EspnScraper tests and implementation.
```

**When adding a new edge case:**
```
I found a matching bug: [describe the case]. Write a failing test that reproduces this exact scenario in PlayerMatcherTests, then fix PlayerMatcher to make it pass. Don't change any existing tests.
```

**When exporting to a new spreadsheet layout:**
```
I need to change the CSV output columns to: [list columns]. Update the CsvExporter tests first to expect the new column order, confirm they fail, then update CsvExporter and XlsxExporter to match.
```

---

## Prep Before You Start

Save local copies of the pages you'll scrape — this is critical:

1. **`tests/MlbSalaryTrackerTests/Fixtures/spotrac-sample.html`** — Save the full Spotrac MLB salary list page (Ctrl+S → "Webpage, HTML Only")

2. **`tests/MlbSalaryTrackerTests/Fixtures/espn-sample.html`** — Same for the ESPN fantasy player pool page. Save 2-3 pages if it paginates.

These fixture files are what the integration tests run against. Without them, Claude Code will have to guess at HTML structure.
