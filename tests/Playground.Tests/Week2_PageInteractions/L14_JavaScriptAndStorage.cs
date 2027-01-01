namespace Playground.Tests.Week2_PageInteractions;

// LESSON 14: Running JavaScript, console errors, browser storage
// Selenium:  ExecuteScript becomes EvaluateAsync<T>, with typed results. Console messages are
//            plain events, with no logging preferences to set.
// Docs:      https://playwright.dev/dotnet/docs/evaluating
// Recall:    How does AddInitScriptAsync differ from EvaluateAsync?
// Try:       Make a test that fails if the page logs any console error.
public class L14_JavaScriptAndStorage : DemoAppTest
{
    [Fact]
    public async Task Evaluate_returns_typed_values()
    {
        await Page.GotoAsync("/products.html");

        var sum = await Page.EvaluateAsync<int>("([a, b]) => a + b", new[] { 2, 3 });
        var tag = await Page.GetByTestId("cart-count").EvaluateAsync<string>("element => element.tagName");

        Assert.Equal(5, sum);
        Assert.Equal("SPAN", tag);
    }

    [Fact]
    public async Task Init_scripts_run_before_the_page_scripts()
    {
        await Page.AddInitScriptAsync("window.featureFlag = 'on'");
        await Page.GotoAsync("/");

        Assert.Equal("on", await Page.EvaluateAsync<string>("() => window.featureFlag"));
    }

    [Fact]
    public async Task Listen_to_the_console_and_to_page_errors()
    {
        await Page.GotoAsync("/");

        var message = await Page.RunAndWaitForConsoleMessageAsync(() => Page.EvaluateAsync("() => console.error('oops')"));

        Assert.Equal("error", message.Type);
        Assert.Equal("oops", message.Text);
        Assert.Empty(await Page.PageErrorsAsync()); // Uncaught exceptions on the page.
    }

    [Fact]
    public async Task Read_and_write_local_storage()
    {
        await Page.GotoAsync("/");
        await Page.LocalStorage.SetItemAsync("theme", "dark");

        Assert.Equal("dark", await Page.LocalStorage.GetItemAsync("theme"));
    }
}
