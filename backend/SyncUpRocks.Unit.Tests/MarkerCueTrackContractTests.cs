using SyncUpRocks.Types;

namespace SyncUpRocks.Unit.Tests;

public sealed class MarkerCueTrackContractTests
{
    [Fact]
    public void AcceptsValidMarkersIncludingEqualTimesAndDurationBoundary()
    {
        const string configuration = """
            {
              "schemaVersion": 1,
              "markers": [
                { "id": "intro", "timeMs": 0, "name": "Intro", "color": "#3366CC" },
                { "id": "verse", "timeMs": 500, "name": "Verse 1", "color": "#aa22ff" },
                { "id": "solo", "timeMs": 500, "name": "Solo", "color": "#000000" },
                { "id": "end", "timeMs": 1000, "name": "Outro", "color": "#FFFFFF" }
              ]
            }
            """;

        Assert.True(MarkerCueTrackContract.TryParseConfiguration(configuration, 1000, out var document, out var error), error);
        Assert.Equal(4, document!.Markers!.Length);
    }

    [Theory]
    [InlineData("""{"schemaVersion":2,"markers":[]}""", 1000)]
    [InlineData("""{"schemaVersion":1,"markers":[{"id":"a","timeMs":1001,"name":"Intro","color":"#3366CC"}]}""", 1000)]
    [InlineData("""{"schemaVersion":1,"markers":[{"id":"a","timeMs":10,"name":" Intro","color":"#3366CC"}]}""", 1000)]
    [InlineData("""{"schemaVersion":1,"markers":[{"id":"a","timeMs":10,"name":"A very long name","color":"#3366CC"}]}""", 1000)]
    [InlineData("""{"schemaVersion":1,"markers":[{"id":"a","timeMs":10,"name":"Intro","color":"blue"}]}""", 1000)]
    [InlineData("""{"schemaVersion":1,"markers":[{"id":"a","timeMs":20,"name":"Later","color":"#3366CC"},{"id":"b","timeMs":10,"name":"Earlier","color":"#3366CC"}]}""", 1000)]
    [InlineData("""{"schemaVersion":1,"markers":[{"id":"a","timeMs":10,"name":"Intro","color":"#3366CC"},{"id":"a","timeMs":20,"name":"Verse","color":"#3366CC"}]}""", 1000)]
    public void RejectsInvalidMarkerConfiguration(string configuration, int durationMilliseconds)
    {
        Assert.False(MarkerCueTrackContract.TryParseConfiguration(
            configuration,
            durationMilliseconds,
            out _,
            out var error));
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void RequiresConfigurationAndRecognizesOnlyCanonicalTypeFormatPair()
    {
        Assert.False(MarkerCueTrackContract.TryParseConfiguration(null, 1000, out _, out _));
        Assert.True(MarkerCueTrackContract.IsMarkerCueTrack("Global", "MarkerCue"));
        Assert.False(MarkerCueTrackContract.IsMarkerCueTrack("Vocals", "MarkerCue"));
        Assert.False(MarkerCueTrackContract.HasMarkerCueFormat("Text"));
        Assert.True(MarkerCueTrackContract.HasMarkerCueFormat("MarkerCue"));
    }
}
