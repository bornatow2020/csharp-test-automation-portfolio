using Microsoft.Playwright;

namespace PortfolioTests.Pages;

/// <summary>
/// Page object for the shopping cart and the cart actions shared with the products page.
/// Product rows share the same markup on the products page and on the cart page,
/// so the add and remove actions work on both.
/// </summary>
public sealed class CartPage
{
    public const string UrlPath = "/cart.html";
    public const string CheckoutUrlPath = "/checkout-step-one.html";

    private readonly IPage _page;

    public CartPage(IPage page)
    {
        _page = page;
        CartLink = page.Locator("[data-test='shopping-cart-link']");
        Badge = page.Locator("[data-test='shopping-cart-badge']");
        Rows = page.Locator("[data-test='inventory-item']");
        ContinueButton = page.GetByRole(AriaRole.Button, new() { Name = "Continue Shopping", Exact = true });
        CheckoutButton = page.GetByRole(AriaRole.Button, new() { Name = "Checkout", Exact = true });
        CheckoutTitle = page.Locator("[data-test='title']");
    }

    public ILocator CartLink { get; }

    public ILocator Badge { get; }

    public ILocator Rows { get; }

    public ILocator ContinueButton { get; }

    public ILocator CheckoutButton { get; }

    public ILocator CheckoutTitle { get; }

    /// <summary>Row of one product, found by its exact name.</summary>
    public ILocator Row(string product)
    {
        var name = _page.Locator("[data-test='inventory-item-name']")
            .GetByText(product, new() { Exact = true });
        return Rows.Filter(new() { Has = name });
    }

    public ILocator PriceOf(string product) => Row(product).Locator("[data-test='inventory-item-price']");

    public ILocator QuantityOf(string product) => Row(product).Locator("[data-test='item-quantity']");

    public Task AddProductAsync(string product) =>
        Row(product).GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();

    public Task RemoveProductAsync(string product) =>
        Row(product).GetByRole(AriaRole.Button, new() { Name = "Remove" }).ClickAsync();

    /// <summary>Opens the cart and waits for it, so the next action does not race the navigation.</summary>
    public async Task OpenAsync()
    {
        await CartLink.ClickAsync();
        await _page.WaitForURLAsync(Urls.EndingWith(UrlPath));
    }

    public Task ContinueShoppingAsync() => ContinueButton.ClickAsync();

    public Task CheckoutAsync() => CheckoutButton.ClickAsync();
}
