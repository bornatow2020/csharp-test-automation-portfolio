using PortfolioTests.Pages;

namespace PortfolioTests.Ui;

/// <summary>
/// Login tests for saucedemo.com. The demo users and the password are public:
/// saucedemo.com shows them on its own login page.
/// </summary>
[Category("ui")]
public class LoginTests : UiTestBase
{
    [Test]
    public async Task StandardUserCanLogIn()
    {
        var loginPage = new LoginPage(Page, TestSettings.UiBaseUrl);
        await loginPage.OpenAsync();
        await loginPage.LoginAsync("standard_user", TestSettings.DemoPassword);

        var inventory = new InventoryPage(Page);
        await Expect(Page).ToHaveURLAsync(Urls.EndingWith(InventoryPage.UrlPath));
        await Expect(inventory.Title).ToHaveTextAsync("Products");
        await Expect(inventory.Items.First).ToBeVisibleAsync();
    }

    [TestCase("locked_out_user", TestSettings.DemoPassword, "locked out", TestName = "{m}(locked-out-user)")]
    [TestCase("standard_user", "wrong_password", "do not match", TestName = "{m}(wrong-password)")]
    [TestCase("", TestSettings.DemoPassword, "Username is required", TestName = "{m}(empty-username)")]
    public async Task LoginShowsError(string username, string password, string expectedError)
    {
        var loginPage = new LoginPage(Page, TestSettings.UiBaseUrl);
        await loginPage.OpenAsync();
        await loginPage.LoginAsync(username, password);

        await Expect(loginPage.ErrorMessage).ToContainTextAsync(expectedError);
    }
}
