using Microsoft.Playwright;
using PortfolioTests.Pages;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace PortfolioTests.StepDefinitions;

/// <summary>Steps for Features/Login.feature. "the products page is shown" is in CommonSteps.</summary>
[Binding]
public sealed class LoginSteps(IPage page)
{
    private readonly LoginPage _loginPage = new(page, TestSettings.UiBaseUrl);

    [Given("the login page is open")]
    public Task GivenTheLoginPageIsOpen() => _loginPage.OpenAsync();

    [When("the user logs in as {string}")]
    public Task WhenTheUserLogsInAs(string username) =>
        _loginPage.LoginAsync(username, TestSettings.DemoPassword);

    [When("the user logs in as {string} with password {string}")]
    public Task WhenTheUserLogsInWithPassword(string username, string password) =>
        _loginPage.LoginAsync(username, password);

    [Then("the error message contains {string}")]
    public Task ThenTheErrorMessageContains(string error) =>
        Expect(_loginPage.ErrorMessage).ToContainTextAsync(error);
}
