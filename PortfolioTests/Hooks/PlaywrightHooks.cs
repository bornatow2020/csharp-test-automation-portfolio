using Microsoft.Playwright;
using PortfolioTests.Support;
using Reqnroll;
using Reqnroll.BoDi;

namespace PortfolioTests.Hooks;

/// <summary>
/// Browser lifecycle for BDD scenarios tagged @ui: one browser for the whole run and
/// a new context and page for every scenario. The page is registered in Reqnroll's
/// container, so step classes get it through constructor injection.
/// </summary>
[Binding]
public sealed class PlaywrightHooks(IObjectContainer container, ScenarioContext scenario)
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;

    private IBrowserContext? _context;
    private IPage? _page;

    [BeforeScenario("@ui")]
    public async Task OpenPageAsync()
    {
        // Started on first use, so a run of the API tests alone needs no browser.
        _playwright ??= await Playwright.CreateAsync();
        _browser ??= await _playwright.Chromium.LaunchAsync(new() { Headless = !TestSettings.Headed });

        _context = await _browser.NewContextAsync();
        await _context.Tracing.StartAsync(FailureArtifacts.TracingOptions(scenario.ScenarioInfo.Title));
        var page = await _context.NewPageAsync();
        container.RegisterInstanceAs<IPage>(page);
        _page = page;
    }

    [AfterScenario("@ui")]
    public async Task ClosePageAsync()
    {
        if (_context is null || _page is null)
        {
            return;
        }

        await FailureArtifacts.StopTracingAsync(_context, _page, failed: scenario.TestError is not null);
        await _context.CloseAsync();
    }

    [AfterTestRun]
    public static async Task CloseBrowserAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}
