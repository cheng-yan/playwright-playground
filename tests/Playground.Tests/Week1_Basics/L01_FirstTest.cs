using System.Text.RegularExpressions;

namespace Playground.Tests.Week1_Basics;

// LESSON 1: The smallest useful test
// Selenium:  No driver, no driver.Quit(), no WebDriverWait. PageTest creates and closes everything.
// Docs:      https://playwright.dev/dotnet/docs/writing-tests
// Recall:    Which three things does PageTest give you as properties?
// Try:       Log in as "locked_out_user" and assert the error message.
public class L01_FirstTest : PageTest
{
    [Fact]
    [Trait("Site", "saucedemo")]
    public async Task Standard_user_can_log_in()
    {
        await Page.GotoAsync("https://www.saucedemo.com");

        await Page.GetByPlaceholder("Username").FillAsync("standard_user");
        await Page.GetByPlaceholder("Password").FillAsync("secret_sauce");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();

        // Expect(...) retries until it passes or times out. Every call needs await.
        await Expect(Page).ToHaveURLAsync(new Regex("inventory"));
        await Expect(Page.GetByText("Products")).ToBeVisibleAsync();
    }
}
