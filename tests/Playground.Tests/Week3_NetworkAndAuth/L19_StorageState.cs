namespace Playground.Tests.Week3_NetworkAndAuth;

// LESSON 19: Log in once, reuse the session
// Selenium:  Like saving and re-adding cookies by hand, but it includes localStorage
//            and takes one line.
// Docs:      https://playwright.dev/dotnet/docs/auth
// Recall:    What does StorageState leave out? (Hint: one kind of storage is per tab.)
// Try:       Save the state to a file with Path = ... and load it with StorageStatePath.
public class L19_StorageState(L19_StorageState.LoggedInState login)
    : DemoAppTest, IClassFixture<L19_StorageState.LoggedInState>
{
    // Every test in this class starts already logged in.
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = TestApp.BaseUrl,
        StorageState = login.Json,
    };

    [Fact]
    public async Task Starts_logged_in()
    {
        await Page.GotoAsync("/account.html");

        await Expect(Page.GetByTestId("welcome")).ToHaveTextAsync("Welcome, demo");
    }

    [Fact]
    public async Task State_also_includes_local_storage()
    {
        await Page.GotoAsync("/account.html");
        await Page.GetByLabel("Theme").SelectOptionAsync("dark");

        var copy = await NewContext(new() { BaseURL = TestApp.BaseUrl, StorageState = await Context.StorageStateAsync() });
        var page = await copy.NewPageAsync();
        await page.GotoAsync("/account.html");

        await Expect(page.GetByLabel("Theme")).ToHaveValueAsync("dark");
    }

    [Fact]
    public async Task A_clean_context_is_sent_to_the_login_page()
    {
        var anonymous = await NewContext(new() { BaseURL = TestApp.BaseUrl });
        var page = await anonymous.NewPageAsync();

        await page.GotoAsync("/account.html");

        await Expect(page).ToHaveTitleAsync("Login | Playground");
    }

    /// <summary>xUnit creates this once for the whole class. It logs in by API, so no browser opens.</summary>
    public sealed class LoggedInState : IAsyncLifetime
    {
        public string Json { get; private set; } = "";

        public async ValueTask InitializeAsync()
        {
            using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            await using var api = await playwright.APIRequest.NewContextAsync(new() { BaseURL = TestApp.BaseUrl });
            var response = await api.PostAsync("/api/login", new() { DataObject = new { username = "demo", password = "demo123" } });
            Assert.True(response.Ok);
            Json = await api.StorageStateAsync();
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
