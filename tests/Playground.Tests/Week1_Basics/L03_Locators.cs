namespace Playground.Tests.Week1_Basics;

// LESSON 3: Finding elements
// Selenium:  FindElement searches NOW and returns one fixed element, which can go stale.
//            A locator is only a description. Playwright searches again on every action,
//            so there is no StaleElementReferenceException.
// Docs:      https://playwright.dev/dotnet/docs/locators
// Recall:    List the GetBy... methods. Which one should be your first choice?
// Try:       Replace the CSS locator in the last test with a better one.
public class L03_Locators : DemoAppTest
{
    [Fact]
    public async Task User_facing_locators_come_first()
    {
        await Page.GotoAsync("/forms.html");

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Forms" })).ToBeVisibleAsync();
        await Expect(Page.GetByLabel("Full name")).ToBeEditableAsync();
        await Expect(Page.GetByPlaceholder("you@example.com")).ToBeEmptyAsync();
        await Expect(Page.GetByText("I accept the terms")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Alt_text_title_and_test_id()
    {
        await Page.GotoAsync("/products.html");

        await Expect(Page.GetByAltText("Company logo")).ToBeVisibleAsync();
        await Expect(Page.GetByTitle("Our logo")).ToBeVisibleAsync();
        // Uses the data-test attribute. See TestIdAttribute in .runsettings.
        await Expect(Page.GetByTestId("cart-count")).ToHaveTextAsync("0");
    }

    [Fact]
    public async Task Names_match_part_of_the_text_unless_exact()
    {
        await Page.GotoAsync("/forms.html");

        // "name" matches "Full name": case-insensitive substring.
        await Expect(Page.GetByLabel("name")).ToHaveCountAsync(1);
        await Expect(Page.GetByLabel("name", new() { Exact = true })).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Css_and_xpath_still_work_as_a_last_resort()
    {
        await Page.GotoAsync("/forms.html");

        await Expect(Page.Locator("input[name=email]")).ToBeVisibleAsync();
        await Expect(Page.Locator("//button[text()='Submit']")).ToBeVisibleAsync();
    }
}
