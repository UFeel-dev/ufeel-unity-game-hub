using System.Collections.Generic;

namespace GameHub.Common.Synth
{
    public static class SynthCatalog
    {
        public static IReadOnlyList<SynthSound> All { get; } = Build();

        private static List<SynthSound> Build()
        {
            List<SynthSound> sounds = new()
            {
                new(SynthGroup.Cue, nameof(SoundCue.MenuMove), GameSynth.MenuMove),
                new(SynthGroup.Cue, nameof(SoundCue.MenuConfirm), GameSynth.MenuConfirm),
                new(SynthGroup.Cue, nameof(SoundCue.MenuBack), GameSynth.MenuBack),
                new(SynthGroup.Cue, nameof(SoundCue.Start), GameSynth.Start),
                new(SynthGroup.Cue, nameof(SoundCue.Success), GameSynth.Success),
                new(SynthGroup.Cue, nameof(SoundCue.Fail), GameSynth.Fail),
                new(SynthGroup.Cue, nameof(SoundCue.Win), GameSynth.Win),
                new(SynthGroup.Cue, nameof(SoundCue.Shot), GameSynth.Shot),
                new(SynthGroup.Cue, nameof(SoundCue.Hit), GameSynth.Hit),
                new(SynthGroup.Cue, nameof(SoundCue.Hurt), GameSynth.Hurt),
                new(SynthGroup.Cue, nameof(SoundCue.Engine), GameSynth.Engine),
                new(SynthGroup.Cue, nameof(SoundCue.Charge), GameSynth.Charge),
                new(SynthGroup.Music, "GameHub", GameSynth.HubMusic),
                new(SynthGroup.Music, "Maze", GameSynth.MazeMusic),
                new(SynthGroup.Music, "Animals", GameSynth.AnimalsMusic),
                new(SynthGroup.Music, "Car", GameSynth.CarMusic),
                new(SynthGroup.Music, "EscapeRoom", GameSynth.EscapeRoomMusic),
                new(SynthGroup.Music, "Fireflies", FirefliesSynth.Music),
                new(SynthGroup.Music, "Semaphore", SemaphoreSynth.Music),
                new(SynthGroup.EscapeRoom, "Tv", GameSynth.Tv),
                new(SynthGroup.EscapeRoom, "Wind", GameSynth.Wind),
                new(SynthGroup.Hub, "HubCarouselHum", HubSynth.CarouselHum),
                new(SynthGroup.Maze, "MazeDoorOpen", MazeSynth.DoorOpen),
                new(SynthGroup.Maze, "MazeDoorClose", MazeSynth.DoorClose),
                new(SynthGroup.Maze, "MazeHint", MazeSynth.Hint),
                new(SynthGroup.Maze, "MazeBonus", MazeSynth.Bonus),
                new(SynthGroup.Maze, "MazeTrap", MazeSynth.Trap),
                new(SynthGroup.Maze, "MazeWin", MazeSynth.Win),
            };
            for (int i = 0; i < GameSynth.StepVariants; i++)
            {
                int variant = i;
                sounds.Add(new SynthSound(SynthGroup.DefaultStep, $"Step{variant}", () => GameSynth.DefaultStep(variant)));
                sounds.Add(new SynthSound(SynthGroup.MazeStep, $"Step{variant}", () => GameSynth.MazeStep(variant)));
            }

            return sounds;
        }
    }
}
