namespace Playground.Tests.Week1_Basics;

// LESSON 6: Auto-waiting, the biggest habit to unlearn
// Selenium:  Delete WebDriverWait + ExpectedConditions, and every Thread.Sleep.
//            Before it clicks, Playwright waits until the element is visible, stable, enabled
//            and not covered by something else.
// Docs:      https://playwright.dev/dotnet/docs/actionability
// Recall:    Name the checks that ClickAsync() makes before it clicks.
// Try:       Lower the timeout in the first test to 200 ms and read the error's call log.
public class L06_AutoWaiting : DemoAppTest
{
    [Fact]
    public async Task Click_waits_until_the_button_is_enabled()
    {
        await Page.GotoAsync("/dynamic.html");

        // The button is disabled for the first second.
        await Page.GetByRole(AriaRole.Button, new() { Name = "Enabled later" }).ClickAsync(new() { Timeout = 5_000 });

        await Expect(Page.GetByTestId("slow-status")).ToHaveTextAsync("clicked");
    }

    [Fact]
    public async Task Assertions_wait_for_the_result()
    {
        await Page.GotoAsync("/dynamic.html");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Load data" }).ClickAsync();

        // Passes about one second later, as soon as the text changes.
        await Expect(Page.GetByTestId("result")).ToHaveTextAsync("Data loaded");
    }

    [Fact]
    public async Task Waiting_for_something_to_disappear()
    {
        await Page.GotoAsync("/dynamic.html");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Show toast" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Alert)).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Alert)).ToBeHiddenAsync();
    }

    [Fact]
    public async Task Explicit_waits_exist_but_are_rarely_needed()
    {
        await Page.GotoAsync("/dynamic.html");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Show toast" }).ClickAsync();

        await Page.GetByRole(AriaRole.Alert).WaitForAsync(new() { State = WaitForSelectorState.Detached });
        await Page.WaitForFunctionAsync("() => !document.querySelector('#slow').disabled");
        // Avoid Page.WaitForTimeoutAsync(). It is Thread.Sleep with a new name.
    }
}
