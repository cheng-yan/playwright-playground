namespace Playground.Tests.Week4_Framework;

// LESSON 24: Evidence: traces, screenshots, video
//            PlaygroundTest.cs already saves a trace in artifacts/traces when a test fails.
//            Open one by dropping the .zip on https://trace.playwright.dev (it stays in your
//            browser), or run: pwsh playwright.ps1 show-trace <file>
// Selenium:  Replaces ITakesScreenshot in [TearDown]. A trace also has the DOM before and after
//            every action, the network, the console and your source code.
// Docs:      https://playwright.dev/dotnet/docs/trace-viewer
//            https://playwright.dev/dotnet/docs/screenshots
//            https://playwright.dev/dotnet/docs/videos
// Recall:    Why is a trace more useful than a screenshot for a failure in CI?
// Try:       Break an assertion on purpose, run the test, and open the trace.
//
// Note: ToHaveScreenshot (visual comparison) exists only in the Node.js version of Playwright.
public class L24_TracesScreenshotsVideo : DemoAppTest
{
    private static string Output(string file) => Path.Combine(ArtifactsDir, "lesson24", file);

    [Fact]
    public async Task Screenshots_of_a_page_and_of_one_element()
    {
        await Page.GotoAsync("/products.html");

        await Page.ScreenshotAsync(new() { Path = Output("page.png"), FullPage = true });
        await Page.GetByTestId("product").First.ScreenshotAsync(new()
        {
            Path = Output("product.png"),
            Mask = [Page.GetByText("$80")], // Covers values that change.
        });

        Assert.True(File.Exists(Output("page.png")));
        Assert.True(File.Exists(Output("product.png")));
    }

    [Fact]
    public async Task Record_a_video_of_one_context()
    {
        var context = await Browser.NewContextAsync(new() { BaseURL = TestApp.BaseUrl, RecordVideoDir = Output("video") });
        var page = await context.NewPageAsync();
        await page.GotoAsync("/products.html");

        await context.CloseAsync(); // The video is written when the context closes.

        Assert.True(File.Exists(await page.Video!.PathAsync()));
    }

    [Fact]
    public async Task Groups_and_names_make_a_trace_readable()
    {
        await Context.Tracing.GroupAsync("Add a product");
        await Page.GotoAsync("/products.html");
        var button = Page.GetByTestId("product").First.GetByRole(AriaRole.Button).Describe("Keyboard: add to cart");
        await button.ClickAsync();
        await Context.Tracing.GroupEndAsync();

        await Expect(Page.GetByTestId("cart-count")).ToHaveTextAsync("1");
    }
}
