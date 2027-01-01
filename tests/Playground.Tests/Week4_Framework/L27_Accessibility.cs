using Deque.AxeCore.Playwright;

namespace Playground.Tests.Week4_Framework;

// LESSON 27: Accessibility checks with axe
// Selenium:  Same engine as Deque.AxeCore.Selenium.
// Docs:      https://github.com/dequelabs/axe-core-nuget
//            https://playwright.dev/docs/accessibility-testing (Node.js page, same ideas)
// Recall:    Why can a page pass axe and still be hard to use with a screen reader?
// Try:       Remove a <label> in forms.html and read the violation.
public class L27_Accessibility : DemoAppTest
{
    [Theory]
    [InlineData("/forms.html")]
    [InlineData("/login.html")]
    public async Task Page_has_no_automatically_detectable_problems(string path)
    {
        await Page.GotoAsync(path);

        var result = await Page.RunAxe();

        Assert.Empty(result.Violations.Select(v => $"{v.Id}: {v.Help}"));
    }
}
