namespace Playground.Tests.Week3_NetworkAndAuth;

// LESSON 16: Watching requests and responses
// Selenium:  Replaces sleeping after a click "until the AJAX call is done".
// Docs:      https://playwright.dev/dotnet/docs/network#network-events
// Recall:    When is waiting for a response better than asserting on the page?
// Try:       Assert on the JSON that the page sent (request.PostDataJSON()).
public class L16_WaitingForNetwork : DemoAppTest
{
    [Fact]
    public async Task Wait_for_the_response_that_a_click_causes()
    {
        await Page.GotoAsync("/todos.html");
        var title = $"Buy milk {Guid.NewGuid():N}";
        await Page.GetByLabel("New todo").FillAsync(title);

        var response = await Page.RunAndWaitForResponseAsync(
            () => Page.GetByRole(AriaRole.Button, new() { Name = "Add" }).ClickAsync(),
            r => r.Url.EndsWith("/api/todos") && r.Request.Method == "POST");

        Assert.Equal(201, response.Status);
        Assert.Equal(title, (await response.JsonAsync())?.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Collect_every_request()
    {
        var urls = new List<string>();
        Page.Request += (_, request) => urls.Add(new Uri(request.Url).AbsolutePath);

        // NetworkIdle is fine for this demo. In real tests, wait for something the user can see.
        await Page.GotoAsync("/todos.html", new() { WaitUntil = WaitUntilState.NetworkIdle });

        Assert.Contains("/api/todos", urls);
        Assert.Contains("/site.css", urls);
    }
}
