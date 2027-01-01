namespace Playground.Tests.Pages;

public class CartPage(IPage page)
{
    public ILocator ItemNames { get; } = page.GetByTestId("inventory-item-name");
    public ILocator ConfirmationHeader { get; } = page.GetByTestId("complete-header");

    public async Task CheckoutAsync(string firstName, string lastName, string postcode)
    {
        await page.GetByTestId("checkout").ClickAsync();
        await page.GetByTestId("firstName").FillAsync(firstName);
        await page.GetByTestId("lastName").FillAsync(lastName);
        await page.GetByTestId("postalCode").FillAsync(postcode);
        await page.GetByTestId("continue").ClickAsync();
        await page.GetByTestId("finish").ClickAsync();
    }
}
