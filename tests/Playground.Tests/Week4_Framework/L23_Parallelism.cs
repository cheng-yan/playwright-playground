namespace Playground.Tests.Week4_Framework;

// LESSON 23: Parallel tests
//            Different classes run at the same time. Tests in one class run one by one.
//            Classes with the same [Collection] name do not overlap.
//            The thread count is MaxParallelThreads in .runsettings.
// Selenium:  No ThreadLocal<IWebDriver>. Each test has its own context already.
// Docs:      https://playwright.dev/dotnet/docs/test-runners#running-tests-in-parallel
//            https://xunit.net/docs/running-tests-in-parallel
// Recall:    What is the unit of parallelism in xUnit: assembly, class or test?
// Try:       Time the whole suite with MaxParallelThreads = 1, then with 4.
[Collection("Shared account")]
public class L23_Parallelism_A : DemoAppTest
{
    [Fact]
    public Task Has_the_account_to_itself() => SharedAccount.UseAsync(Page);
}

[Collection("Shared account")] // Same name as above, so these two classes never overlap.
public class L23_Parallelism_B : DemoAppTest
{
    [Fact]
    public Task Has_the_account_to_itself() => SharedAccount.UseAsync(Page);
}

internal static class SharedAccount
{
    private static int _users;

    public static async Task UseAsync(IPage page)
    {
        Assert.Equal(1, Interlocked.Increment(ref _users));
        await page.GotoAsync("/");
        Interlocked.Decrement(ref _users);
    }
}
