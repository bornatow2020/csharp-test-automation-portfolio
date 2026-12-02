# C# test automation portfolio

Personal portfolio project: UI tests with Playwright for .NET, BDD scenarios with
Reqnroll and REST API tests with RestSharp, run with NUnit in GitHub Actions.
Sister project of python-test-automation-portfolio, with the same tests and the
same AI-assisted workflow.

It is not related to any employer or client. Never add code, names, URLs or data
from work projects; use only the public demo apps listed in README.md.

## How I want to work with Claude

- I am an experienced test automation engineer in C# (Playwright for .NET,
  SpecFlow, RestSharp, Selenium). Do not explain C# basics. Reqnroll is the
  successor of SpecFlow: point out where Reqnroll, NUnit 4 or the current
  Playwright API differ from what I may know.
- Keep changes small and explain each one. Do not rewrite files I did not ask
  you to change.
- Answer in English unless I write in another language.

## Project layout and conventions

- One test project, `PortfolioTests/`:
  `Pages/` page objects, `Clients/` API client, request and response records and
  the test data builder, `Ui/` plain NUnit browser tests (based on Playwright's
  `PageTest`), `Api/` API tests, `Features/` Gherkin, `StepDefinitions/` Reqnroll
  steps, `Hooks/` browser lifecycle for the BDD scenarios, `Support/` shared test
  infrastructure, `TestSettings.cs` base URLs and demo credentials.
- Every test class has a category, `[Category("ui")]` or `[Category("api")]`;
  feature files are tagged `@ui @bdd`.
- Async all the way: `async Task` methods with the `Async` suffix, every
  Playwright call awaited, never `.Result`, `.Wait()` or `async void`.
- UI assertions use Playwright's `Expect()` (auto-waiting); API assertions use
  NUnit `Assert.That`.
- Tests that create data delete it in `[TearDown]`.
- Nullable reference types are on; keep the build free of warnings.
- Test names describe the behaviour (`LoginShowsError`, `CreatedBookingCanBeReadBack`).

## Commands (from the repository root)

- Build: `dotnet build`
- Install the browser once, after the first build:
  `pwsh PortfolioTests/bin/Debug/net10.0/playwright.ps1 install chromium`
- All tests: `dotnet test`
- API only: `dotnet test --filter TestCategory=api`
- BDD only: `dotnet test --filter TestCategory=bdd`
- UI with a visible browser (PowerShell): `$env:HEADED="1"; dotnet test --filter TestCategory=ui`
- One test: `dotnet test --filter "FullyQualifiedName~LoginTests.StandardUserCanLogIn"`

All code, comments, Gherkin scenarios, test names and commit messages must be in English.

## BDD tests and the agent workflow

- Feature files live in `PortfolioTests/Features/<Area>.feature`, tagged `@ui @bdd`;
  step definitions in `PortfolioTests/StepDefinitions/<Area>Steps.cs`.
- Reqnroll step bindings are global: a step text may exist only once in the
  project. Steps used by more than one feature live in `StepDefinitions/CommonSteps.cs`.
- Step definitions use Cucumber expressions (`{string}`, `{int}`), not regular expressions.
- Step classes get `IPage` through constructor injection; `Hooks/PlaywrightHooks.cs`
  creates a new page for every scenario tagged `@ui`.
- Gherkin uses declarative business language; no selectors or UI details in steps.
- Locator priority in page objects: `GetByRole`, then `[data-test='...']`,
  then other CSS. No XPath.
- `/new-feature <feature>` runs the agent workflow: test-designer, my approval
  of the feature file, test-implementer, test-reviewer. I review the Gherkin
  before implementation and the diff before committing.
- The Playwright MCP is used only to explore the app while designing tests.
  Tests never depend on it; they run with plain `dotnet test` locally and in CI.
