namespace PortfolioTests;

/// <summary>
/// Settings shared by all tests. Each value can be overridden with an environment
/// variable, e.g. to point the suite at a local copy of the demo apps.
/// </summary>
public static class TestSettings
{
    /// <summary>Public demo password, shown on the saucedemo.com login page.</summary>
    public const string DemoPassword = "secret_sauce";

    /// <summary>Base URL of the web app under test (Sauce Labs demo shop).</summary>
    public static string UiBaseUrl => Read("UI_BASE_URL", "https://www.saucedemo.com");

    /// <summary>Base URL of the REST API under test (restful-booker).</summary>
    public static string ApiBaseUrl => Read("API_BASE_URL", "https://restful-booker.herokuapp.com");

    // Public demo credentials from the restful-booker documentation.
    public static string BookerUsername => Read("BOOKER_USERNAME", "admin");

    public static string BookerPassword => Read("BOOKER_PASSWORD", "password123");

    /// <summary>
    /// HEADED=1 shows the browser. Playwright's NUnit integration reads the same
    /// variable, so it works for the plain UI tests and the BDD scenarios.
    /// </summary>
    public static bool Headed => Environment.GetEnvironmentVariable("HEADED") == "1";

    private static string Read(string name, string fallback) =>
        Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : fallback;
}
