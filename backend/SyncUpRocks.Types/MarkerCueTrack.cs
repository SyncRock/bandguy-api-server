using System.Text.Json;
using System.Text.Json.Serialization;

namespace SyncUpRocks.Types;

public sealed record MarkerCuePoint(
    [property: JsonPropertyName("id"), JsonRequired] string? Id,
    [property: JsonPropertyName("timeMs"), JsonRequired] int TimeMs,
    [property: JsonPropertyName("name"), JsonRequired] string? Name,
    [property: JsonPropertyName("color"), JsonRequired] string? Color);

public sealed record MarkerCueConfiguration(
    [property: JsonPropertyName("schemaVersion"), JsonRequired] int SchemaVersion,
    [property: JsonPropertyName("markers"), JsonRequired] MarkerCuePoint[]? Markers);

public static class MarkerCueTrackContract
{
    public const string TrackType = "Global";
    public const string TrackFormat = "MarkerCue";
    public const int CurrentSchemaVersion = 1;

    public static bool HasMarkerCueFormat(string format) =>
        string.Equals(format, TrackFormat, StringComparison.Ordinal);

    public static bool IsMarkerCueTrack(string type, string format) =>
        string.Equals(type, TrackType, StringComparison.Ordinal)
        && string.Equals(format, TrackFormat, StringComparison.Ordinal);

    public static bool TryParseConfiguration(
        string? configuration,
        int durationMilliseconds,
        out MarkerCueConfiguration? document,
        out string? error)
    {
        document = null;
        error = null;

        if (string.IsNullOrWhiteSpace(configuration))
        {
            error = "Marker/Cue configuration is required.";
            return false;
        }

        try
        {
            document = JsonSerializer.Deserialize<MarkerCueConfiguration>(configuration);
        }
        catch (JsonException)
        {
            error = "Marker/Cue configuration must be valid JSON.";
            return false;
        }

        if (document is null)
        {
            error = "Marker/Cue configuration is required.";
            return false;
        }

        if (document.SchemaVersion != CurrentSchemaVersion)
        {
            error = $"Unsupported Marker/Cue schema version '{document.SchemaVersion}'.";
            return false;
        }

        if (durationMilliseconds < 0)
        {
            error = "Song duration cannot be negative.";
            return false;
        }

        if (document.Markers is null)
        {
            error = "Marker/Cue configuration must include a markers array.";
            return false;
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        var previousTime = -1;
        foreach (var marker in document.Markers)
        {
            if (marker is null
                || string.IsNullOrWhiteSpace(marker.Id)
                || !string.Equals(marker.Id, marker.Id.Trim(), StringComparison.Ordinal)
                || !ids.Add(marker.Id))
            {
                error = "Every marker must have a unique, non-empty id.";
                return false;
            }

            if (marker.TimeMs < 0 || marker.TimeMs > durationMilliseconds)
            {
                error = "Marker times must be within the song duration.";
                return false;
            }

            if (marker.TimeMs < previousTime)
            {
                error = "Markers must be ordered by time.";
                return false;
            }
            previousTime = marker.TimeMs;

            if (string.IsNullOrWhiteSpace(marker.Name)
                || !string.Equals(marker.Name, marker.Name.Trim(), StringComparison.Ordinal)
                || marker.Name.Length > 10)
            {
                error = "Marker names must be 1 to 10 characters with no surrounding whitespace.";
                return false;
            }

            if (marker.Color is null
                || marker.Color.Length != 7
                || marker.Color[0] != '#'
                || !marker.Color.AsSpan(1).ToString().All(Uri.IsHexDigit))
            {
                error = "Marker colors must use #RRGGBB format.";
                return false;
            }
        }

        return true;
    }
}
