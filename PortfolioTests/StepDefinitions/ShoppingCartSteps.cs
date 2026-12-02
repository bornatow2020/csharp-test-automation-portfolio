using System.Globalization;
using Microsoft.Playwright;
using PortfolioTests.Pages;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace PortfolioTests.StepDefinitions;

/// <summary>Steps for Features/ShoppingCart.feature.</summary>
[Binding]
public sealed class ShoppingCartSteps(IPage page)
{
    private readonly IPage _page = page;
    private readonly CartPage _cart = new(page);

    // A Cucumber {string} never contains a quote, so the one- and two-product
    // steps cannot match each other's text.
    [Given("the user has added {string} to the cart")]
    [When("the user adds {string} to the cart")]
    public Task AddProduct(string product) => _cart.AddProductAsync(product);

    [Given("the user has added {string} and {string} to the cart")]
    public async Task AddTwoProducts(string first, string second)
    {
        await _cart.AddProductAsync(first);
        await _cart.AddProductAsync(second);
    }

    [When("the user removes {string} from the cart")]
    public Task RemoveProduct(string product) => _cart.RemoveProductAsync(product);

    [Given("the user opens the cart")]
    [When("the user opens the cart")]
    public Task OpenCart() => _cart.OpenAsync();

    [When("the user continues shopping")]
    public Task ContinueShopping() => _cart.ContinueShoppingAsync();

    [When("the user proceeds to checkout")]
    public Task ProceedToCheckout() => _cart.CheckoutAsync();

    [Then("the cart count shows {int}")]
    public Task CartCountShows(int count) =>
        Expect(_cart.Badge).ToHaveTextAsync(count.ToString(CultureInfo.InvariantCulture));

    [Then("the cart count is not shown")]
    public Task CartCountIsNotShown() => Expect(_cart.Badge).ToHaveCountAsync(0);

    [Then("the cart contains {string} with price {string} and quantity {int}")]
    public async Task CartContainsProduct(string product, string price, int quantity)
    {
        await Expect(_cart.Row(product)).ToHaveCountAsync(1);
        await Expect(_cart.PriceOf(product)).ToHaveTextAsync(price);
        await Expect(_cart.QuantityOf(product)).ToHaveTextAsync(quantity.ToString(CultureInfo.InvariantCulture));
    }

    [Then("the cart contains only {string}")]
    public async Task CartContainsOnly(string product)
    {
        await Expect(_cart.Rows).ToHaveCountAsync(1);
        await Expect(_cart.Row(product)).ToHaveCountAsync(1);
    }

    [Then("the checkout information page is shown")]
    public async Task CheckoutInformationPageIsShown()
    {
        await Expect(_page).ToHaveURLAsync(Urls.EndingWith(CartPage.CheckoutUrlPath));
        await Expect(_cart.CheckoutTitle).ToHaveTextAsync("Checkout: Your Information");
    }
}
