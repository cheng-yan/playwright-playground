namespace Playground.Tests.Week4_Framework;

// LESSON 22: xUnit for NUnit users
//            [Test]            -> [Fact]
//            [TestCase]        -> [Theory] + [InlineData]
//            [TestCaseSource]  -> [Theory] + [MemberData]
//            [SetUp]           -> constructor, or InitializeAsync for async work
//            [TearDown]        -> Dispose, or DisposeAsync
//            [OneTimeSetUp]    -> IClassFixture<T> (one class), ICollectionFixture<T> (several)
//            [Category]        -> [Trait("Category", "...")]
//            TestContext.Write -> TestContext.Current.TestOutputHelper, or ITestOutputHelper
// Docs:      https://xunit.net/docs/shared-context
//            https://playwright.dev/dotnet/docs/test-runners
// Recall:    Does xUnit create a new class instance for each test? Does NUnit, by default?
// Try:       Add a row to LoginCases for an empty username.
public class L22_XunitFixturesAndData(L22_XunitFixturesAndData.Counter counter, ITestOutputHelper output)
    : DemoAppTest, IClassFixture<L22_XunitFixturesAndData.Counter>
{
    public static TheoryData<string, string, string> LoginCases => new()
    {
        { "demo", "wrong", "Wrong username or password" },
        { "nobody", "demo123", "Wrong username or password" },
    };

    // Runs before each test. Always call the base method, because it creates the Page.
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        await Page.GotoAsync("/login.html");
    }

    [Theory]
    [MemberData(nameof(LoginCases))]
    public async Task Bad_logins_show_an_error(string username, string password, string expected)
    {
        await Page.GetByLabel("Username").FillAsync(username);
        await Page.GetByLabel("Password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Alert)).ToHaveTextAsync(expected);
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public void The_class_fixture_is_created_once()
    {
        output.WriteLine($"Fixture instances: {Counter.Instances}");
        Assert.NotNull(counter);
        Assert.Equal(1, Counter.Instances);
    }

    public sealed class Counter
    {
        public static int Instances;
        public Counter() => Interlocked.Increment(ref Instances);
    }
}
