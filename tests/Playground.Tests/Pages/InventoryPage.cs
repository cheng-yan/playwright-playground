namespace Playground.Tests.Pages;

public class InventoryPage(IPage page)
{
    public ILocator Title { get; } = page.GetByTestId("title");
    public ILocator Prices { get; } = page.GetByTestId("inventory-item-price");

    public ILocator Product(string name) =>
        page.GetByTestId("inventory-item").Filter(new() { HasText = name });

    public Task AddToCartAsync(string name) =>
        Product(name).GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();

    public Task SortByAsync(string label) =>
        page.GetByTestId("product-sort-container").SelectOptionAsync(new SelectOptionValue { Label = label });

    public Task OpenCartAsync() => page.GetByTestId("shopping-cart-link").ClickAsync();
}
