using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using WpfLocatorDoctor.Core.Live;
using WpfLocatorDoctor.Core.Rules;

namespace WpfLocatorDoctor.Core.Reporting;

/// <summary>One element of a live screen, with the locators a UI test can use to find it, best first.</summary>
public sealed record LocatorEntry(
    string Screen,
    string Element,
    string ControlType,
    string? AutomationId,
    string? Name,
    IReadOnlyList<LocatorOption> Options);

/// <summary>
/// Element locator report for a live scan: for each element its AutomationId and name, and ready-to-use locator code
/// for FlaUI and Appium. Written as Markdown for people, and as JSON and CSV for test frameworks and spreadsheets.
/// </summary>
public static class LocatorReport
{
    /// <summary>File name the command line writes the Markdown report to.</summary>
    public const string DefaultFileName = "locators.md";

    /// <summary>File name the command line writes the JSON export to.</summary>
    public const string JsonFileName = "locators.json";

    /// <summary>File name the command line writes the CSV export to.</summary>
    public const string CsvFileName = "locators.csv";

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Entries for one window: every element that has an AutomationId or a name, and every interactive control.
    /// Parts inside self-contained controls (for example a slider thumb) are left out, as in the testability scan.
    /// </summary>
    public static List<LocatorEntry> ForWindow(string screen, ILiveNode window)
    {
        ArgumentNullException.ThrowIfNull(window);
        var entries = new List<LocatorEntry>();
        foreach (var located in LiveTree.Descendants(window, window))
        {
            var node = located.Node;
            if (ControlCatalog.LiveSkippedTypes.Contains(node.ControlType)) continue;
            if (located.Ancestors.Any(a => ControlCatalog.LiveLeafTypes.Contains(a.ControlType))) continue;
            if (!IsListed(node)) continue;

            var options = LocatorAdvisor.Recommend(located);
            if (options.Count == 0) continue;
            entries.Add(new LocatorEntry(
                screen,
                LiveTree.Describe(node),
                node.ControlType,
                LiveTreeWalker.NullIfEmpty(node.AutomationId),
                LiveTreeWalker.NullIfEmpty(node.Name),
                options));
        }
        return entries;
    }

    private static bool IsListed(ILiveNode node) =>
        LiveTreeWalker.NullIfEmpty(node.AutomationId) is not null ||
        LiveTreeWalker.NullIfEmpty(node.Name) is not null ||
        LiveTreeWalker.IsInteractive(node.ControlType, LiveTreeWalker.NullIfEmpty(node.ClassName), node.IsKeyboardFocusable, node.Patterns);

    /// <summary>
    /// Markdown: a short summary, then per screen a table with each element's best locator (FlaUI and Appium),
    /// followed by the backup locators for elements that have more than one.
    /// </summary>
    public static string Render(IReadOnlyList<LocatorEntry> entries, string target)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var sb = new StringBuilder();
        sb.AppendLine("# Element locators");
        sb.AppendLine();
        sb.AppendLine(Inv, $"Target: {Cell(target)}");
        sb.AppendLine();

        if (entries.Count == 0)
        {
            sb.AppendLine("No elements with an AutomationId, a name or an interactive control were found on the open screens.");
            return sb.ToString();
        }

        var withId = entries.Count(e => e.AutomationId is not null);
        sb.AppendLine(Inv, $"{entries.Count} elements: {withId} have an AutomationId, {entries.Count - withId} need one for a stable locator.");
        sb.AppendLine();
        sb.AppendLine("FlaUI locators start from the screen's window (`window`); Appium locators from the session (`driver`, Windows / NovaWindows driver). " +
                      "Use the Strength column to pick: high is best, low breaks easily. Every locator listed finds exactly one element on its window.");
        sb.AppendLine();
        sb.AppendLine(Inv, $"The same data is in `{JsonFileName}` (for generating page objects) and `{CsvFileName}` (for spreadsheets).");
        sb.AppendLine();

        foreach (var group in entries.GroupBy(e => e.Screen, StringComparer.Ordinal))
        {
            sb.AppendLine(Inv, $"## Screen: {Cell(group.Key)}");
            sb.AppendLine();
            sb.AppendLine("| Element | AutomationId | Name | Control | Strength | Note | FlaUI locator | Appium locator |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|");
            foreach (var e in group)
            {
                var best = e.Options[0];
                sb.AppendLine(Inv, $"| {Cell(e.Element)} | {Cell(e.AutomationId ?? "-")} | {Cell(e.Name ?? "-")} | {Cell(e.ControlType)} | {best.Strength} | {Note(e)} | `{Cell(best.FlaUi)}` | `{Cell(best.Appium)}` |");
            }
            sb.AppendLine();

            var withBackups = group.Where(e => e.Options.Count > 1).ToList();
            if (withBackups.Count == 0) continue;

            sb.AppendLine("### Backup locators");
            sb.AppendLine();
            sb.AppendLine("Other locators that also find exactly one element, for when the first one stops working.");
            sb.AppendLine();
            foreach (var e in withBackups)
            {
                sb.AppendLine(Inv, $"**{Cell(e.Element)}**");
                sb.AppendLine();
                sb.AppendLine("| Rank | Strength | Locator | Why | FlaUI | Appium |");
                sb.AppendLine("|---|---|---|---|---|---|");
                foreach (var o in e.Options)
                    sb.AppendLine(Inv, $"| {o.Rank} | {o.Strength} | {Cell(o.Locator.Describe())} | {Cell(o.Reason)} | `{Cell(o.FlaUi)}` | `{Cell(o.Appium)}` |");
                sb.AppendLine();
            }
        }
        return sb.ToString();
    }

    /// <summary>
    /// JSON for tools: every element with all its ranked locators, each as structured fields (to build your own
    /// locator from) and as ready-to-use FlaUI and Appium code.
    /// </summary>
    public static string RenderJson(IReadOnlyList<LocatorEntry> entries, string target, DateTimeOffset generatedAt)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var withId = entries.Count(e => e.AutomationId is not null);
        var doc = new JsonDoc(
            "wpf-locator-doctor",
            target,
            generatedAt,
            entries.Count,
            withId,
            entries.Select(e => new JsonEntry(
                e.Screen,
                e.Element,
                e.ControlType,
                e.AutomationId,
                e.Name,
                NullIfEmpty(Note(e)),
                e.Options.Select(o => new JsonLocator(
                    o.Rank,
                    o.Strength,
                    Math.Round(o.Confidence, 2),
                    o.Locator.Describe(),
                    o.Reason,
                    new JsonQuery(o.Locator.AutomationId, o.Locator.Name, o.Locator.ControlType, o.Locator.ClassName, o.Locator.Within, o.Locator.Index, o.Locator.Window),
                    o.FlaUi,
                    o.Appium)).ToList())).ToList());
        return JsonSerializer.Serialize(doc, JsonOptions);
    }

    /// <summary>The CSV header row, in column order.</summary>
    public static readonly IReadOnlyList<string> CsvColumns =
        ["Screen", "Element", "ControlType", "AutomationId", "Name", "Note", "Rank", "Strength", "Confidence", "Locator", "FlaUI", "Appium"];

    /// <summary>
    /// CSV for spreadsheets: one row per locator, so each element has one row per option. Filter on Rank = 1 for
    /// just the best locator of each element. Fields are quoted as RFC 4180 describes.
    /// </summary>
    public static string RenderCsv(IReadOnlyList<LocatorEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var sb = new StringBuilder();
        sb.Append(string.Join(",", CsvColumns)).Append("\r\n");
        foreach (var e in entries)
        {
            var note = Note(e);
            foreach (var o in e.Options)
            {
                string[] fields =
                [
                    e.Screen, e.Element, e.ControlType, e.AutomationId ?? "", e.Name ?? "", note,
                    o.Rank.ToString(Inv), o.Strength, o.Confidence.ToString("0.00", Inv), o.Locator.Describe(), o.FlaUi, o.Appium,
                ];
                sb.Append(string.Join(",", fields.Select(Csv))).Append("\r\n");
            }
        }
        return sb.ToString();
    }

    private static string Csv(string field)
    {
        // A leading = + - @ makes spreadsheets treat the cell as a formula; a quote in front keeps it as text.
        if (field.Length > 0 && field[0] is '=' or '+' or '-' or '@') field = "'" + field;
        return field.IndexOfAny([',', '"', '\r', '\n']) >= 0
            ? "\"" + field.Replace("\"", "\"\"", StringComparison.Ordinal) + "\""
            : field;
    }

    private static string Note(LocatorEntry e) =>
        e.AutomationId is null ? "Add an AutomationId"
        : IdHeuristics.LooksGenerated(e.AutomationId) ? "Generated-looking ID, may change"
        : e.Options[0].Locator.AutomationId is null ? "ID is used more than once, give it a unique one"
        : "";

    private static string? NullIfEmpty(string s) => s.Length == 0 ? null : s;

    /// <summary>Makes text safe inside one table cell or code span: no line breaks, escaped pipes, no backticks.</summary>
    private static string Cell(string text) =>
        text.ReplaceLineEndings(" ").Replace("`", "'", StringComparison.Ordinal).Replace("|", "\\|", StringComparison.Ordinal);

    private sealed record JsonDoc(string Tool, string Target, DateTimeOffset GeneratedAt, int ElementCount, int WithAutomationId, IReadOnlyList<JsonEntry> Elements);

    private sealed record JsonEntry(string Screen, string Element, string ControlType, string? AutomationId, string? Name, string? Note, IReadOnlyList<JsonLocator> Locators);

    private sealed record JsonLocator(int Rank, string Strength, double Confidence, string Description, string Reason, JsonQuery Query, string FlaUi, string Appium);

    private sealed record JsonQuery(string? AutomationId, string? Name, string? ControlType, string? ClassName, string? Within, int? Index, string? Window);
}
