using Microsoft.Playwright;

namespace PortfolioTests.Pages;

/// <summary>Page object for the product list shown after a successful login.</summary>
public sealed class InventoryPage
{
    public const string UrlPath = "/inventory.html";

    public InventoryPage(IPage page)
    {
        Title = page.Locator(".title");
        Items = page.Locator(".inventory_item");
    }

    public ILocator Title { get; }

    public ILocator Items { get; }
}
