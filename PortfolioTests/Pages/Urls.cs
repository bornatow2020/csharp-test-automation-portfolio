using System.Text.RegularExpressions;

namespace PortfolioTests.Pages;

public static class Urls
{
    /// <summary>Matches a URL that ends with the given path, e.g. "/inventory.html".</summary>
    public static Regex EndingWith(string path) => new(Regex.Escape(path) + "$");
}
