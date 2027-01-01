namespace Playground.Tests.Week2_PageInteractions;

// LESSON 12: Files in and out
// Selenium:  SendKeys(path) becomes SetInputFilesAsync(). For downloads there is no browser
//            profile setup and no polling of a folder: you get an IDownload object.
// Docs:      https://playwright.dev/dotnet/docs/input#upload-files
//            https://playwright.dev/dotnet/docs/downloads
// Recall:    When do you need RunAndWaitForFileChooserAsync?
// Try:       Upload two files at once, then clear the selection with an empty array.
public class L12_UploadsAndDownloads : DemoAppTest
{
    private ILocator SelectedFiles => Page.GetByRole(AriaRole.List, new() { Name = "Selected files" });

    [Fact]
    public async Task Upload_a_file_from_disk()
    {
        await Page.GotoAsync("/files.html");

        await Page.GetByLabel("Choose files").SetInputFilesAsync(Path.Combine(AppContext.BaseDirectory, "TestData", "hello.txt"));

        await Expect(SelectedFiles).ToHaveTextAsync("hello.txt");
    }

    [Fact]
    public async Task Upload_a_file_that_exists_only_in_memory()
    {
        await Page.GotoAsync("/files.html");

        await Page.GetByLabel("Choose files").SetInputFilesAsync(new FilePayload
        {
            Name = "generated.csv",
            MimeType = "text/csv",
            Buffer = "id\n1"u8.ToArray(),
        });

        await Expect(SelectedFiles).ToHaveTextAsync("generated.csv");
    }

    [Fact]
    public async Task Upload_through_a_file_chooser()
    {
        await Page.GotoAsync("/files.html");

        // For a custom button, when you cannot reach the <input type=file> yourself.
        var chooser = await Page.RunAndWaitForFileChooserAsync(() =>
            Page.GetByRole(AriaRole.Button, new() { Name = "Browse" }).ClickAsync());
        await chooser.SetFilesAsync(Path.Combine(AppContext.BaseDirectory, "TestData", "hello.txt"));

        await Expect(SelectedFiles).ToHaveTextAsync("hello.txt");
    }

    [Fact]
    public async Task Drop_a_file_on_a_dropzone()
    {
        await Page.GotoAsync("/files.html");

        await Page.GetByTestId("dropzone").DropAsync(new()
        {
            Files = [new() { Name = "dropped.txt", MimeType = "text/plain", Buffer = "hi"u8.ToArray() }],
        });

        await Expect(SelectedFiles).ToHaveTextAsync("dropped.txt");
    }

    [Fact]
    public async Task Download_a_file_and_read_it()
    {
        await Page.GotoAsync("/files.html");

        var download = await Page.RunAndWaitForDownloadAsync(() =>
            Page.GetByRole(AriaRole.Link, new() { Name = "Download report" }).ClickAsync());

        Assert.Equal("report.csv", download.SuggestedFilename);
        // PathAsync waits for the end of the download. The temp file goes away with the context;
        // use SaveAsAsync to keep a copy.
        var text = await File.ReadAllTextAsync(await download.PathAsync(), TestContext.Current.CancellationToken);
        Assert.Contains("1,Playwright", text);
    }
}
