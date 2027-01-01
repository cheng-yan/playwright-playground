namespace Playground.Tests.Week2_PageInteractions;

// LESSON 13: Hover, drag, click variants, scrolling, shadow DOM
// Selenium:  Mostly replaces the Actions class. No Build().Perform(), no ExecuteScript scrolling
//            and no GetShadowRoot().
// Docs:      https://playwright.dev/dotnet/docs/input
// Recall:    Which locator type does NOT go into shadow DOM: CSS, role or XPath?
// Try:       Redo the drag by hand with Page.Mouse: HoverAsync, DownAsync, HoverAsync, UpAsync.
public class L13_MouseKeyboardAndShadowDom : DemoAppTest
{
    [Fact]
    public async Task Hover_opens_a_menu()
    {
        await Page.GotoAsync("/interactions.html");

        await Page.GetByText("Account menu").HoverAsync();

        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Profile" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Click_variants()
    {
        await Page.GotoAsync("/interactions.html");
        var target = Page.GetByRole(AriaRole.Button, new() { Name = "Click target" });
        var status = Page.GetByRole(AriaRole.Status);

        await target.DblClickAsync();
        await Expect(status).ToHaveTextAsync("double click");

        await target.ClickAsync(new() { Button = MouseButton.Right });
        await Expect(status).ToHaveTextAsync("right click");

        await target.ClickAsync(new() { Modifiers = [KeyboardModifier.Shift] });
        await Expect(status).ToHaveTextAsync("shift click");
    }

    [Fact]
    public async Task Drag_and_drop()
    {
        await Page.GotoAsync("/interactions.html");

        await Page.GetByText("Card", new() { Exact = true }).DragToAsync(Page.GetByTestId("done-column"));

        await Expect(Page.GetByTestId("done-column")).ToContainTextAsync("Card");
    }

    [Fact]
    public async Task Type_with_the_page_keyboard()
    {
        await Page.GotoAsync("/interactions.html");
        var editor = Page.GetByLabel("Editor");

        await editor.ClickAsync();
        await Page.Keyboard.TypeAsync("line 1");
        await Page.Keyboard.PressAsync("Enter");
        await Page.Keyboard.TypeAsync("line 2");

        await Expect(editor).ToHaveValueAsync("line 1\nline 2");
    }

    [Fact]
    public async Task Scrolling_is_automatic()
    {
        await Page.GotoAsync("/interactions.html");
        var button = Page.GetByRole(AriaRole.Button, new() { Name = "Far below" });
        await Expect(button).Not.ToBeInViewportAsync();

        await button.ClickAsync(); // ScrollIntoViewIfNeededAsync() exists, but is rarely needed.

        await Expect(Page.GetByText("Found me")).ToBeInViewportAsync();
    }

    [Fact]
    public async Task Locators_go_through_open_shadow_dom()
    {
        await Page.GotoAsync("/interactions.html");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Follow" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Following" })).ToBeVisibleAsync();
    }
}
