using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using WpfLocatorDoctor.Core.Scoring;

namespace WpfLocatorDoctor.Core.Reporting;

/// <summary>Machine-readable report. Also used as the baseline for the next run's stability check.</summary>
public static class JsonReport
{
    /// <summary>File name both the command line and the MCP server use for this report.</summary>
    public const string DefaultFileName = "testability-report.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        // Keep > < " and non-ASCII text readable (the default escapes them as \u003E, \u0022, ...). The JSON stays valid.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Serialize(Scorecard card) => JsonSerializer.Serialize(card, Options);

    public static Scorecard Deserialize(string json) =>
        JsonSerializer.Deserialize<Scorecard>(json, Options) ?? throw new InvalidDataException("The report file is empty.");

    public static void Save(Scorecard card, string path) => File.WriteAllText(path, Serialize(card));

    public static Scorecard Load(string path) => Deserialize(File.ReadAllText(path));
}
