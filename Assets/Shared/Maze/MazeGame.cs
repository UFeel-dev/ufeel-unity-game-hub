using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Maze
{
    public sealed class MazeGame
    {
        private const float MaxEmotionLevel = 3f;
        private const float DecayRate = 0.35f;
        private const float PassEmotionLevel = 2f;
        private const float RelockDistance = 3f;
        private const float ResultDelay = 4f;
        private const float ClearedDelay = 1f;
        private const float MarkerMargin = 0.04f;
        private const float LeaveConfirmSeconds = 3f;
        private const int BonusRevealRadius = 2;
        private const int HintRouteLength = 3;

        private readonly IMazeStage stage;
        private readonly IUiLayers layers;
        private readonly MazeLevels levels;
        private readonly Random random;

        private MazeLevelMenu? menu;
        private MazeWalk? walk;

        public MazeGame(IMazeStage stage, IUiLayers layers, MazeLevels levels, Random random)
        {
            this.stage = stage;
            this.layers = layers;
            this.levels = levels;
            this.random = random;
            OpenMenu();
        }

        public void Close()
        {
            menu?.Close();
            menu = null;
            EndRun();
        }

        public void Tick(float deltaTime)
        {
            if (menu != null)
                TickMenu(menu, deltaTime);
            else if (walk != null)
                TickRun(walk, deltaTime);
        }

        private MazeLevelMenu OpenMenu()
        {
            stage.SetWalking(false);
            stage.ShowCursor();
            menu = new MazeLevelMenu(layers, levels.Infos(), MazeSave.UnlockedLevels, MazeSave.UnlimitedBest);
            return menu;
        }

        private void TickMenu(MazeLevelMenu shown, float deltaTime)
        {
            if (UiFocus.IsFree)
                stage.ShowCursor();

            if (shown.Tick(deltaTime) is not MazeMenuChoice choice)
                return;

            if (choice.IsHub)
            {
                GameFlow.ReturnToHub();
            }
            else if (choice.IsReset)
            {
                MazeSave.Reset();
                shown.SetProgress(levels.Infos(), MazeSave.UnlockedLevels, MazeSave.UnlimitedBest);
            }
            else
            {
                StartRun(choice.Level >= levels.Count ? MazeRun.Unlimited(0) : MazeRun.Level(choice.Level));
            }
        }

        private void StartRun(MazeRun run)
        {
            menu?.Close();
            menu = null;
            EndRun();
            stage.SetWalking(true);
            MazeRules rules = levels.RulesOf(run);
            List<MazeEmotion> emotions = levels.EmotionsOf(rules);
            walk = new MazeWalk(run, emotions, MazeGrid.Generate(rules, levels.SizeOf(run), emotions, random), new MazeHud(layers));
            stage.Build(walk.Map);
            stage.Teleport(walk.Room.Center);
            EnterRoom(walk, walk.Room);
            if (run.IsUnlimited)
                walk.Hud.ShowIntro("Unlimited", Array.Empty<MazeEmotionChip>(), $"Maze {run.Round + 1}");
            else
                walk.Hud.ShowIntro($"Level {run.LevelIndex + 1}", levels.Infos()[run.LevelIndex].Emotions, string.Empty);
        }

        private void EndRun()
        {
            if (walk == null)
                return;

            stage.StopCharge();
            stage.Clear();
            walk.Hud.Close();
            walk = null;
        }

        private void TickRun(MazeWalk current, float deltaTime)
        {
            current.Hud.Tick(deltaTime);
            current.LeaveSeconds -= deltaTime;
            if (UiFocus.IsFree && HubServices.Keys.Down(KeyAction.LevelSelect))
            {
                if (current.LeaveSeconds > 0f)
                {
                    EndRun();
                    OpenMenu();
                    return;
                }

                current.LeaveSeconds = LeaveConfirmSeconds;
                current.Hud.Notify($"Press {HubServices.Keys.Label(KeyAction.LevelSelect)} again to leave the level");
            }

            if (current.IsWon)
            {
                current.WonSeconds += deltaTime;
                if (current.WonSeconds >= (current.Run.IsUnlimited ? ResultDelay : ClearedDelay))
                    Continue(current);
                return;
            }

            current.Seconds += deltaTime;
            UpdateLevels(current, deltaTime);
            MazeRoom room = current.Grid.RoomAt(stage.PlayerPosition);
            if (room != current.Room)
                EnterRoom(current, room);
            if (current.IsWon)
                return;

            UpdateDoors(current);
            RelockPassages(current);
        }

        private void Continue(MazeWalk won)
        {
            if (won.Run.IsUnlimited)
            {
                StartRun(MazeRun.Unlimited(won.Run.Round + 1));
                return;
            }

            EndRun();
            OpenMenu().ShowCleared(won.Run.LevelIndex, won.Seconds);
        }

        private static void UpdateLevels(MazeWalk walk, float deltaTime)
        {
            if (HubServices.UFeel.Emotions.Dominant is not EmotionType dominant)
                return;

            foreach (MazeEmotion emotion in walk.Emotions)
            {
                float level = walk.Levels[emotion.Type];
                walk.Levels[emotion.Type] = emotion.Type == dominant
                    ? MathF.Min(MaxEmotionLevel, level + deltaTime)
                    : MathF.Max(0f, level - (DecayRate * deltaTime));
            }
        }

        private void UpdateDoors(MazeWalk walk)
        {
            Vector2 position = stage.PlayerPosition;
            List<MazeDoorView> views = new();
            Direction? opening = null;
            float closest = float.MaxValue;
            Direction? loudest = null;
            float loudness = 0f;
            foreach (Direction side in MazeGrid.Directions)
            {
                if (walk.Grid.PassageAt(walk.Room, side) is not { } passage)
                    continue;

                if (passage.IsOpen || !passage.CanTraverseFrom(walk.Room))
                {
                    stage.SetProgress(walk.Room, side, 0f);
                    continue;
                }

                float progress = MathF.Min(1f, walk.Levels[passage.Emotion.Type] / PassEmotionLevel);
                stage.SetProgress(walk.Room, side, progress);
                Vector2 door = walk.Room.Center + (RoomGeometry.Forward(side) * RoomGeometry.DoorDistance);
                views.Add(ViewOf(walk.Room, side, door - position, passage.Emotion, progress));
                if (progress > loudness)
                    (loudest, loudness) = (side, progress);

                float distance = Vector2.DistanceSquared(door, position);
                if (progress >= 1f && distance < closest)
                    (opening, closest) = (side, distance);
            }

            walk.Hud.SetDoors(views);
            if (loudest is Direction charging)
                stage.Charge(walk.Room, charging, loudness);
            else
                stage.StopCharge();

            if (!walk.IsHintShown && walk.Grid.HintAt(walk.Room) is { } hint && walk.Levels[hint.Type] >= PassEmotionLevel)
                RevealHint(walk);

            if (opening is Direction opened)
            {
                Passage passage = walk.Grid.PassageAt(walk.Room, opened)!;
                passage.Open(walk.Room);
                ShowPassage(passage);
                walk.Levels[passage.Emotion.Type] = 0f;
                stage.PlayDoorOpened(walk.Room, opened);
            }
        }

        private MazeDoorView ViewOf(MazeRoom room, Direction side, Vector2 toward, MazeEmotion emotion, float progress)
        {
            Vector2? point = stage.Project(room, side);
            bool onScreen = point is { X: > MarkerMargin and < 1f - MarkerMargin, Y: > MarkerMargin and < 1f - MarkerMargin };
            Vector2 forward = stage.ViewDirection;
            float angle = MathF.Atan2((forward.Y * toward.X) - (forward.X * toward.Y), Vector2.Dot(forward, toward)) * 180f / MathF.PI;
            return new MazeDoorView(point ?? Vector2.Zero, onScreen, angle, emotion.Name, emotion.Color, progress);
        }

        private void RevealHint(MazeWalk walk)
        {
            walk.IsHintShown = true;
            Direction side = walk.Grid.DirectionToExit(walk.Room);
            stage.SetHint(walk.Room, side, true);
            stage.Play(MazeCue.Hint);
            walk.Map.ShowRoute(walk.Grid.PathToExit(walk.Room).Take(HintRouteLength).Append(walk.Grid.Exit));
            stage.RefreshMap();

            string emotion = walk.Grid.PassageAt(walk.Room, side)!.Emotion.Name;
            walk.Hud.Notify(side == walk.EntrySide
                ? $"The way out is behind you: back through the {emotion} door"
                : $"The way out is through the {emotion} door");
        }

        private void RelockPassages(MazeWalk walk)
        {
            foreach (Passage passage in walk.Grid.Passages)
            {
                if (!passage.IsOpen || !passage.RelocksBehind || walk.Room == passage.OpenedFrom)
                    continue;

                if (Vector2.Distance(stage.PlayerPosition, passage.Doorway) <= RelockDistance)
                    continue;

                passage.Close();
                ShowPassage(passage);
                stage.PlayDoorClosed(passage);
            }
        }

        private void EnterRoom(MazeWalk walk, MazeRoom room)
        {
            Direction? entrySide = null;
            foreach (Direction side in MazeGrid.Directions)
            {
                if (walk.Grid.PassageAt(walk.Room, side) != null)
                {
                    stage.SetProgress(walk.Room, side, 0f);
                    stage.SetHint(walk.Room, side, false);
                }

                if (room.Next(side) == walk.Room && walk.Grid.PassageAt(room, side) != null)
                    entrySide = side;
            }

            walk.Enter(room, entrySide);
            switch (walk.Grid.KindOf(room))
            {
                case RoomKind.Exit:
                    Win(walk);
                    break;
                case RoomKind.Trap:
                    stage.ShowKind(room, RoomKind.Trap);
                    walk.Hud.Notify("A trap! Back to the start");
                    stage.Play(MazeCue.Trap);
                    stage.Teleport(walk.Grid.Start.Center);
                    EnterRoom(walk, walk.Grid.Start);
                    return;
                case RoomKind.Bonus when walk.TakeBonus(room):
                    walk.Map.Reveal(room, BonusRevealRadius);
                    walk.Hud.Notify("Bonus room: the map around you is revealed");
                    stage.Play(MazeCue.Bonus);
                    break;
                case RoomKind.Hint:
                    walk.Hud.Notify($"Hint room: feel {walk.Grid.HintAt(room)!.Name} to reveal the way out");
                    break;
            }

            stage.RefreshMap();
        }

        private void ShowPassage(Passage passage)
        {
            stage.SetOpen(passage.From, passage.Side, passage.IsOpen);
            stage.SetOpen(passage.To, MazeGrid.Opposite(passage.Side), passage.IsOpen);
        }

        private void Win(MazeWalk walk)
        {
            walk.IsWon = true;
            walk.Hud.SetDoors(Array.Empty<MazeDoorView>());
            stage.StopCharge();
            stage.Play(MazeCue.Win);
            if (walk.Run.IsUnlimited)
            {
                int cleared = walk.Run.Round + 1;
                MazeSave.RecordUnlimited(cleared);
                walk.Hud.ShowResult($"Maze {cleared} cleared", $"Next: Maze {cleared + 1}");
                return;
            }

            MazeSave.CompleteLevel(walk.Run.LevelIndex);
            MazeSave.RecordTime(walk.Run.LevelIndex, walk.Seconds);
        }
    }
}
