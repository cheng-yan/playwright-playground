namespace Playground.Tests.Week1_Basics;

// LESSON 2: Playwright -> Browser -> BrowserContext -> Page
// Selenium:  One WebDriver is roughly one browser plus one profile. Here the browser is shared,
//            and each test gets a cheap, clean context (like a new incognito window).
// Docs:      https://playwright.dev/dotnet/docs/browser-contexts
// Recall:    Which level owns cookies: Browser, Context or Page?
// Try:       Open two pages in ONE context and prove that they share the cookie.
public class L02_BrowserContextPage : DemoAppTest
{
    [Fact]
    public async Task Base_class_has_already_created_everything()
    {
        Assert.Same(Browser, Context.Browser);
        Assert.Same(Context, Page.Context);

        await Page.GotoAsync("/");
        await Expect(Page).ToHaveTitleAsync("Home | Playground");
    }

    [Fact]
    public async Task Contexts_do_not_share_cookies()
    {
        // NewContext() on the base class also closes the context for you after the test.
        var alice = await NewContext(ContextOptions());
        var bob = await NewContext(ContextOptions());

        await alice.AddCookiesAsync([new() { Name = "user", Value = "alice", Url = TestApp.BaseUrl }]);

        Assert.Single(await alice.CookiesAsync());
        Assert.Empty(await bob.CookiesAsync());
    }

    [Fact]
    public async Task The_same_thing_without_a_base_class()
    {
        // Useful for scripts, and to see what PageTest hides. Compare with new EdgeDriver().
        using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Channel = "msedge" });
        await using var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        await page.GotoAsync(TestApp.BaseUrl);

        Assert.Equal("Home | Playground", await page.TitleAsync());
    }
}
