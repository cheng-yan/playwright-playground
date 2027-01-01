namespace Playground.Tests.Week4_Framework;

// LESSON 26: Controlling time
// Selenium:  No equivalent. Lets you test a 15-minute session timeout in milliseconds.
// Docs:      https://playwright.dev/dotnet/docs/clock
// Recall:    SetFixedTimeAsync or InstallAsync: which one do you need for timers?
// Try:       Assert that the session is still active after 14 minutes.
public class L26_Clock : DemoAppTest
{
    [Fact]
    public async Task Freeze_the_date()
    {
        await Page.Clock.SetFixedTimeAsync(new DateTime(2030, 1, 16, 9, 0, 0, DateTimeKind.Utc));

        await Page.GotoAsync("/clock.html");

        await Expect(Page.GetByTestId("today")).ToHaveTextAsync("2030-01-16T09:00");
    }

    [Fact]
    public async Task Skip_fifteen_minutes()
    {
        await Page.Clock.InstallAsync(); // Before the page sets its timers.
        await Page.GotoAsync("/clock.html");
        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Session active");

        await Page.Clock.FastForwardAsync("15:00");

        await Expect(Page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Session expired");
    }
}
