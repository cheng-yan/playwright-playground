namespace Playground.Tests.Week1_Basics;

// LESSON 5: Filling in forms
// Selenium:  Clear() + SendKeys() becomes FillAsync(). SelectElement becomes SelectOptionAsync().
//            Click() on a checkbox becomes CheckAsync(), which is safe to call twice.
// Docs:      https://playwright.dev/dotnet/docs/input
// Recall:    When do you need PressSequentiallyAsync() instead of FillAsync()?
// Try:       Untick the checkbox and assert the result.
public class L05_Actions : DemoAppTest
{
    [Fact]
    public async Task Fill_and_submit_a_form()
    {
        await Page.GotoAsync("/forms.html");

        await Page.GetByLabel("Full name").FillAsync("Ada");
        await Page.GetByLabel("Country").SelectOptionAsync("au");            // By value or label.
        await Page.GetByLabel("Skills").SelectOptionAsync(["C#", "Docker"]); // Multiple select.
        await Page.GetByLabel("Pro").CheckAsync();
        await Page.GetByLabel("I accept the terms").CheckAsync();
        await Page.GetByLabel("Start date").FillAsync("2030-01-16");         // Always yyyy-MM-dd.
        await Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Saved Ada, au, pro, skills: C#+Docker");
    }

    [Fact]
    public async Task Type_key_by_key_only_when_the_page_listens_to_keys()
    {
        await Page.GotoAsync("/forms.html");

        // Fill sets the value in one step, so this page's keydown handler would never run.
        await Page.GetByLabel("Search city").PressSequentiallyAsync("Per");

        await Expect(Page.GetByTestId("suggestion")).ToHaveTextAsync("Did you mean Perth?");
    }

    [Fact]
    public async Task Press_keys_and_shortcuts()
    {
        await Page.GotoAsync("/forms.html");
        var name = Page.GetByLabel("Full name");

        await name.FillAsync("Old");
        await name.PressAsync("ControlOrMeta+A");
        await name.PressAsync("Delete");
        await Expect(name).ToBeEmptyAsync();

        await name.PressAsync("Tab");
        await Expect(Page.GetByLabel("Email")).ToBeFocusedAsync();
    }
}
