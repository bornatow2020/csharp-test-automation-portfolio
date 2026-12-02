# C# test automation portfolio

![tests](https://github.com/bornatow2020/csharp-test-automation-portfolio/actions/workflows/tests.yml/badge.svg)

Example test automation project in **C# / .NET 10**: web UI tests with
**Playwright for .NET**, BDD scenarios with **Reqnroll** and REST API tests with
**RestSharp**, all run by **NUnit** in **GitHub Actions**.
New BDD tests are designed with an AI-assisted workflow in **Claude Code** and the
**Playwright MCP** server, with a human review at every step.

Sister projects with the same tests and the same workflow:
[python-test-automation-portfolio](https://github.com/bornatow2020/python-test-automation-portfolio)
(pytest, pytest-bdd, requests) and
[typescript-test-automation-portfolio](https://github.com/bornatow2020/typescript-test-automation-portfolio)
(Playwright Test, playwright-bdd, Playwright API testing).

The tests run against public demo applications built for practising test automation:

| Area | Application | Tool |
|---|---|---|
| Web UI | [Swag Labs – saucedemo.com](https://www.saucedemo.com) | Playwright for .NET (`Microsoft.Playwright.NUnit`), Reqnroll |
| REST API | [restful-booker](https://restful-booker.herokuapp.com/apidoc/index.html) | RestSharp |

## What it shows

- Page Object Model for UI tests (`Pages/`), with role-based and `data-test` locators
- BDD: Gherkin feature files (`Features/`) run with Reqnroll and NUnit, Cucumber
  expressions in the step definitions, shared steps in `CommonSteps.cs`,
  `Background` and `Scenario Outline`
- Browser lifecycle for BDD in Reqnroll hooks, with the page passed to the step
  classes through constructor injection (`Hooks/PlaywrightHooks.cs`)
- Plain NUnit browser tests on Playwright's `PageTest` base class (`Ui/`)
- A small API client with request and response records and a test data builder
  that uses `with` expressions (`Clients/`)
- NUnit fixtures: one-time set-up of the API token, clean-up of created data in tear-down
- Parametrised tests with `[TestCase]` and `[TestCaseSource]` and readable names
- Categories (`ui`, `api`, `bdd`) to run subsets of tests
- Screenshots and Playwright traces kept for failed UI tests and attached to the
  test results
- CI pipeline in GitHub Actions with the test results uploaded as an artifact
- AI-assisted test design: Claude Code subagents and the Playwright MCP server
  (see below)

## AI-assisted test design

New BDD features are created with the `/new-feature` command in
[Claude Code](https://code.claude.com). It runs three subagents defined in
`.claude/agents/` and stops for a human decision twice:

```mermaid
flowchart LR
    A["/new-feature product sorting"] --> B["test-designer<br/>explores the app with the Playwright MCP<br/>and writes the .feature file"]
    B --> C{"Human review<br/>of the Gherkin"}
    C -- changes --> B
    C -- approved --> D["test-implementer<br/>page objects and step definitions,<br/>runs dotnet test until green"]
    D --> E["test-reviewer<br/>read-only review"]
    E --> F["Human review<br/>of the diff, commit"]
```

| Part | File | Role |
|---|---|---|
| Playwright MCP | `.mcp.json` | Gives Claude Code a real browser to explore the app under test |
| test-designer | `.claude/agents/test-designer.md` | Explores the feature and writes declarative Gherkin; writes no code |
| test-implementer | `.claude/agents/test-implementer.md` | Implements page objects and steps; may not change the approved feature file or weaken assertions |
| test-reviewer | `.claude/agents/test-reviewer.md` | Read-only review against a checklist (locators, waits, async, duplicate steps, Gherkin style) |
| Workflow | `.claude/skills/new-feature/SKILL.md` | Runs the stages in order, with the approval gate before implementation |
| Conventions | `CLAUDE.md` | Project rules the agents follow |

The AI is used only while tests are written. The tests themselves are plain
C# code: they run without AI and without the MCP server, locally and in CI.

The login and shopping cart scenarios are the same as in the Python project.

## Project structure

```
.claude/agents/               Claude Code subagents (designer, implementer, reviewer)
.claude/skills/new-feature/   /new-feature workflow
.github/workflows/tests.yml   CI pipeline
PortfolioTests/
  Api/                        REST API tests
  Clients/                    API client, request/response records, test data builder
  Features/                   Gherkin feature files
  Hooks/                      Reqnroll hooks: browser, context and page per scenario
  Pages/                      page objects
  StepDefinitions/            Reqnroll step definitions, shared steps in CommonSteps.cs
  Support/                    traces and screenshots of failed tests
  Ui/                         plain NUnit browser tests
  TestSettings.cs             base URLs and demo credentials
  PortfolioTests.csproj       target framework and NuGet packages
.mcp.json                     Playwright MCP server for Claude Code
CLAUDE.md                     project conventions for Claude Code
CSharpTestAutomationPortfolio.slnx   solution
```

## Running the tests locally

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download), PowerShell 7
(`pwsh`, for Playwright's install script) and Git.

```powershell
dotnet build
pwsh PortfolioTests/bin/Debug/net10.0/playwright.ps1 install chromium
dotnet test
```

On Windows, PowerShell 7 can be installed with `winget install Microsoft.PowerShell`.
On Linux, add `--with-deps` to the install command to get the browser's system libraries.

Useful options:

```powershell
dotnet test --filter TestCategory=api                 # API tests only
dotnet test --filter TestCategory=bdd                 # BDD scenarios only
dotnet test --filter "FullyQualifiedName~LoginTests"  # tests whose name contains "LoginTests"
dotnet test --logger "console;verbosity=normal"       # list every test with its result
```

To watch the browser, set `HEADED=1` before running the UI tests:

```powershell
$env:HEADED = "1"; dotnet test --filter TestCategory=ui    # PowerShell
HEADED=1 dotnet test --filter TestCategory=ui              # bash
```

Screenshots and traces of failed UI tests are saved in
`PortfolioTests/bin/Debug/net10.0/playwright-artifacts/` and attached to the test results.
Open a trace with `pwsh PortfolioTests/bin/Debug/net10.0/playwright.ps1 show-trace <path-to-trace.zip>`.

Base URLs can be changed with the environment variables `UI_BASE_URL` and `API_BASE_URL`.

In Visual Studio 2022 or 2026, the [Reqnroll for Visual Studio](https://go.reqnroll.net/vs2022-extension)
extension adds syntax highlighting for feature files and navigation between steps
and their bindings. It replaces the SpecFlow extension, which should be disabled.

## Roadmap

- [x] UI: BDD scenarios for login
- [x] UI: BDD scenarios for the shopping cart
- [ ] UI: sort products by name and price and verify the order
- [ ] UI: end-to-end checkout flow
- [ ] API: update a booking (PUT / PATCH) with a token
- [ ] API: negative tests (missing fields, wrong types, unknown id)
- [ ] API: validate the response schema
- [ ] Run tests in parallel with NUnit `[Parallelizable]`
- [ ] HTML or Allure report published from CI
- [ ] Sister project in Java (Playwright for Java, Cucumber, REST Assured)
