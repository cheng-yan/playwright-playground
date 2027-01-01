namespace Playground.Tests.Support;

/// <summary>
/// Shared base class: records a trace for every test and keeps it only when the test fails.
/// PageTest already gives each test a new BrowserContext and Page.
/// </summary>
public abstract class PlaygroundTest : PageTest
{
    public static string ArtifactsDir { get; } = FindArtifactsDir();

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        await Context.Tracing.StartAsync(new()
        {
            Title = TestContext.Current.Test?.TestDisplayName,
            Screenshots = true,
            Snapshots = true,
            Sources = true,
        });
    }

    public override async ValueTask DisposeAsync()
    {
        var failed = TestContext.Current.TestState?.Result == TestResult.Failed;
        await Context.Tracing.StopAsync(new() { Path = failed ? TracePath() : null });
        await base.DisposeAsync();
    }

    private string TracePath()
    {
        // The unique ID keeps the rows of a [Theory] from overwriting each other.
        var id = TestContext.Current.Test!.UniqueID[..8];
        return Path.Combine(ArtifactsDir, "traces", $"{GetType().Name}.{TestContext.Current.TestMethod!.MethodName}.{id}.zip");
    }

    private static string FindArtifactsDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "PlaywrightPlayground.slnx"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? AppContext.BaseDirectory, "artifacts");
    }
}

/// <summary>Tests against the local demo site. Offline and repeatable.</summary>
public abstract class DemoAppTest : PlaygroundTest
{
    // With a BaseURL, tests can write GotoAsync("/forms.html").
    public override BrowserNewContextOptions ContextOptions() => new() { BaseURL = TestApp.BaseUrl };
}

/// <summary>Tests against the public site https://www.saucedemo.com. Needs internet.</summary>
[Trait("Site", "saucedemo")]
public abstract class SauceDemoTest : PlaygroundTest
{
    public override BrowserNewContextOptions ContextOptions() => new() { BaseURL = "https://www.saucedemo.com" };
}
