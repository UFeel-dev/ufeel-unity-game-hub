using System;
using System.Diagnostics;
using System.Threading.Tasks;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class SongChartLoader
    {
        private const int ChunkFrames = 16384;
        private const float ReadShare = 0.9f;

        private readonly ISongSamples samples;
        private readonly float[] buffer;
        private readonly OnsetCore core;

        private int readFrames;
        private Task<ChartSet>? building;

        public SongChartLoader(SongInfo song, ISongSamples samples)
        {
            Song = song;
            this.samples = samples;
            buffer = new float[ChunkFrames * Math.Max(1, samples.Channels)];
            core = new OnsetCore(samples.SampleRate, samples.Frames);
        }

        public SongInfo Song { get; }

        public ChartSet? Result { get; private set; }

        public bool Failed { get; private set; }

        public float Progress => Result != null ? 1f : ReadShare * readFrames / Math.Max(1, samples.Frames);

        public void Tick(double budgetMilliseconds)
        {
            if (Result != null || Failed)
                return;

            if (building != null)
            {
                Collect(building);
                return;
            }

            Stopwatch watch = Stopwatch.StartNew();
            while (samples.Problem == null && samples.IsLoaded && readFrames < samples.Frames && watch.Elapsed.TotalMilliseconds < budgetMilliseconds)
                ReadChunk();

            if (samples.Problem is string problem)
                Fail(problem);
            else if (samples.IsLoaded && readFrames >= samples.Frames)
                building = Task.Run(Build);
        }

        private static int StableSeed(string text)
        {
            unchecked
            {
                int hash = (int)2166136261;
                foreach (char character in text)
                    hash = (hash ^ character) * 16777619;
                return hash & int.MaxValue;
            }
        }

        private void ReadChunk()
        {
            int frames = Math.Min(ChunkFrames, samples.Frames - readFrames);
            samples.Read(buffer, readFrames, frames);
            core.Feed(buffer, frames, samples.Channels);
            readFrames += frames;
        }

        private ChartSet Build()
        {
            SongAnalysis analysis = core.Finish(new GridFit(Song.Bpm, Song.FirstBeatOffset), Song.Length);
            return ChartSetBuilder.Build(analysis, PatternCatalogue.CreateDefault(), StableSeed(Song.Id));
        }

        private void Collect(Task<ChartSet> task)
        {
            if (!task.IsCompleted)
                return;

            building = null;
            if (task.Exception is AggregateException exception)
            {
                HubServices.Log.Exception(exception);
                Fail("the analysis failed");
                return;
            }

            Result = task.Result;
        }

        private void Fail(string problem)
        {
            HubServices.Log.Failure($"Rhythm song '{Song.Id}': {problem}.");
            Failed = true;
        }
    }
}
