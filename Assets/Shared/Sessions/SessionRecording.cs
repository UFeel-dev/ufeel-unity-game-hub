using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace GameHub.Sessions
{
    /// <summary>Samples of one play session, written as CSV (one row per sample) and a JSON summary.</summary>
    public sealed class SessionRecording
    {
        public static readonly string[] Emotions = { "angry", "disgusted", "fearful", "happy", "neutral", "sad", "surprised" };

        private readonly List<SessionSample> samples = new();

        public SessionRecording(string scene, DateTime startedAt)
        {
            Scene = scene;
            StartedAt = startedAt;
        }

        public string Scene { get; }

        public DateTime StartedAt { get; }

        public IReadOnlyList<SessionSample> Samples => samples;

        public string FileName => $"{StartedAt.ToString("yyyy-MM-dd_HH-mm-ss", CultureInfo.InvariantCulture)}_{Scene}";

        public void Add(SessionSample sample)
        {
            samples.Add(sample);
        }

        public string ToCsv()
        {
            StringBuilder csv = new();
            csv.Append("time_s,emotion_status,dominant_emotion");
            foreach (string emotion in Emotions)
                csv.Append(",p_").Append(emotion);
            csv.Append(",gaze_status,gaze_x,gaze_y,eyes_closed,blink_count,heart_rate_status,bpm,hrv_ms,emotions_ms,eye_tracking_ms\n");

            foreach (SessionSample sample in samples)
            {
                csv.Append(Number(sample.Time)).Append(',').Append(sample.EmotionStatus).Append(',').Append(sample.DominantEmotion);
                foreach (string emotion in Emotions)
                {
                    csv.Append(',');
                    if (sample.Probabilities.TryGetValue(emotion, out float probability))
                        csv.Append(Number(probability));
                }

                csv.Append(',').Append(sample.GazeStatus)
                    .Append(',').Append(Number(sample.GazeX))
                    .Append(',').Append(Number(sample.GazeY))
                    .Append(',').Append(sample.EyesClosed ? '1' : '0')
                    .Append(',').Append(sample.BlinkCount.ToString(CultureInfo.InvariantCulture))
                    .Append(',').Append(sample.HeartRateStatus)
                    .Append(',').Append(sample.Bpm.ToString(CultureInfo.InvariantCulture))
                    .Append(',').Append(Number(sample.VariabilityMs))
                    .Append(',').Append(Number(sample.EmotionsProcessingMs))
                    .Append(',').Append(Number(sample.EyeTrackingProcessingMs))
                    .Append('\n');
            }

            return csv.ToString();
        }

        public string ToSummaryJson()
        {
            double duration = samples.Count == 0 ? 0d : samples[samples.Count - 1].Time - samples[0].Time;
            uint[] beats = samples.Where(sample => sample.Bpm > 0).Select(sample => sample.Bpm).ToArray();
            double[] variability = samples.Select(sample => sample.VariabilityMs).Where(value => !double.IsNaN(value)).ToArray();
            int[] dominant = Emotions.Select(emotion => samples.Count(sample => sample.DominantEmotion == emotion)).ToArray();
            int withEmotion = dominant.Sum();
            uint blinks = samples.Count < 2 ? 0 : samples[samples.Count - 1].BlinkCount - samples[0].BlinkCount;

            StringBuilder json = new StringBuilder()
                .Append("{\n")
                .Append("  \"scene\": \"").Append(Escape(Scene)).Append("\",\n")
                .Append("  \"started_at\": \"").Append(StartedAt.ToString("o", CultureInfo.InvariantCulture)).Append("\",\n")
                .Append("  \"duration_s\": ").Append(Number(duration)).Append(",\n")
                .Append("  \"samples\": ").Append(samples.Count.ToString(CultureInfo.InvariantCulture)).Append(",\n")
                .Append("  \"dominant_emotion_share\": {");
            for (int i = 0; i < Emotions.Length; i++)
            {
                double share = withEmotion == 0 ? 0d : dominant[i] / (double)withEmotion;
                json.Append(i == 0 ? " " : ", ").Append('"').Append(Emotions[i]).Append("\": ").Append(Number(share));
            }

            json.Append(" },\n")
                .Append("  \"blinks\": ").Append(blinks.ToString(CultureInfo.InvariantCulture)).Append(",\n")
                .Append("  \"bpm_mean\": ").Append(beats.Length == 0 ? "null" : Number(beats.Average(beat => (double)beat))).Append(",\n")
                .Append("  \"bpm_max\": ").Append(beats.Length == 0 ? "null" : beats.Max().ToString(CultureInfo.InvariantCulture)).Append(",\n")
                .Append("  \"hrv_mean_ms\": ").Append(variability.Length == 0 ? "null" : Number(variability.Average())).Append('\n')
                .Append("}\n");
            return json.ToString();
        }

        /// <returns>The CSV path.</returns>
        public string Save(string directory)
        {
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, FileName + ".csv");
            File.WriteAllText(path, ToCsv());
            File.WriteAllText(Path.Combine(directory, FileName + ".json"), ToSummaryJson());
            return path;
        }

        private static string Number(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value) ? string.Empty : value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string Escape(string text)
        {
            return text.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
