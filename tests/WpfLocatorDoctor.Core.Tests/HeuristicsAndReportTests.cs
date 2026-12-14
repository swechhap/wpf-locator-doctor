using WpfLocatorDoctor.Core.Model;
using WpfLocatorDoctor.Core.Reporting;
using WpfLocatorDoctor.Core.Rules;
using WpfLocatorDoctor.Core.Scoring;
using WpfLocatorDoctor.Core.Source;

namespace WpfLocatorDoctor.Core.Tests;

public class HeuristicsAndReportTests
{
    [Theory]
    [InlineData("Button_12", true)]
    [InlineData("TextBlock_3", true)]
    [InlineData("1001", true)]
    [InlineData("{3f2504e0-4f89-11d3-9a0c-0305e82c3301}", true)]
    [InlineData("a1b2c3d4e5f60718", true)]
    [InlineData("SaveButton", false)]
    [InlineData("Order_Total", false)]
    [InlineData("", false)]
    public void Recognises_machine_generated_ids(string id, bool expected) =>
        Assert.Equal(expected, IdHeuristics.LooksGenerated(id));

    [Theory]
    [InlineData("E_xit", "Exit")]
    [InlineData("_Search:", "Search")]
    [InlineData("Save__As", "Save_As")]
    [InlineData("{Binding Title}", "{Binding Title}")]
    public void Cleans_access_keys_and_colons_from_labels(string input, string expected) =>
        Assert.Equal(expected, IdHeuristics.CleanLabel(input));

    [Theory]
    [InlineData("Button", "Save & close…", null, null, "SaveCloseButton")]
    [InlineData("TextBox", "City", null, null, "CityInput")]
    [InlineData("Button", null, "refreshBtn", null, "RefreshBtnButton")]
    [InlineData("Button", null, null, "Refresh", "RefreshButton")]
    [InlineData("ComboBox", null, null, null, "OrdersComboBox")]
    [InlineData("MenuItem", "E_xit", null, null, "ExitMenuItem")]
    [InlineData("Button", "OK Button", null, null, "OKButton")]
    public void Suggests_readable_ids(string kind, string? name, string? xName, string? hint, string expected)
    {
        var e = new UiElementInfo
        {
            Screen = "Orders", Kind = kind, ControlType = "Button",
            Name = name, HasName = name is not null, XName = xName, Hint = hint,
        };
        Assert.Equal(expected, IdHeuristics.SuggestId(e));
    }

    [Fact]
    public void An_unlabelled_control_is_named_after_its_container()
    {
        var e = new UiElementInfo { Screen = "Orders", Kind = "Button", ControlType = "Button", Context = "System Tree" };
        Assert.Equal("SystemTreeButton", IdHeuristics.SuggestId(e));
    }

    [Fact]
    public void A_control_with_no_text_or_container_is_named_after_the_screen_title()
    {
        var e = new UiElementInfo { Screen = "Server 1 - localhost (8.0.0.4547)", Kind = "Button", ControlType = "Button" };
        Assert.Equal("Server1Button", IdHeuristics.SuggestId(e));
    }

    [Fact]
    public void A_tooltip_is_used_before_the_container()
    {
        var e = new UiElementInfo { Screen = "Orders", Kind = "Button", ControlType = "Button", Hint = "Refresh", Context = "System Tree" };
        Assert.Equal("RefreshButton", IdHeuristics.SuggestId(e));
    }

    [Theory]
    [InlineData("MinimizeWindowButton", "Minimize window")]
    [InlineData("SaveButton", "Save")]
    [InlineData("Button_3", null)]
    [InlineData("PART_Thumb", null)]
    public void The_name_suggestion_is_the_id_as_words(string id, string? expected)
    {
        var e = new UiElementInfo { Screen = "Orders", Kind = "Button", ControlType = "Button", AutomationId = id };
        Assert.Equal(expected, IdHeuristics.SuggestName(e));
    }

    [Fact]
    public void The_name_suggestion_prefers_the_tooltip()
    {
        var e = new UiElementInfo { Screen = "Orders", Kind = "Button", ControlType = "Button", AutomationId = "MinimizeWindowButton", Hint = "Minimise the window" };
        Assert.Equal("Minimise the window", IdHeuristics.SuggestName(e));
    }

    [Theory]
    [InlineData("Alpha Beta Gamma", 12, "AlphaBeta")]
    [InlineData("Supercalifragilistic", 10, "Supercalif")]
    [InlineData("1st place", 40, "Id1stPlace")]
    public void Long_identifiers_stop_at_a_word_boundary(string text, int maxLength, string expected) =>
        Assert.Equal(expected, IdHeuristics.ToPascalIdentifier(text, maxLength: maxLength));

    [Fact]
    public void Json_report_round_trips()
    {
        var scan = new XamlSourceScanner().ScanText("""
            <Window x:Class="Demo.Main" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
              <Button Content="Go"/>
            </Window>
            """, "Main.xaml");
        var card = Scorer.Evaluate(scan);

        var json = JsonReport.Serialize(card);
        var back = JsonReport.Deserialize(json);

        Assert.Contains("\"mode\": \"source\"", json);
        Assert.Equal(card.Overall.Score, back.Overall.Score);
        Assert.Equal(card.Findings.Count, back.Findings.Count);
        Assert.Equal(card.Findings[0].Location, back.Findings[0].Location);
        Assert.Equal(card.Screens[0].Name, back.Screens[0].Name);
    }

    [Fact]
    public void Markdown_report_explains_grade_checks_and_fixes()
    {
        var scan = new XamlSourceScanner().ScanText("""
            <Window x:Class="Demo.Main" xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
              <StackPanel>
                <Button Content="Go | Run"/>
                <Button Content="Stop" AutomationProperties.AutomationId="StopButton"/>
              </StackPanel>
            </Window>
            """, "Main.xaml");
        var md = MarkdownReport.Render(Scorer.Evaluate(scan));

        Assert.Contains("# WPF testability report", md);
        Assert.Contains("**Overall grade:", md);
        Assert.Contains("| ID coverage |", md);
        Assert.Contains("`AutomationProperties.AutomationId=\"GoRunButton\"`", md);
        Assert.Contains("`Main.xaml:3`", md);
    }

    [Fact]
    public void Text_summary_lists_worst_screens_first()
    {
        var card = new Scorecard
        {
            Screens =
            [
                new ScreenScore { Name = "Good", Summary = new ScoreSummary { Score = 95, Grade = "A" } },
                new ScreenScore { Name = "Bad", Summary = new ScoreSummary { Score = 30, Grade = "F" } },
            ],
        };
        var text = TextSummary.Render(card);
        Assert.True(text.IndexOf("Bad", StringComparison.Ordinal) < text.IndexOf("Good", StringComparison.Ordinal));
    }

    [Fact]
    public void Totals_count_each_repeated_problem_and_the_line_says_how_many()
    {
        var card = new Scorecard
        {
            Overall = new ScoreSummary { Score = 60, Grade = "C" },
            Findings =
            [
                new Finding("WT001", Severity.High, "Missing AutomationId", "Button at DataGrid > Row has no AutomationId.", "Orders", null, null, "Add an ID.", 3),
                new Finding("WT010", Severity.Medium, "Changed since baseline", "Cancel moved.", "Orders", null, null, null),
            ],
        };

        var text = TextSummary.Render(card);
        Assert.Contains("Problems: 4 (3 high, 1 medium, 0 low)", text, StringComparison.Ordinal);
        Assert.Contains("(3 times)", text, StringComparison.Ordinal);

        var md = MarkdownReport.Render(card);
        Assert.Contains("**Problems found:** 4 (3 high, 1 medium, 0 low)", md, StringComparison.Ordinal);
        Assert.Contains("(3 times)", md, StringComparison.Ordinal);
    }

    [Fact]
    public void Json_report_keeps_symbols_readable()
    {
        var card = new Scorecard
        {
            Overall = new ScoreSummary { Score = 60, Grade = "C" },
            Findings = [new Finding("WT001", Severity.High, "Missing AutomationId", "Button at DataGrid > Row has no AutomationId.", "Orders", null, null, null)],
        };

        var json = JsonReport.Serialize(card);

        Assert.Contains("DataGrid > Row", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\\u003E", json, StringComparison.Ordinal);
    }
}
