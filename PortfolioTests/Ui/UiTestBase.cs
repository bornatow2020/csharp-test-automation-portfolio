using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using PortfolioTests.Support;

namespace PortfolioTests.Ui;

/// <summary>
/// Base class for plain NUnit browser tests. Playwright's <see cref="PageTest"/> gives
/// every test a new browser context and page; this class records a trace and keeps it,
/// with a screenshot, only when the test fails.
/// </summary>
public abstract class UiTestBase : PageTest
{
    // NUnit runs the base class set-ups first, so Context and Page already exist here.
    [SetUp]
    public async Task StartTracingAsync() =>
        await Context.Tracing.StartAsync(FailureArtifacts.TracingOptions(TestContext.CurrentContext.Test.Name));

    // Runs before PageTest's own tear-down closes the context.
    [TearDown]
    public async Task SaveArtifactsOnFailureAsync()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        await FailureArtifacts.StopTracingAsync(Context, Page, failed);
    }
}
