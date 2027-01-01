namespace Playground.Tests.Week3_NetworkAndAuth;

// LESSON 20: Record and replay traffic, mock WebSockets
// Selenium:  No built-in equivalent.
// Docs:      https://playwright.dev/dotnet/docs/mock#mocking-with-har-files
//            https://playwright.dev/dotnet/docs/mock#mock-websockets
// Recall:    When would you choose a HAR file over hand-written RouteAsync mocks?
// Try:       Open the recorded .har file and change a title before the replay.
public class L20_HarAndWebSockets : DemoAppTest
{
    [Fact]
    public async Task Record_a_har_then_replay_it()
    {
        var har = Path.Combine(Path.GetTempPath(), $"todos-{Guid.NewGuid():N}.har");
        var title = $"Recorded {Guid.NewGuid():N}";
        var item = Page.GetByText(title);

        try
        {
            // 1. Record the real API while this todo exists.
            var created = await Page.APIRequest.PostAsync("/api/todos", new() { DataObject = new { title } });
            var id = (await created.JsonAsync())?.GetProperty("id").GetInt32();
            await Context.Tracing.StartHarAsync(har, new() { UrlFilter = "**/api/todos" });
            await Page.GotoAsync("/todos.html");
            await Expect(item).ToBeVisibleAsync();
            await Context.Tracing.StopHarAsync();

            // 2. Delete it on the server. The replay still shows it.
            await Page.APIRequest.DeleteAsync($"/api/todos/{id}");
            await Page.RouteFromHARAsync(har, new() { Url = "**/api/todos" });
            await Page.ReloadAsync();
            await Expect(item).ToBeVisibleAsync();
        }
        finally
        {
            File.Delete(har);
        }
    }

    [Fact]
    public async Task Mock_a_websocket_server()
    {
        await Page.RouteWebSocketAsync("**/ws", socket =>
            socket.OnMessage(frame => socket.Send($"bot says: {frame.Text}")));
        await Page.GotoAsync("/live.html");

        await Page.GetByLabel("Message", new() { Exact = true }).FillAsync("hi");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

        // The real server would echo plain "hi".
        await Expect(Page.GetByRole(AriaRole.List, new() { Name = "Messages" })).ToHaveTextAsync("bot says: hi");
    }
}
