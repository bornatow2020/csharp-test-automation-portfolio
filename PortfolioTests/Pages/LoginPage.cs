using Microsoft.Playwright;

namespace PortfolioTests.Pages;

/// <summary>Page object for the saucedemo.com login page.</summary>
public sealed class LoginPage
{
    private readonly IPage _page;
    private readonly string _baseUrl;

    public LoginPage(IPage page, string baseUrl)
    {
        _page = page;
        _baseUrl = baseUrl;
        UsernameInput = page.Locator("#user-name");
        PasswordInput = page.Locator("#password");
        LoginButton = page.Locator("#login-button");
        ErrorMessage = page.Locator("[data-test='error']");
    }

    public ILocator UsernameInput { get; }

    public ILocator PasswordInput { get; }

    public ILocator LoginButton { get; }

    public ILocator ErrorMessage { get; }

    public async Task OpenAsync() => await _page.GotoAsync(_baseUrl);

    public async Task LoginAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}
