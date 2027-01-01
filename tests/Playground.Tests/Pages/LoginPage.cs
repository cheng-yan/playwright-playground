namespace Playground.Tests.Pages;

// A page object holds locators and user actions. Locators are lazy, so they can be created
// before the page has loaded. There is no PageFactory and no [FindsBy].
public class LoginPage(IPage page)
{
    public ILocator Error { get; } = page.GetByTestId("error");

    public Task GotoAsync() => page.GotoAsync("/");

    public async Task LoginAsync(string username, string password)
    {
        await page.GetByPlaceholder("Username").FillAsync(username);
        await page.GetByPlaceholder("Password").FillAsync(password);
        await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
    }
}
