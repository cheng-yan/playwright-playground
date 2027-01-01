namespace Playground.Tests.Week4_Framework;

// LESSON 25: Devices, locale, location, dark mode, offline
// Selenium:  Replaces EdgeOptions arguments and mobile emulation settings.
// Docs:      https://playwright.dev/dotnet/docs/emulation
// Recall:    Which of these settings can change after the context has been created?
// Try:       Use Playwright.Devices["Pixel 7"] in place of the iPhone.
public class L25_Emulation : DemoAppTest
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = TestApp.BaseUrl,
        Locale = "en-AU",
        TimezoneId = "Australia/Perth",
        ColorScheme = ColorScheme.Dark,
        Geolocation = new() { Latitude = -31.95f, Longitude = 115.86f },
        Permissions = ["geolocation"],
    };

    [Fact]
    public async Task Context_options_change_what_the_page_sees()
    {
        await Page.GotoAsync("/device.html");

        await Expect(Page.GetByTestId("language")).ToHaveTextAsync("en-AU");
        await Expect(Page.GetByTestId("timezone")).ToHaveTextAsync("Australia/Perth");
        await Expect(Page.GetByTestId("scheme")).ToHaveTextAsync("dark");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Find me" }).ClickAsync();
        await Expect(Page.GetByTestId("location")).ToContainTextAsync("-31.95");
    }

    [Fact]
    public async Task Emulate_a_phone()
    {
        // Sets the screen size, touch and user agent. The engine is still Edge, not Safari.
        var options = new BrowserNewContextOptions(Playwright.Devices["iPhone 15"]) { BaseURL = TestApp.BaseUrl };
        var phone = await NewContext(options);
        var page = await phone.NewPageAsync();

        await page.GotoAsync("/device.html");

        await Expect(page.GetByTestId("width")).ToHaveTextAsync("393");
    }

    [Fact]
    public async Task Go_offline()
    {
        await Page.GotoAsync("/device.html");

        await Context.SetOfflineAsync(true);

        await Expect(Page.GetByTestId("online")).ToHaveTextAsync("offline");
    }
}
