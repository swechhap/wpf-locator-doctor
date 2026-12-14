using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using WpfLocatorDoctor.Core.Model;

namespace WpfLocatorDoctor.Core.Rules;

/// <summary>Rules of thumb for judging and suggesting AutomationIds.</summary>
public static partial class IdHeuristics
{
    // "Button_12", "TextBlock_3": the pattern `msbuild /t:updateuid` produces. Positional, so it shifts when the screen changes.
    [GeneratedRegex(@"^[A-Za-z]+_\d+$")]
    private static partial Regex UpdateUidPattern();

    [GeneratedRegex(@"^\{?[0-9a-fA-F]{8}-?[0-9a-fA-F]{4}-?[0-9a-fA-F]{4}-?[0-9a-fA-F]{4}-?[0-9a-fA-F]{12}\}?$")]
    private static partial Regex GuidPattern();

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex DigitsOnly();

    [GeneratedRegex(@"^[0-9a-fA-F]{16,}$")]
    private static partial Regex LongHex();

    // Word starts in an identifier: "MinimizeWindow" → "Minimize" | "Window"; "PDFExport" → "PDF" | "Export".
    [GeneratedRegex(@"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])")]
    private static partial Regex CamelBoundary();

    [GeneratedRegex(@"[\p{L}\p{Nd}]+")]
    private static partial Regex WordPattern();

    /// <summary>True when an ID looks machine-made and is unlikely to stay the same between builds or runs.</summary>
    public static bool LooksGenerated(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        id = id.Trim();
        return UpdateUidPattern().IsMatch(id) || GuidPattern().IsMatch(id) || DigitsOnly().IsMatch(id) || LongHex().IsMatch(id);
    }

    /// <summary>Internal parts of WPF control templates, e.g. "PART_EditableTextBox". Tests should address the outer control instead.</summary>
    public static bool IsTemplatePartId(string? id) =>
        id is not null && id.StartsWith("PART_", StringComparison.Ordinal);

    /// <summary>How trustworthy an ID is, from 0 (useless) to 1 (ideal), based on where it came from.</summary>
    public static double QualityWeight(IdOrigin origin) => origin switch
    {
        IdOrigin.Explicit => 1.0,
        IdOrigin.DataBound => 1.0,
        IdOrigin.Unknown => 0.85,
        IdOrigin.XName => 0.7,
        IdOrigin.Uid => 0.5,
        IdOrigin.GeneratedLooking => 0.1,
        _ => 0.0,
    };

    /// <summary>
    /// Suggests an AutomationId for an element that has none, e.g. "SaveButton" for a Button labelled "Save".
    /// Uses the element's own text first (x:Name, Name, tooltip), then the name of the container it sits in
    /// ("SystemTreeButton" for an unlabelled button inside "System Tree"), and only then the screen's name.
    /// </summary>
    public static string SuggestId(UiElementInfo element)
    {
        ArgumentNullException.ThrowIfNull(element);
        var typeSuffix = TypeSuffix(element.Kind);

        // An x:Name is a code identifier ("save_button"): its underscores separate words.
        // A label, tooltip or container name is display text ("_Save"): a single underscore marks the keyboard shortcut.
        var candidates = new List<(string Text, bool IsLabel)>();
        if (!string.IsNullOrWhiteSpace(element.XName) && !LooksGenerated(element.XName)) candidates.Add((element.XName, false));
        if (element.HasName && IsUsableText(element.Name)) candidates.Add((element.Name!, true));
        if (IsUsableText(element.Hint)) candidates.Add((element.Hint!, true));
        if (IsUsableText(element.Context)) candidates.Add((element.Context!, true));

        foreach (var (text, isLabel) in candidates)
        {
            var core = ToPascalIdentifier(text, isLabel);
            if (core.Length > 0) return WithSuffix(core, typeSuffix);
        }
        return WithSuffix(ScreenPrefix(element.Screen), typeSuffix);
    }

    /// <summary>
    /// Suggests readable text (AutomationProperties.Name) for an element that has none: its tooltip if it has one,
    /// otherwise its AutomationId written as words ("MinimizeWindowButton" → "Minimize window").
    /// Returns null when neither gives usable text.
    /// </summary>
    public static string? SuggestName(UiElementInfo element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (IsUsableText(element.Hint)) return element.Hint!.Trim();

        var id = element.AutomationId;
        if (string.IsNullOrWhiteSpace(id) || LooksGenerated(id) || IsTemplatePartId(id)) return null;

        // The type word is not part of the text users read: "SaveButton" → "Save".
        var suffix = TypeSuffix(element.Kind);
        var stem = id.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) && id.Length > suffix.Length
            ? id[..^suffix.Length]
            : id;

        var words = CamelBoundary().Split(stem)
            .SelectMany(part => WordPattern().Matches(part).Select(m => m.Value))
            .Select((word, i) => i > 0 && !IsAcronym(word) ? word.ToLower(CultureInfo.InvariantCulture) : word)
            .ToList();
        if (words.Count == 0) return null;

        var text = string.Join(' ', words);
        return char.ToUpper(text[0], CultureInfo.InvariantCulture) + text[1..];
    }

    /// <summary>The word that ends a suggested ID, chosen from the control type: "Button", "Input", "Tree".</summary>
    private static string TypeSuffix(string kind) => kind switch
    {
        "TextBox" or "PasswordBox" or "RichTextBox" => "Input",
        "ComboBox" => "ComboBox",
        "ListBox" or "ListView" => "List",
        "DataGrid" => "Grid",
        "TreeView" => "Tree",
        "TabControl" => "Tabs",
        "TabItem" => "Tab",
        "MenuItem" => "MenuItem",
        "CheckBox" => "CheckBox",
        "RadioButton" => "Option",
        "Hyperlink" => "Link",
        "Slider" => "Slider",
        "DatePicker" => "DatePicker",
        "ItemsControl" => "Items",
        "ToggleButton" or "RepeatButton" or "Button" => "Button",
        _ => StripPrefix(kind),
    };

    private static string WithSuffix(string core, string typeSuffix) =>
        core.EndsWith(typeSuffix, StringComparison.OrdinalIgnoreCase) ? core : core + typeSuffix;

    private static readonly string[] ScreenTitleSeparators = [" - ", " — ", " | ", "("];

    /// <summary>The screen's name as a short identifier prefix: "Server 1 - localhost (8.0.0.4547)" → "Server1".</summary>
    private static string ScreenPrefix(string screen)
    {
        var head = StripPrefix(screen);
        foreach (var separator in ScreenTitleSeparators)
        {
            var cut = head.IndexOf(separator, StringComparison.Ordinal);
            if (cut > 0) head = head[..cut];
        }
        return ToPascalIdentifier(head, isLabel: false, maxLength: 24);
    }

    private static bool IsAcronym(string word) => word.Length > 1 && word.All(c => char.IsUpper(c));

    private static bool IsUsableText(string? s) =>
        !string.IsNullOrWhiteSpace(s) && !s.StartsWith('{') && !s.StartsWith('(');

    /// <summary>
    /// Cleans a WPF label for display: removes access-key underscores ("E_xit" → "Exit", "__" stays "_")
    /// and a trailing colon ("Search:" → "Search").
    /// </summary>
    public static string CleanLabel(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var s = text.Trim();
        if (s.StartsWith('{')) return s;
        s = s.Replace("__", "\u0001", StringComparison.Ordinal)
             .Replace("_", "", StringComparison.Ordinal)
             .Replace("\u0001", "_", StringComparison.Ordinal)
             .Trim();
        return s.TrimEnd(':', '：').Trim();
    }

    private static string StripPrefix(string kind)
    {
        var i = kind.IndexOf(':');
        return i >= 0 ? kind[(i + 1)..] : kind;
    }

    /// <summary>
    /// "Save & close…" → "SaveClose". Keeps letters and digits only, with one capital per word.
    /// With <paramref name="isLabel"/> (the default), access-key underscores are removed first ("E_xit" → "Exit");
    /// otherwise underscores separate words ("save_button" → "SaveButton").
    /// Stops at a word boundary once the result would exceed <paramref name="maxLength"/>, so no word is cut in half.
    /// Only a single word longer than the limit is cut.
    /// </summary>
    public static string ToPascalIdentifier(string text, bool isLabel = true, int maxLength = 40)
    {
        ArgumentNullException.ThrowIfNull(text);
        var sb = new StringBuilder();
        foreach (Match word in WordPattern().Matches(isLabel ? CleanLabel(text) : text))
        {
            var piece = char.ToUpper(word.Value[0], CultureInfo.InvariantCulture) + word.Value[1..];
            if (sb.Length + piece.Length > maxLength)
            {
                if (sb.Length == 0) sb.Append(piece, 0, maxLength);
                break;
            }
            sb.Append(piece);
        }
        var s = sb.ToString();
        if (s.Length > 0 && char.IsDigit(s[0])) s = "Id" + s;
        return s;
    }
}
