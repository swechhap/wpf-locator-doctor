using System.Globalization;
using System.Text;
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
/// Element locator report for a live scan: for each element its AutomationId and name, and ready-to-use locator code.
/// </summary>
public static class LocatorReport
{
    /// <summary>File name the command line writes this report to.</summary>
    public const string DefaultFileName = "locators.md";

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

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

    /// <summary>Markdown: a short summary, then one table per screen with each element's AutomationId, name and FlaUI locator code.</summary>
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
        sb.AppendLine("The FlaUI locator starts from the screen's window (`window`). Use the Strength column to pick: high is best, low breaks easily.");
        sb.AppendLine();

        foreach (var group in entries.GroupBy(e => e.Screen, StringComparer.Ordinal))
        {
            sb.AppendLine(Inv, $"## Screen: {Cell(group.Key)}");
            sb.AppendLine();
            sb.AppendLine("| Element | AutomationId | Name | Control | Strength | Note | FlaUI locator |");
            sb.AppendLine("|---|---|---|---|---|---|---|");
            foreach (var e in group)
            {
                var best = e.Options[0];
                var row = $"| {Cell(e.Element)} | {Cell(e.AutomationId ?? "-")} | {Cell(e.Name ?? "-")} | {Cell(e.ControlType)} | {best.Strength} | {Note(e)} | `{Cell(best.FlaUi)}` |";
                sb.AppendLine(row);
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    private static string Note(LocatorEntry e) =>
        e.AutomationId is null ? "Add an AutomationId"
        : IdHeuristics.LooksGenerated(e.AutomationId) ? "Generated-looking ID, may change"
        : "";

    /// <summary>Makes text safe inside one table cell or code span: no line breaks, escaped pipes, no backticks.</summary>
    private static string Cell(string text) =>
        text.ReplaceLineEndings(" ").Replace("`", "'", StringComparison.Ordinal).Replace("|", "\\|", StringComparison.Ordinal);
}
