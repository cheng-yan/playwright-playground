namespace Playground.Tests.Week3_NetworkAndAuth;

// LESSON 15: Mocking the network
// Selenium:  Needs a proxy or the DevTools protocol. Here it is built in.
// Docs:      https://playwright.dev/dotnet/docs/mock
//            https://playwright.dev/dotnet/docs/network#handle-requests
// Recall:    What do Fulfill, Continue, Abort, Fetch and Fallback each do?
// Try:       Delay the response by two seconds and test a loading state.
public class L15_RouteMocking : DemoAppTest
{
    private ILocator Todos => Page.GetByRole(AriaRole.List, new() { Name = "Todos" }).GetByRole(AriaRole.Listitem);

    [Fact]
    public async Task Fulfill_returns_a_fake_response()
    {
        // Add the route BEFORE the page makes the request.
        await Page.RouteAsync("**/api/todos", route => route.FulfillAsync(new()
        {
            Json = new[] { new { id = 1, title = "Mocked todo", done = false } },
        }));

        await Page.GotoAsync("/todos.html");

        await Expect(Todos).ToContainTextAsync(["Mocked todo"]);
    }

    [Fact]
    public async Task Fulfill_can_read_from_a_file()
    {
        await Page.RouteAsync("**/api/todos", route => route.FulfillAsync(new()
        {
            ContentType = "application/json",
            Path = Path.Combine(AppContext.BaseDirectory, "TestData", "todos.json"),
        }));

        await Page.GotoAsync("/todos.html");

        await Expect(Todos).ToContainTextAsync(["Mocked from a file"]);
    }

    [Theory]
    [InlineData(500)]
    [InlineData(503)]
    public async Task Test_error_states_that_are_hard_to_cause(int status)
    {
        await Page.RouteAsync("**/api/todos", route => route.FulfillAsync(new() { Status = status }));

        await Page.GotoAsync("/todos.html");

        await Expect(Page.GetByRole(AriaRole.Alert)).ToHaveTextAsync("Could not load todos");
    }

    [Fact]
    public async Task Abort_simulates_a_network_failure()
    {
        await Page.RouteAsync("**/api/todos", route => route.AbortAsync());

        await Page.GotoAsync("/todos.html");

        await Expect(Page.GetByRole(AriaRole.Alert)).ToHaveTextAsync("Could not load todos");
    }

    [Fact]
    public async Task Fetch_then_change_the_real_response()
    {
        await Page.RouteAsync("**/api/todos", async route =>
        {
            var real = await route.FetchAsync();
            await route.FulfillAsync(new() { Response = real, Json = new[] { new { id = 99, title = "Patched", done = true } } });
        });

        await Page.GotoAsync("/todos.html");

        await Expect(Todos).ToContainTextAsync(["Patched"]);
    }

    [Fact]
    public async Task Continue_can_change_the_request()
    {
        await Page.RouteAsync("**/api/todos", route => route.ContinueAsync(new()
        {
            Headers = new Dictionary<string, string>(route.Request.Headers) { ["x-test"] = "playground" },
        }));

        var request = await Page.RunAndWaitForRequestFinishedAsync(
            () => Page.GotoAsync("/todos.html"),
            new() { Predicate = r => r.Url.EndsWith("/api/todos") });

        Assert.Equal(200, (await request.ResponseAsync())!.Status);
    }
}
