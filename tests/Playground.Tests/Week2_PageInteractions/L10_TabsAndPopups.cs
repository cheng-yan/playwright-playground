namespace Playground.Tests.Week2_PageInteractions;

// LESSON 10: New tabs and popup windows
// Selenium:  No WindowHandles and no SwitchTo().Window(). Each tab is its own IPage object,
//            and you can use all of them at the same time.
// Docs:      https://playwright.dev/dotnet/docs/pages
// Recall:    Why does the click go INSIDE RunAndWaitForPopupAsync?
// Try:       Close the popup and assert that Context.Pages has one page left.
public class L10_TabsAndPopups : DemoAppTest
{
    [Fact]
    public async Task Catch_the_tab_that_a_link_opens()
    {
        await Page.GotoAsync("/windows.html");

        // Start listening first, then click. Otherwise the popup could open before you listen.
        var products = await Page.RunAndWaitForPopupAsync(() =>
            Page.GetByRole(AriaRole.Link, new() { Name = "Open products in new tab" }).ClickAsync());

        await Expect(products).ToHaveTitleAsync("Products | Playground");
        await Expect(Page).ToHaveTitleAsync("Windows and dialogs | Playground"); // Still usable.
    }

    [Fact]
    public async Task Open_a_second_tab_yourself()
    {
        await Page.GotoAsync("/");
        var second = await Context.NewPageAsync();
        await second.GotoAsync("/forms.html");

        Assert.Equal(2, Context.Pages.Count);
    }
}
