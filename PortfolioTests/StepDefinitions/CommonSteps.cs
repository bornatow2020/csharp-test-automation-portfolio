using Microsoft.Playwright;
using PortfolioTests.Pages;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace PortfolioTests.StepDefinitions;

/// <summary>
/// Steps used by more than one feature. Reqnroll bindings are global, so every
/// step text may exist only once in the project.
/// </summary>
[Binding]
public sealed class CommonSteps(IPage page)
{
    [Given("the user is logged in as {string}")]
    public async Task GivenTheUserIsLoggedInAs(string username)
    {
        var loginPage = new LoginPage(page, TestSettings.UiBaseUrl);
        await loginPage.OpenAsync();
        await loginPage.LoginAsync(username, TestSettings.DemoPassword);
        // Wait for the products page, so that the next click is not lost in the navigation.
        await ExpectProductsPageAsync();
    }

    [Then("the products page is shown")]
    public Task ThenTheProductsPageIsShown() => ExpectProductsPageAsync();

    private async Task ExpectProductsPageAsync()
    {
        await Expect(page).ToHaveURLAsync(Urls.EndingWith(InventoryPage.UrlPath));
        await Expect(new InventoryPage(page).Title).ToHaveTextAsync("Products");
    }
}
