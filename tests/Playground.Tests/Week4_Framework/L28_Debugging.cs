namespace Playground.Tests.Week4_Framework;

// LESSON 28: Debugging and codegen (mostly commands; see "Debug a test" in the README)
//            Inspector   PWDEBUG=1, or the PauseAsync() line below
//            Codegen     pwsh playwright.ps1 codegen --channel msedge <url>
//            API log     DEBUG=pw:api
// Selenium:  Codegen is like Selenium IDE, but the locators it writes are worth keeping.
// Docs:      https://playwright.dev/dotnet/docs/debug
//            https://playwright.dev/dotnet/docs/codegen
// Recall:    What does PWDEBUG=1 change besides opening the Inspector?
// Try:       Remove the Skip below and step through this test.
public class L28_Debugging : DemoAppTest
{
    [Fact(Skip = "Opens the Inspector and waits for you. Remove Skip and run headed.")]
    public async Task Pause_and_look_around()
    {
        await Page.GotoAsync("/products.html");

        await Page.PauseAsync(); // Use "Pick locator" here.

        await Page.GetByTestId("product").First.GetByRole(AriaRole.Button).ClickAsync();
    }

    [Fact]
    public async Task Handle_a_popup_that_appears_at_random()
    {
        // For cookie banners and surveys: this runs only if the element gets in the way.
        await Page.AddLocatorHandlerAsync(Page.GetByRole(AriaRole.Dialog, new() { Name = "Settings" }), async dialog =>
            await dialog.GetByRole(AriaRole.Button, new() { Name = "Close" }).ClickAsync());
        await Page.GotoAsync("/windows.html");
        await Page.GetByRole(AriaRole.Button, new() { Name = "HTML dialog" }).ClickAsync();

        // The open dialog blocks this click, so the handler closes it first.
        await Page.GetByRole(AriaRole.Button, new() { Name = "Alert" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("alert closed");
    }
}
