namespace Playground.Tests.Week1_Basics;

// LESSON 4: Narrowing down and working with lists
// Selenium:  Replaces FindElements + LINQ, and long XPath such as //li[.//h2='Mouse']//button.
// Docs:      https://playwright.dev/dotnet/docs/locators#filtering-locators
// Recall:    What happens when ClickAsync() matches two elements?
// Try:       Find the out-of-stock product with HasText and assert its button is disabled.
public class L04_FilteringAndLists : DemoAppTest
{
    private ILocator Products => Page.GetByTestId("product");

    [Fact]
    public async Task Filter_a_list_then_act_inside_the_match()
    {
        await Page.GotoAsync("/products.html");

        await Products
            .Filter(new() { Has = Page.GetByRole(AriaRole.Heading, new() { Name = "Mouse" }) })
            .GetByRole(AriaRole.Button, new() { Name = "Add to cart" })
            .ClickAsync();

        await Expect(Page.GetByTestId("cart-count")).ToHaveTextAsync("1");
    }

    [Fact]
    public async Task Filter_by_text_absence_and_visibility()
    {
        await Page.GotoAsync("/products.html");

        await Expect(Products).ToHaveCountAsync(4); // Includes the hidden one.
        await Expect(Products.Filter(new() { Visible = true })).ToHaveCountAsync(3);
        await Expect(Products.Visible.Filter(new() { HasNotText = "Out of stock" })).ToHaveCountAsync(2);
    }

    [Fact]
    public async Task Check_a_whole_list_in_one_assertion()
    {
        await Page.GotoAsync("/products.html");

        await Expect(Products.Visible.GetByRole(AriaRole.Heading))
            .ToHaveTextAsync(["Keyboard", "Mouse", "Monitor"]);
    }

    [Fact]
    public async Task And_Or_First_Nth()
    {
        await Page.GotoAsync("/products.html");

        var buttons = Page.GetByRole(AriaRole.Button);
        await Expect(buttons.And(Page.Locator(":disabled"))).ToHaveCountAsync(1);
        await Expect(buttons.First.Or(Page.GetByText("Loading")).First).ToBeVisibleAsync();
        await Expect(Products.Nth(1)).ToContainTextAsync("Mouse"); // Index starts at 0.
    }

    [Fact]
    public async Task Strict_mode_refuses_to_guess()
    {
        await Page.GotoAsync("/products.html");

        // FindElement would silently click the first match. Playwright throws instead.
        var error = await Assert.ThrowsAnyAsync<PlaywrightException>(() =>
            Page.GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync());

        Assert.Contains("strict mode violation", error.Message);
    }
}
