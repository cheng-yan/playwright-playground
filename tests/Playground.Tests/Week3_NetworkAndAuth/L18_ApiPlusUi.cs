namespace Playground.Tests.Week3_NetworkAndAuth;

// LESSON 18: Set up with the API, check in the UI (and the other way round)
// Selenium:  Same idea as calling the backend in [SetUp], but here the request shares the
//            browser's cookies, so there is no token to copy across.
// Docs:      https://playwright.dev/dotnet/docs/api-testing#prepare-server-state-via-api-calls
// Recall:    Page.APIRequest or Playwright.APIRequest: which one shares cookies with the page?
// Try:       Create a todo in the UI, then check it through the API.
public class L18_ApiPlusUi : DemoAppTest
{
    [Fact]
    public async Task Create_by_api_then_delete_in_the_ui()
    {
        // A unique title keeps this test safe next to others that use the same server.
        var title = $"Todo {Guid.NewGuid():N}";
        var created = await Page.APIRequest.PostAsync("/api/todos", new() { DataObject = new { title } });
        var id = (await created.JsonAsync())?.GetProperty("id").GetInt32();

        await Page.GotoAsync("/todos.html");
        var item = Page.GetByRole(AriaRole.Listitem).Filter(new() { HasText = title });
        await item.GetByRole(AriaRole.Button, new() { Name = "Delete" }).ClickAsync();
        await Expect(item).ToHaveCountAsync(0);

        var read = await Page.APIRequest.GetAsync($"/api/todos/{id}");
        Assert.Equal(404, read.Status);
    }

    [Fact]
    public async Task An_api_login_also_logs_in_the_page()
    {
        await Page.APIRequest.PostAsync("/api/login", new() { DataObject = new { username = "demo", password = "demo123" } });

        await Page.GotoAsync("/account.html");

        await Expect(Page.GetByTestId("welcome")).ToHaveTextAsync("Welcome, demo");
    }
}
