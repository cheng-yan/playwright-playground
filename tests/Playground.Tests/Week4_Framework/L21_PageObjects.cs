using Playground.Tests.Pages;

namespace Playground.Tests.Week4_Framework;

// LESSON 21: Page Object Model on a real site (see the Pages folder)
// Selenium:  Same pattern, less code: no waits and no PageFactory. Pages expose ILocator,
//            so the test can use Expect and keep its retries.
// Docs:      https://playwright.dev/dotnet/docs/pom
// Recall:    Why should a page object return ILocator rather than string or bool?
// Try:       Add a "remove from cart" action and a test for it.
public class L21_PageObjects : SauceDemoTest
{
    [Fact]
    public async Task Buy_a_product()
    {
        var inventory = await LoginAsync("standard_user");
        var cart = new CartPage(Page);

        await inventory.AddToCartAsync("Sauce Labs Backpack");
        await inventory.OpenCartAsync();
        await Expect(cart.ItemNames).ToHaveTextAsync(["Sauce Labs Backpack"]);
        await cart.CheckoutAsync("Ada", "Lovelace", "6000");

        await Expect(cart.ConfirmationHeader).ToHaveTextAsync("Thank you for your order!");
    }

    [Fact]
    public async Task Sort_by_price()
    {
        var inventory = await LoginAsync("standard_user");

        await inventory.SortByAsync("Price (low to high)");

        await Expect(inventory.Prices.First).ToHaveTextAsync("$7.99");
    }

    private async Task<InventoryPage> LoginAsync(string user)
    {
        var login = new LoginPage(Page);
        await login.GotoAsync();
        await login.LoginAsync(user, "secret_sauce");

        var inventory = new InventoryPage(Page);
        await Expect(inventory.Title).ToHaveTextAsync("Products");
        return inventory;
    }
}
