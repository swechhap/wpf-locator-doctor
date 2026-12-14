# Sample reports

Real output from scanning the included practice app ([samples/PracticeApp](../../samples/PracticeApp)), so you can see
what you get before you install anything. Nothing here was edited by hand, except that local folder paths were made relative.

## Source scan (`scan-source`, any operating system)

Reads the project's XAML and C# files.

| File | What it is |
|---|---|
| [testability-report.md](source/testability-report.md) | The report for people: grade, what each check found, and every problem with its file, line and fix. |
| [testability-report.json](source/testability-report.json) | The same data for tools. Pass it as `--baseline` next time to check that no IDs disappeared. |

## Live scan (`scan-live`, Windows)

Reads the running app through Windows UI Automation, the same way test tools see it. This scan of the practice app's main
window was made by GitHub Actions on a Windows machine (the `live-scan` job in [ci.yml](../../.github/workflows/ci.yml)).

| File | What it is |
|---|---|
| [testability-report.md](live/testability-report.md) | The report for people, as seen by test tools. Fixes are worded as requests to the developers. |
| [testability-report.json](live/testability-report.json) | The same data for tools. |
| [locators.md](live/locators.md) | Every element with its AutomationId, name and best locator as FlaUI and Appium code, then the backup locators. |
| [locators.json](live/locators.json) | Every element with all its ranked locators, as fields and as code. Use it to generate page objects. |
| [locators.csv](live/locators.csv) | One row per locator, for spreadsheets. Filter on `Rank` = 1 for the best locator of each element. |

The two scans give different scores for the same app. The source scan sees every screen, including ones nobody opened.
The live scan sees only the open window, but includes what the source can't show, such as the window's own buttons and
every cell of a data grid.

## Make them again

From the repository root:

```bash
dotnet run --project src/WpfLocatorDoctor.Cli -f net10.0 -- scan-source samples/PracticeApp --out docs/sample-report/source
```

For the live files, download the `live-report` artifact from the latest CI run on `master`, or build the practice app on Windows:

```bash
dotnet build samples/PracticeApp
```

Then scan it while it runs:

```bash
dotnet run --project src/WpfLocatorDoctor.Cli -f net10.0-windows -- scan-live --exe samples/PracticeApp/bin/Debug/net10.0-windows/PracticeApp.exe --source samples/PracticeApp --out docs/sample-report/live
```
