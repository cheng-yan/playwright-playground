namespace Playground.Tests.Week2_PageInteractions;

// LESSON 9: iframes
// Selenium:  No SwitchTo().Frame() and no forgetting SwitchTo().DefaultContent().
//            The frame is just one more step in the locator.
// Docs:      https://playwright.dev/dotnet/docs/frames
// Recall:    Which method goes from an iframe element's locator to its content?
// Try:       Assert that "Card number" cannot be found from Page directly.
public class L09_Frames : DemoAppTest
{
    [Fact]
    public async Task Work_inside_a_frame_and_outside_it()
    {
        await Page.GotoAsync("/frames.html");
        var payment = Page.FrameLocator("iframe[title=Payment]");

        await payment.GetByLabel("Card number").FillAsync("4111 1111 1111 1111");
        await payment.GetByRole(AriaRole.Button, new() { Name = "Pay" }).ClickAsync();

        await Expect(payment.GetByRole(AriaRole.Status)).ToHaveTextAsync("Paid");
        await Expect(Page.GetByTestId("outside")).ToBeVisibleAsync(); // No switching back.
    }

    [Fact]
    public async Task Nested_frames_are_chained()
    {
        await Page.GotoAsync("/frames.html");

        // ContentFrame does the same as FrameLocator, starting from any locator.
        var terms = Page.GetByTitle("Payment").ContentFrame.GetByTitle("Terms").ContentFrame;
        await terms.GetByRole(AriaRole.Button, new() { Name = "Agree" }).ClickAsync();

        await Expect(terms.GetByRole(AriaRole.Button)).ToHaveTextAsync("Agreed");
    }
}
