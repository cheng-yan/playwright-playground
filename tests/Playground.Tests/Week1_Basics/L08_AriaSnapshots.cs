namespace Playground.Tests.Week1_Basics;

// LESSON 8: Check the structure of a page in one assertion
// Selenium:  No equivalent. Replaces a long run of separate element checks.
// Docs:      https://playwright.dev/dotnet/docs/aria-snapshots
// Recall:    Does a snapshot have to list every child element?
// Try:       Print AriaSnapshotAsync() for /forms.html and turn part of it into a test.
public class L08_AriaSnapshots : DemoAppTest
{
    [Fact]
    public async Task Match_part_of_the_accessibility_tree()
    {
        await Page.GotoAsync("/products.html");

        await Expect(Page.GetByRole(AriaRole.List, new() { Name = "Products" })).ToMatchAriaSnapshotAsync("""
            - list "Products":
              - listitem:
                - heading "Keyboard" [level=2]
                - paragraph: $80
                - button "Add to cart"
              - listitem:
                - heading /Mou.*/
            """);
    }

    [Fact]
    public async Task Print_a_snapshot_to_get_started()
    {
        await Page.GotoAsync("/products.html");

        var snapshot = await Page.AriaSnapshotAsync();
        TestContext.Current.TestOutputHelper!.WriteLine(snapshot);

        Assert.Contains("heading \"Products\"", snapshot);
    }
}
