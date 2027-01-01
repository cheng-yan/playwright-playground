using System.Text.RegularExpressions;

namespace Playground.Tests.Week1_Basics;

// LESSON 7: Expect (retries) or Assert (checks once)
// Selenium:  Assert.Equal("x", element.Text) reads the page once, which makes tests flaky.
//            Use Expect for anything on the page. Keep xUnit's Assert for plain C# values.
// Docs:      https://playwright.dev/dotnet/docs/test-assertions
// Recall:    Why is Assert.True(await locator.IsVisibleAsync()) a bad idea?
// Try:       Remove one await, rebuild, and see what the compiler says.
public class L07_Assertions : DemoAppTest
{
    [Fact]
    public async Task The_common_assertions()
    {
        await Page.GotoAsync("/forms.html");
        var name = Page.GetByLabel("Full name");
        await name.FillAsync("Ada");

        await Expect(Page).ToHaveTitleAsync(new Regex("^Forms"));
        await Expect(Page).ToHaveURLAsync(new Regex(@"/forms\.html$"));
        await Expect(name).ToHaveValueAsync("Ada");
        await Expect(name).ToHaveAttributeAsync("name", "name");
        await Expect(Page.GetByLabel("Free")).ToBeCheckedAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Submit" })).ToBeEnabledAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Submit" })).ToBeInViewportAsync();
    }

    [Fact]
    public async Task Negate_with_Not_and_change_the_timeout()
    {
        await Page.GotoAsync("/dynamic.html");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Load data" }).ClickAsync();
        var result = Page.GetByTestId("result");

        await Expect(result).Not.ToBeEmptyAsync();
        await Expect(result, "data should load within 3 seconds").ToHaveTextAsync("Data loaded", new() { Timeout = 3_000 });
    }

    [Fact]
    public async Task Retry_a_whole_block_with_ToPassAsync()
    {
        // For conditions that no single assertion covers, such as polling an API.
        var attempts = 0;

        await Expect(async () =>
        {
            attempts++;
            var response = await Page.APIRequest.GetAsync("/api/todos");
            await Expect(response).ToBeOKAsync();
            Assert.True(attempts >= 3, "pretend the backend needs three tries");
        }).ToPassAsync(new() { Timeout = 10_000 });

        Assert.Equal(3, attempts);
    }
}
