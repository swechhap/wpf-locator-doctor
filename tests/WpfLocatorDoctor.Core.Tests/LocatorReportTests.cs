using WpfLocatorDoctor.Core.Live;
using WpfLocatorDoctor.Core.Reporting;

namespace WpfLocatorDoctor.Core.Tests;

/// <summary>The per-element locator report built from a live tree. No Windows or running app needed.</summary>
public class LocatorReportTests
{
    private sealed class Node(string controlType, string? id = null, string? name = null) : ILiveNode
    {
        public string ControlType { get; } = controlType;
        public string? AutomationId { get; } = id;
        public string? Name { get; } = name;
        public string? ClassName { get; init; }
        public bool IsKeyboardFocusable { get; init; } = true;
        public bool IsOffscreen { get; init; }
        public double Width { get; init; } = 100;
        public double Height { get; init; } = 30;
        public IReadOnlyList<string> Patterns { get; init; } = [];
        public IReadOnlyList<ILiveNode> Children { get; set; } = [];
    }

    private static Node Window(params Node[] children)
    {
        var window = new Node("Window", "OrdersWindow", "Orders");
        window.Children = children;
        return window;
    }

    [Fact]
    public void Report_lists_identified_and_interactive_elements_only()
    {
        var save = new Node("Button", "SaveButton", "Save");
        var label = new Node("Pane");               // no id, no name, not interactive: left out
        var edit = new Node("Edit");                // interactive but has no id: listed, flagged
        var entries = LocatorReport.ForWindow("OrdersWindow", Window(save, label, edit));

        Assert.Equal(2, entries.Count);

        var saveEntry = entries.Single(e => e.AutomationId == "SaveButton");
        Assert.Equal("Save", saveEntry.Name);
        Assert.Equal("window.FindFirstDescendant(cf => cf.ByAutomationId(\"SaveButton\"))", saveEntry.Options[0].FlaUi);

        var editEntry = entries.Single(e => e.ControlType == "Edit");
        Assert.Null(editEntry.AutomationId);
        Assert.Null(editEntry.Name);
        Assert.NotEmpty(editEntry.Options);
        Assert.All(editEntry.Options, option => Assert.False(string.IsNullOrWhiteSpace(option.FlaUi)));
    }

    [Fact]
    public void Render_shows_the_locator_and_marks_elements_without_an_id()
    {
        var entries = LocatorReport.ForWindow("OrdersWindow", Window(new Node("Button", "SaveButton", "Save | now"), new Node("Edit")));

        var md = LocatorReport.Render(entries, "orders.exe");

        Assert.Contains("## Screen: OrdersWindow", md, StringComparison.Ordinal);
        Assert.Contains("Save \\| now", md, StringComparison.Ordinal);                  // pipe escaped inside the table cell
        Assert.Contains("`window.FindFirstDescendant(cf => cf.ByAutomationId(\"SaveButton\"))`", md, StringComparison.Ordinal);
        Assert.Contains("Add an AutomationId", md, StringComparison.Ordinal);
    }

    [Fact]
    public void Render_shows_appium_code_and_backup_locators()
    {
        var entries = LocatorReport.ForWindow("OrdersWindow", Window(new Node("Button", "SaveButton", "Save")));

        var md = LocatorReport.Render(entries, "orders.exe");

        Assert.Contains("`driver.FindElement(MobileBy.AccessibilityId(\"SaveButton\"))`", md, StringComparison.Ordinal);
        Assert.Contains("### Backup locators", md, StringComparison.Ordinal);
        Assert.Contains("Name=\"Save\" + ControlType=Button", md, StringComparison.Ordinal);     // the name-based backup
    }

    [Fact]
    public void Json_has_every_ranked_locator_with_fields_and_code()
    {
        var entries = LocatorReport.ForWindow("OrdersWindow", Window(new Node("Button", "SaveButton", "Save"), new Node("Edit")));

        var json = LocatorReport.RenderJson(entries, "orders.exe", new DateTimeOffset(2026, 12, 13, 0, 0, 0, TimeSpan.Zero));

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var root = doc.RootElement;
        Assert.Equal("orders.exe", root.GetProperty("target").GetString());
        Assert.Equal(2, root.GetProperty("elementCount").GetInt32());
        Assert.Equal(1, root.GetProperty("withAutomationId").GetInt32());

        var elements = root.GetProperty("elements").EnumerateArray().ToList();
        var save = elements.Single(e => e.TryGetProperty("automationId", out var id) && id.GetString() == "SaveButton");
        var locators = save.GetProperty("locators").EnumerateArray().ToList();
        Assert.True(locators.Count > 1);
        Assert.Equal(1, locators[0].GetProperty("rank").GetInt32());
        Assert.Equal("high", locators[0].GetProperty("strength").GetString());
        Assert.Equal("SaveButton", locators[0].GetProperty("query").GetProperty("automationId").GetString());
        Assert.Equal("driver.FindElement(MobileBy.AccessibilityId(\"SaveButton\"))", locators[0].GetProperty("appium").GetString());
        Assert.False(save.TryGetProperty("note", out _));                                          // nothing to fix

        var edit = elements.Single(e => e.GetProperty("controlType").GetString() == "Edit");
        Assert.Equal("Add an AutomationId", edit.GetProperty("note").GetString());
    }

    [Fact]
    public void Csv_has_one_row_per_locator_and_quotes_fields()
    {
        var entries = LocatorReport.ForWindow("OrdersWindow", Window(new Node("Button", "SaveButton", "Save, \"now\"")));

        var csv = LocatorReport.RenderCsv(entries);
        var lines = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(string.Join(",", LocatorReport.CsvColumns), lines[0]);
        Assert.Equal(1 + entries[0].Options.Count, lines.Length);
        Assert.Contains("\"Save, \"\"now\"\"\"", lines[1], StringComparison.Ordinal);               // comma and quotes escaped
        Assert.Contains(",1,high,0.95,", lines[1], StringComparison.Ordinal);
    }

    [Fact]
    public void Csv_keeps_formula_like_text_as_text()
    {
        var entries = LocatorReport.ForWindow("OrdersWindow", Window(new Node("Button", "SaveButton", "=1+1")));

        var csv = LocatorReport.RenderCsv(entries);

        Assert.Contains(",'=1+1,", csv, StringComparison.Ordinal);
    }

    [Fact]
    public void Duplicate_id_that_no_locator_can_use_is_flagged()
    {
        var entries = LocatorReport.ForWindow("OrdersWindow", Window(new Node("Button", "CloseWindow"), new Node("Button", "CloseWindow")));

        var md = LocatorReport.Render(entries, "orders.exe");

        Assert.Contains("ID is used more than once", md, StringComparison.Ordinal);
    }

    [Fact]
    public void Empty_report_says_so()
    {
        var md = LocatorReport.Render([], "orders.exe");

        Assert.Contains("No elements", md, StringComparison.Ordinal);
    }
}
