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
    public void Empty_report_says_so()
    {
        var md = LocatorReport.Render([], "orders.exe");

        Assert.Contains("No elements", md, StringComparison.Ordinal);
    }
}
