namespace Playground.Tests.Week2_PageInteractions;

// LESSON 11: alert, confirm, prompt
// Selenium:  SwitchTo().Alert() comes AFTER the click. Here you add a handler BEFORE the click.
//            With no handler, Playwright dismisses the dialog for you.
// Docs:      https://playwright.dev/dotnet/docs/dialogs
// Recall:    What happens if your handler neither accepts nor dismisses?
// Try:       Dismiss the prompt and check what the page prints.
public class L11_Dialogs : DemoAppTest
{
    private ILocator Status => Page.GetByRole(AriaRole.Status);

    [Fact]
    public async Task Accept_a_confirm_and_check_its_message()
    {
        await Page.GotoAsync("/windows.html");
        string? message = null;
        Page.Dialog += async (_, dialog) =>
        {
            message = dialog.Message;
            await dialog.AcceptAsync();
        };

        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirm" }).ClickAsync();

        await Expect(Status).ToHaveTextAsync("deleted");
        Assert.Equal("Delete it?", message);
    }

    [Fact]
    public async Task Answer_a_prompt()
    {
        await Page.GotoAsync("/windows.html");
        Page.Dialog += async (_, dialog) => await dialog.AcceptAsync("Ada");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Prompt" }).ClickAsync();

        await Expect(Status).ToHaveTextAsync("name: Ada");
    }

    [Fact]
    public async Task Without_a_handler_dialogs_are_dismissed()
    {
        await Page.GotoAsync("/windows.html");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirm" }).ClickAsync();

        await Expect(Status).ToHaveTextAsync("kept");
    }

    [Fact]
    public async Task An_html_dialog_is_ordinary_dom()
    {
        await Page.GotoAsync("/windows.html");
        await Page.GetByRole(AriaRole.Button, new() { Name = "HTML dialog" }).ClickAsync();
        var dialog = Page.GetByRole(AriaRole.Dialog, new() { Name = "Settings" });

        await dialog.GetByRole(AriaRole.Button, new() { Name = "Close" }).ClickAsync();

        await Expect(dialog).ToBeHiddenAsync();
    }
}
