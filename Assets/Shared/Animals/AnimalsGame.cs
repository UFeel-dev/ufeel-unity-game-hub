using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Animals
{
    public sealed class AnimalsGame
    {
        private const float HoldSeconds = 2.5f;
        private const float DecayRatio = 1f / 3f;
        private const float MessageSeconds = 5f;
        private const float ClearedSeconds = 2f;
        private const float NextAnimalSeconds = 1.5f;

        private readonly IAnimalsStage stage;
        private readonly Random random;
        private readonly Queue<AnimalDefinition> remaining = new();
        private Phase phase;
        private AnimalDefinition? current;
        private float wait;
        private float nextAnimal;
        private float time;
        private float progress;
        private int level;
        private int score;

        public AnimalsGame(IAnimalsStage stage, Random random)
        {
            this.stage = stage;
            this.random = random;
            StartLevel(1);
        }

        private enum Phase
        {
            Intro,
            Playing,
            Cleared,
            Ended,
            Left,
        }

        public void Tick(float deltaTime)
        {
            if (phase == Phase.Playing)
            {
                Play(deltaTime);
                return;
            }

            wait -= deltaTime;
            if (wait > 0f)
                return;

            switch (phase)
            {
                case Phase.Intro:
                    stage.HideCard();
                    phase = Phase.Playing;
                    ShowNextAnimal();
                    break;
                case Phase.Cleared:
                    stage.HideCard();
                    if (level < AnimalDefinition.All.Count)
                        StartLevel(level + 1);
                    else
                        End("You win", UiPalette.Accent, SoundCue.Win);
                    break;
                case Phase.Ended:
                    phase = Phase.Left;
                    GameFlow.ReturnToHub();
                    break;
            }
        }

        private void StartLevel(int number)
        {
            level = number;
            AnimalDefinition added = AnimalDefinition.All[level - 1];
            List<AnimalDefinition> known = new();
            for (int i = 0; i < level - 1; i++)
                known.Insert(random.Next(known.Count + 1), AnimalDefinition.All[i]);

            remaining.Enqueue(added);
            foreach (AnimalDefinition animal in known)
                remaining.Enqueue(animal);

            time = added.LevelSeconds;
            stage.SetLevel(level);
            stage.SetTime(time);
            HubServices.Sounds.Play(SoundCue.Start);
            string name = added.Type.ToString().ToLowerInvariant();
            stage.ShowCard("Level " + level.ToString(CultureInfo.InvariantCulture), $"Show {added.EmotionLabel} to the {name}", UiPalette.Text);
            Wait(Phase.Intro, MessageSeconds);
        }

        private void Play(float deltaTime)
        {
            time -= deltaTime;
            stage.SetTime(MathF.Max(0f, time));
            if (current != null)
            {
                UpdateMeter(current, deltaTime);
            }
            else
            {
                nextAnimal -= deltaTime;
                if (nextAnimal <= 0f && time > 0f)
                    ShowNextAnimal();
            }

            if (current == null && remaining.Count == 0)
            {
                stage.ShowCard($"Level {level} cleared", string.Empty, UiPalette.Accent);
                Wait(Phase.Cleared, ClearedSeconds);
            }
            else if (time <= 0f)
            {
                End("Time's up", UiPalette.Danger, SoundCue.Fail);
            }
        }

        private void ShowNextAnimal()
        {
            current = remaining.Dequeue();
            progress = 0f;
            stage.AddAnimal(current.Type);
            stage.ShowMeter(current.Type);
        }

        private void UpdateMeter(AnimalDefinition animal, float deltaTime)
        {
            bool rising = HubServices.UFeel.Emotions.Dominant == animal.Emotion;
            float step = deltaTime / HoldSeconds;
            progress = Math.Clamp(progress + (rising ? step : -step * DecayRatio), 0f, 1f);
            stage.SetMeter(progress, rising);
            if (progress < 1f)
                return;

            HubServices.Sounds.Play(SoundCue.Success);
            score++;
            stage.SetScore(score);
            stage.HideMeter();
            stage.RemoveAnimal();
            current = null;
            nextAnimal = NextAnimalSeconds;
        }

        private void End(string title, Rgba accent, SoundCue cue)
        {
            HubServices.Sounds.Play(cue);
            stage.HideMeter();
            stage.ShowCard(title, score == 1 ? "1 animal matched" : $"{score.ToString(CultureInfo.InvariantCulture)} animals matched", accent);
            Wait(Phase.Ended, MessageSeconds);
        }

        private void Wait(Phase next, float seconds)
        {
            phase = next;
            wait = seconds;
        }
    }
}
