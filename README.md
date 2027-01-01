# Playwright for .NET playground

28 short, runnable lessons, in reading order. xUnit v3, Microsoft Edge, .NET 10, Playwright 1.66.

Each lesson file starts with the same five lines: what it covers, what it replaces in Selenium, the official docs, a question to answer from memory, and a small change to try.

## Start

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), Microsoft Edge and, for the Playwright command line, [PowerShell 7](https://learn.microsoft.com/powershell/scripting/install/installing-powershell) (`pwsh`).

```
dotnet build
pwsh tests/Playground.Tests/bin/Debug/net10.0/playwright.ps1 install ffmpeg
dotnet test
```

- Tests use the Edge that is already on your machine. `ffmpeg` is only for the video lesson.
- No Edge? Run the same script with `install msedge`.

Run one lesson, or one week:

```
dotnet test --filter "FullyQualifiedName~L03"
dotnet test --filter "FullyQualifiedName~Week1"
```

Most lessons use a small local site in `src/DemoApp`, which the tests start for you. Lessons 1 and 21 use [saucedemo.com](https://www.saucedemo.com). To skip those: `--filter "Site!=saucedemo"`.

## Reading order

All paths are under `tests/Playground.Tests`.

**Week 1: basics** (`Week1_Basics`)

- [ ] L01 First test
- [ ] L02 Browser, context, page
- [ ] L03 Locators
- [ ] L04 Filtering and lists, strict mode
- [ ] L05 Form actions
- [ ] L06 Auto-waiting
- [ ] L07 Assertions
- [ ] L08 Aria snapshots

**Week 2: page interactions** (`Week2_PageInteractions`)

- [ ] L09 Frames
- [ ] L10 Tabs and popups
- [ ] L11 Dialogs
- [ ] L12 Uploads and downloads
- [ ] L13 Mouse, keyboard, shadow DOM
- [ ] L14 JavaScript, console, storage

**Week 3: network and auth** (`Week3_NetworkAndAuth`)

- [ ] L15 Mocking with `RouteAsync`
- [ ] L16 Waiting for requests and responses
- [ ] L17 API tests
- [ ] L18 API and UI together
- [ ] L19 Log in once with `StorageState`
- [ ] L20 HAR files and WebSockets

**Week 4: framework** (`Week4_Framework`)

- [ ] `Support/PlaygroundTest.cs`, `Support/TestApp.cs` and `.runsettings`: how the setup works
- [ ] L21 Page objects (with the `Pages` folder)
- [ ] L22 xUnit fixtures and test data
- [ ] L23 Parallel tests
- [ ] L24 Traces, screenshots, video
- [ ] L25 Emulation
- [ ] L26 Clock
- [ ] L27 Accessibility
- [ ] L28 Debugging and codegen

**Week 5: CI** (files in the repo root)

- [ ] `.github/workflows/playwright.yml`: run on GitHub, split into shards, upload traces ([docs](https://playwright.dev/dotnet/docs/ci))
- [ ] `Dockerfile`: the same tests in a container ([docs](https://playwright.dev/dotnet/docs/docker))

## Debug a test

Watch it in a real window:

```
# PowerShell
$env:HEADED=1; dotnet test --filter "FullyQualifiedName~L05"
# bash or zsh
HEADED=1 dotnet test --filter "FullyQualifiedName~L05"
```

Set `PWDEBUG=1` in the same way to step through with the Inspector.

The other tools are in one script. In PowerShell:

```
$pw = "tests/Playground.Tests/bin/Debug/net10.0/playwright.ps1"
pwsh $pw codegen --channel msedge --test-id-attribute data-test https://www.saucedemo.com
pwsh $pw show-trace artifacts/traces/<file>.zip
```

A failed test leaves its trace in `artifacts/traces`.

## Selenium habits to drop

- `FindElement` → `GetByRole`, `GetByLabel`, `GetByTestId`. Nothing is searched until you act.
- `WebDriverWait`, `Thread.Sleep` → nothing. Actions and `Expect` wait.
- `Assert.Equal(x, element.Text)` → `await Expect(locator).ToHaveTextAsync(x)`
- `Clear()` + `SendKeys()` → `FillAsync()`
- `SelectElement` → `SelectOptionAsync()`
- `SwitchTo().Frame()` → `FrameLocator()`
- `SwitchTo().Window()` → `RunAndWaitForPopupAsync()`
- `SwitchTo().Alert()` → the `Page.Dialog` event, added before the click
- `Actions` → `HoverAsync()`, `DragToAsync()`, `Page.Keyboard`
- `ExecuteScript` → `EvaluateAsync<T>()`
- `StaleElementReferenceException` → gone

## Good to know

- **xUnit v2:** use the package `Microsoft.Playwright.Xunit` and the namespace `Microsoft.Playwright.Xunit`. In v2, `InitializeAsync` and `DisposeAsync` return `Task`, and `TestContext` does not exist.
- **Retries:** Playwright for .NET has none of its own, unlike the Node.js version. See [the docs](https://playwright.dev/dotnet/docs/test-runners#retrying-failed-tests) for the options.
- **Not in .NET:** `ToHaveScreenshot`, UI Mode, the HTML reporter, `--shard` and `playwright.config`. Tutorials for the Node.js version often use them.
