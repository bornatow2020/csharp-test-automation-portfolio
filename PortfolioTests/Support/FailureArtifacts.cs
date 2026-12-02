using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace PortfolioTests.Support;

/// <summary>
/// Playwright tracing for UI tests. A trace is recorded for every test; for a
/// failed test it is kept together with a screenshot and both are attached to the
/// test result, for a passed test it is discarded.
/// </summary>
public static class FailureArtifacts
{
    public static TracingStartOptions TracingOptions(string title) => new()
    {
        Title = title,
        Screenshots = true,
        Snapshots = true,
        Sources = true,
    };

    public static async Task StopTracingAsync(IBrowserContext context, IPage page, bool failed)
    {
        if (!failed)
        {
            await context.Tracing.StopAsync();
            return;
        }

        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "playwright-artifacts");
        Directory.CreateDirectory(directory);
        var baseName = SafeFileName(TestContext.CurrentContext.Test.Name);

        var screenshot = Path.Combine(directory, baseName + ".png");
        await page.ScreenshotAsync(new() { Path = screenshot, FullPage = true });
        var trace = Path.Combine(directory, baseName + ".zip");
        await context.Tracing.StopAsync(new() { Path = trace });

        TestContext.AddTestAttachment(screenshot, "Screenshot at the time of the failure");
        TestContext.AddTestAttachment(trace, "Playwright trace");
    }

    private static string SafeFileName(string testName)
    {
        var name = Regex.Replace(testName, "[^A-Za-z0-9_-]+", "_").Trim('_');
        return name.Length <= 100 ? name : name[..100];
    }
}
