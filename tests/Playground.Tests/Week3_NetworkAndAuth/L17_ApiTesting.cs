using System.Text.Json;

namespace Playground.Tests.Week3_NetworkAndAuth;

// LESSON 17: API tests without a browser
// Selenium:  Replaces RestSharp or HttpClient in many suites.
// Docs:      https://playwright.dev/dotnet/docs/api-testing
// Recall:    What is the difference between DataObject, Data and Form?
// Try:       Add a test for GET /api/todos/{id} with an ID that does not exist.
public class L17_ApiTesting : PlaywrightTest // No browser and no page, so it is fast.
{
    private IAPIRequestContext _api = null!;

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        _api = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = TestApp.BaseUrl,
            ExtraHTTPHeaders = new Dictionary<string, string> { ["Accept"] = "application/json" },
        });
    }

    public override async ValueTask DisposeAsync()
    {
        await _api.DisposeAsync();
        await base.DisposeAsync();
    }

    [Fact]
    public async Task Create_read_and_delete()
    {
        var created = await _api.PostAsync("/api/todos", new() { DataObject = new { title = "From the API" } });
        Assert.Equal(201, created.Status);
        // Web options match "title" in the JSON to Title in C#.
        var todo = await created.JsonAsync<Todo>(JsonSerializerOptions.Web);

        var read = await _api.GetAsync($"/api/todos/{todo!.Id}");
        await Expect(read).ToBeOKAsync();
        Assert.Equal("From the API", (await read.JsonAsync<Todo>(JsonSerializerOptions.Web))!.Title);

        var deleted = await _api.DeleteAsync($"/api/todos/{todo.Id}");
        Assert.Equal(204, deleted.Status);
    }

    [Fact]
    public async Task Error_statuses_do_not_throw()
    {
        var response = await _api.PostAsync("/api/todos", new() { DataObject = new { title = "" } });

        Assert.Equal(400, response.Status);
        await Expect(response).Not.ToBeOKAsync();
        Assert.Equal("Title is required", (await response.JsonAsync())?.GetProperty("error").GetString());
    }

    private record Todo(int Id, string Title, bool Done);
}
