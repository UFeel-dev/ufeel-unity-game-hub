using GameHub.Sessions;

namespace GameHub.Shared.Tests;

public class SessionRecordingTests
{
    private static readonly DateTime Start = new(2026, 12, 1, 14, 3, 22, DateTimeKind.Utc);

    [Fact]
    public void SamplesBecomeCsvRows()
    {
        SessionRecording recording = new("Maze", Start);
        recording.Add(Sample(0.0, "happy", 0.8f, 72, 3));
        recording.Add(Sample(0.1, string.Empty, 0f, 0, 4));

        string[] lines = recording.ToCsv().TrimEnd('\n').Split('\n');

        Assert.Equal(3, lines.Length);
        Assert.StartsWith("time_s,emotion_status,dominant_emotion,p_angry,", lines[0], StringComparison.Ordinal);
        Assert.Equal(lines[0].Split(',').Length, lines[1].Split(',').Length);
        Assert.StartsWith("0,Valid,happy,,,,0.8,", lines[1], StringComparison.Ordinal);
        Assert.EndsWith(",Valid,72,45,12.5,4", lines[1], StringComparison.Ordinal);
        Assert.Equal("2026-12-01_14-03-22_Maze", recording.FileName);
    }

    [Fact]
    public void TheSummaryCountsBlinksBeatsAndDominantEmotions()
    {
        SessionRecording recording = new("Maze", Start);
        recording.Add(Sample(0.0, "happy", 0.8f, 70, 3));
        recording.Add(Sample(1.0, "happy", 0.7f, 80, 5));
        recording.Add(Sample(2.0, "sad", 0.6f, 0, 6));

        string json = recording.ToSummaryJson();

        Assert.Contains("\"duration_s\": 2,", json, StringComparison.Ordinal);
        Assert.Contains("\"blinks\": 3,", json, StringComparison.Ordinal);
        Assert.Contains("\"bpm_mean\": 75,", json, StringComparison.Ordinal);
        Assert.Contains("\"bpm_max\": 80,", json, StringComparison.Ordinal);
        Assert.Contains("\"hrv_mean_ms\": 45", json, StringComparison.Ordinal);
        Assert.Contains("\"happy\": 0.667", json, StringComparison.Ordinal);
    }

    [Fact]
    public void AnEmptySessionHasNoBeats()
    {
        string json = new SessionRecording("Hub", Start).ToSummaryJson();

        Assert.Contains("\"bpm_mean\": null", json, StringComparison.Ordinal);
        Assert.Contains("\"samples\": 0", json, StringComparison.Ordinal);
    }

    [Fact]
    public void SavingWritesTheCsvAndTheSummary()
    {
        string directory = Path.Combine(Path.GetTempPath(), "gamehub-session-tests", Guid.NewGuid().ToString("N"));
        SessionRecording recording = new("Car", Start);
        recording.Add(Sample(0.0, "neutral", 0.9f, 60, 0));

        string path = recording.Save(directory);

        Assert.True(File.Exists(path));
        Assert.True(File.Exists(Path.ChangeExtension(path, ".json")));
        Directory.Delete(directory, true);
    }

    private static SessionSample Sample(double time, string dominant, float probability, uint bpm, uint blinks)
    {
        Dictionary<string, float> probabilities = dominant.Length == 0 ? new() : new() { [dominant] = probability };
        return new SessionSample(time, "Valid", dominant, probabilities, "Valid", 0.25f, 0.5f, false, blinks, "Valid", bpm, 12.5, 4, bpm > 0 ? 45 : double.NaN);
    }
}
