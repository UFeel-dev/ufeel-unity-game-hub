using System.Collections;
using System.Collections.Generic;
using GameHub.Common;
using UFeel;
using UnityEngine;

namespace GameHub.Maze
{
    public class MazeManager : MonoBehaviour
    {
        private const float MaxEmotionLevel = 3f;
        private const float DecayRate = 0.35f;
        private const float PassEmotionLevel = 2f;
        private const float PlayerHeight = 1f;
        private const float RelockDistance = 3f;
        private const float ResultDelay = 4f;
        private const float ClearedDelay = 1f;
        private const float MarkerMargin = 0.04f;
        private const float LeaveConfirmSeconds = 3f;
        private const int BonusRevealRadius = 2;
        private const int HintRouteLength = 3;
        private const float NearClip = 0.05f;

        [Header("References")]
        [SerializeField] private GameObject roomPrefab;
        [SerializeField] private GameObject playerObject;
        [SerializeField] private MazeCatalog catalog;
        [SerializeField] private MazeSoundSet sounds;

        [Header("Layout")]
        [Tooltip("Must match the room prefab's floor size so neighbouring rooms touch.")]
        [SerializeField] private float roomSpacing = 20f;

        private readonly Dictionary<EmotionType, float> emotionLevels = new();
        private readonly List<EmotionInfo> emotions = new();
        private readonly HashSet<Vector2Int> usedBonuses = new();
        private readonly List<MazeDoorView> doorViews = new();
        private FirstPersonController player;
        private MazeLevelMenu? menu;
        private MazeRun run;
        private MazeGrid? grid;
        private RoomController[,] rooms;
        private GameObject? roomsRoot;
        private MazeHud hud;
        private MazeMinimap map;
        private RectTransform? mapCanvas;
        private MazeIcons icons;
        private MazeLook look;
        private MazeAudio soundPlayer;
        private Vector2Int playerRoom;
        private Direction? entrySide;
        private bool hintRevealed;
        private bool playerWon;
        private float leaveConfirmUntil;
        private float runTime;

        private void Start()
        {
            player = playerObject.GetComponent<FirstPersonController>();
            if (player.ViewCamera != null)
                player.ViewCamera.nearClipPlane = NearClip;
            icons = new MazeIcons();
            look = roomPrefab.GetComponent<RoomController>().CreateLook();
            soundPlayer = new MazeAudio(transform, sounds);
            OpenMenu();
        }

        private void OnDestroy()
        {
            menu?.Close();
            EndRun();
            icons?.Release();
            look?.Release();
        }

        private void Update()
        {
            soundPlayer.Tick(Time.deltaTime);
            if (menu != null)
            {
                UpdateMenu();
                return;
            }

            if (grid == null)
                return;

            hud.Tick(Time.deltaTime);
            if (!playerWon)
                runTime += Time.deltaTime;

            if (UiFocus.IsFree && KeyBinds.Down(KeyAction.LevelSelect))
            {
                if (Time.time > leaveConfirmUntil)
                {
                    leaveConfirmUntil = Time.time + LeaveConfirmSeconds;
                    hud.Notify($"Press {KeyBinds.Label(KeyAction.LevelSelect)} again to leave the level");
                }
                else
                {
                    EndRun();
                    OpenMenu();
                    return;
                }
            }

            if (playerWon)
                return;

            UpdateLevels();

            Vector3 position = player.transform.position;
            map.Track(new Vector2(position.x / roomSpacing, position.z / roomSpacing), player.transform.eulerAngles.y);
            Vector2Int room = RoomAt(position);
            if (room != playerRoom)
                EnterRoom(room);

            if (playerWon)
                return;

            UpdateDoors();
            RelockPassages();
        }

        private void OpenMenu()
        {
            player.enabled = false;
            PointerInput.ShowCursor(true);
            menu = new MazeLevelMenu(new UnityUiLayers(UiKit.Shared, transform), LevelInfos(), MazeSave.UnlockedLevels, MazeSave.UnlimitedBest);
        }

        private void UpdateMenu()
        {
            if (UiFocus.IsFree && Cursor.lockState != CursorLockMode.None)
                PointerInput.ShowCursor(true);

            MazeMenuChoice? choice = menu!.Tick(Time.deltaTime);
            if (choice is not MazeMenuChoice picked)
                return;

            if (picked.IsHub)
            {
                GameFlow.ReturnToHub();
            }
            else if (picked.IsReset)
            {
                MazeSave.Reset();
                menu.SetProgress(LevelInfos(), MazeSave.UnlockedLevels, MazeSave.UnlimitedBest);
            }
            else if (picked.Level >= catalog.Levels.Count)
            {
                StartRun(MazeRun.Unlimited(0));
            }
            else
            {
                StartRun(MazeRun.Level(picked.Level));
            }
        }

        private List<MazeLevelInfo> LevelInfos()
        {
            List<MazeLevelInfo> infos = new();
            HashSet<EmotionType> previous = new();
            for (int i = 0; i <= catalog.Levels.Count; i++)
            {
                bool unlimited = i == catalog.Levels.Count;
                List<EmotionInfo> levelEmotions = catalog.EmotionsOf(unlimited ? catalog.Unlimited : catalog.Levels[i]);
                List<MazeEmotionChip> chips = new();
                foreach (EmotionInfo info in levelEmotions)
                    chips.Add(new MazeEmotionChip(info.Emotion.ToString(), info.Color.ToRgba(), i > 0 && !unlimited && !previous.Contains(info.Emotion)));

                previous.Clear();
                foreach (EmotionInfo info in levelEmotions)
                    previous.Add(info.Emotion);

                infos.Add(new MazeLevelInfo(chips, unlimited ? null : MazeSave.BestTime(i)));
            }

            return infos;
        }

        private void StartRun(MazeRun chosen)
        {
            menu?.Close();
            menu = null;
            EndRun();
            run = chosen;
            MazeLevelDefinition level = chosen.IsUnlimited ? catalog.Unlimited : catalog.Levels[chosen.LevelIndex];
            int size = chosen.IsUnlimited ? catalog.UnlimitedSize(chosen.Round) : level.Size;

            player.enabled = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            emotions.AddRange(catalog.EmotionsOf(level));
            grid = MazeGrid.Generate(level, size, emotions);
            hud = new MazeHud(new UnityUiLayers(UiKit.Shared, transform));
            mapCanvas = UiCanvas.Create("MazeMap", transform, UiCanvas.GameOrder);
            map = new MazeMinimap(UiKit.Shared, mapCanvas, grid, icons);
            runTime = 0f;
            foreach (EmotionInfo info in emotions)
                emotionLevels[info.Emotion] = 0f;

            GenerateRooms();
            player.Teleport(RoomCenter(grid.Start));
            playerRoom = grid.Start;
            EnterRoom(grid.Start);
            if (chosen.IsUnlimited)
                hud.ShowIntro("Unlimited", System.Array.Empty<MazeEmotionChip>(), $"Maze {chosen.Round + 1}");
            else
                hud.ShowIntro($"Level {chosen.LevelIndex + 1}", LevelInfos()[chosen.LevelIndex].Emotions, string.Empty);
        }

        private void EndRun()
        {
            if (grid == null)
                return;

            StopAllCoroutines();
            soundPlayer.StopCharge();
            if (roomsRoot != null)
            {
                roomsRoot.SetActive(false);
                Destroy(roomsRoot);
            }

            hud.Close();
            if (mapCanvas != null)
                Destroy(mapCanvas.gameObject);

            mapCanvas = null;
            doorViews.Clear();
            grid = null;
            emotionLevels.Clear();
            emotions.Clear();
            usedBonuses.Clear();
            entrySide = null;
            hintRevealed = false;
            playerWon = false;
            leaveConfirmUntil = 0f;
        }

        private void SetEmotionLevel(EmotionType emotion, float value)
        {
            emotionLevels[emotion] = value;
        }

        private void ResetLevels()
        {
            foreach (EmotionInfo info in emotions)
                SetEmotionLevel(info.Emotion, 0f);
        }

        private void UpdateLevels()
        {
            EmotionType? dominant = UFeelAPI.Emotion.Dominant;
            if (dominant == null)
                return;

            foreach (EmotionInfo info in emotions)
            {
                float value = emotionLevels[info.Emotion];
                emotionLevels[info.Emotion] = info.Emotion == dominant
                    ? Mathf.Min(MaxEmotionLevel, value + Time.deltaTime)
                    : Mathf.Max(0f, value - (DecayRate * Time.deltaTime));
            }
        }

        private void UpdateDoors()
        {
            RoomController room = RoomOf(playerRoom);
            Vector3 position = player.transform.position;
            Camera? view = player.ViewCamera;
            Passage? opening = null;
            float closest = float.MaxValue;
            float loudest = 0f;
            Vector3 loudestDoor = Vector3.zero;
            doorViews.Clear();
            foreach (Direction direction in MazeGrid.Directions)
            {
                Passage? passage = grid!.PassageAt(playerRoom, direction);
                if (passage == null)
                    continue;

                DoorFog door = room.DoorOf(direction);
                if (passage.IsOpen || !passage.CanTraverseFrom(playerRoom))
                {
                    door.SetProgress(0f);
                    continue;
                }

                float progress = Mathf.Clamp01(emotionLevels[passage.Emotion.Emotion] / PassEmotionLevel);
                door.SetProgress(progress);
                Vector3 doorPosition = door.transform.position;
                if (view != null)
                    doorViews.Add(ViewOf(view, doorPosition, passage.Emotion, progress));

                if (progress > loudest)
                {
                    loudest = progress;
                    loudestDoor = doorPosition;
                }

                float distance = new Vector2(doorPosition.x - position.x, doorPosition.z - position.z).sqrMagnitude;
                if (progress >= 1f && distance < closest)
                {
                    closest = distance;
                    opening = passage;
                }
            }

            hud.SetDoors(doorViews);
            if (loudest > 0f)
                soundPlayer.Charge(loudestDoor, loudest);
            else
                soundPlayer.StopCharge();

            if (opening != null)
            {
                DoorFog door = room.DoorOf(opening.SideFrom(playerRoom));
                opening.Open(playerRoom);
                ShowPassage(opening);
                SetEmotionLevel(opening.Emotion.Emotion, 0f);
                soundPlayer.DoorOpened(door.transform.position);
            }

            if (!hintRevealed && grid!.TryGetHint(playerRoom, out EmotionInfo hint) && emotionLevels[hint.Emotion] >= PassEmotionLevel)
                RevealHint();
        }

        private static MazeDoorView ViewOf(Camera view, Vector3 door, EmotionInfo emotion, float progress)
        {
            Vector3 point = view.WorldToViewportPoint(door);
            bool onScreen = point.z > 0f && point.x > MarkerMargin && point.x < 1f - MarkerMargin && point.y > MarkerMargin && point.y < 1f - MarkerMargin;
            Vector3 forward = Vector3.ProjectOnPlane(view.transform.forward, Vector3.up);
            Vector3 toward = Vector3.ProjectOnPlane(door - view.transform.position, Vector3.up);
            float angle = Vector3.SignedAngle(forward, toward, Vector3.up);
            return new MazeDoorView(new System.Numerics.Vector2(point.x, 1f - point.y), onScreen, angle, emotion.Emotion.ToString(), emotion.Color.ToRgba(), progress);
        }

        private void RevealHint()
        {
            hintRevealed = true;
            Direction direction = grid!.DirectionToExit(playerRoom);
            RoomOf(playerRoom).DoorOf(direction).SetHint(true);
            soundPlayer.Hint();

            List<Vector2Int> path = grid.PathToExit(playerRoom);
            List<Vector2Int> route = path.GetRange(0, Mathf.Min(HintRouteLength, path.Count));
            route.Add(grid.Exit);
            map.ShowRoute(route);

            EmotionType doorEmotion = grid.PassageAt(playerRoom, direction)!.Emotion.Emotion;
            hud.Notify(direction == entrySide
                ? $"The way out is behind you: back through the {doorEmotion} door"
                : $"The way out is through the {doorEmotion} door");
        }

        private void RelockPassages()
        {
            Vector3 position = player.transform.position;
            foreach (Passage passage in grid!.Passages)
            {
                if (!passage.IsOpen || !passage.RelocksBehind || playerRoom == passage.OpenedFrom)
                    continue;

                Vector3 doorway = (RoomCenter(passage.From) + RoomCenter(passage.To)) / 2f;
                if (Vector2.Distance(new Vector2(position.x, position.z), new Vector2(doorway.x, doorway.z)) <= RelockDistance)
                    continue;

                passage.Close();
                ShowPassage(passage);
                soundPlayer.DoorClosed(doorway);
            }
        }

        private void EnterRoom(Vector2Int room)
        {
            RoomController previous = RoomOf(playerRoom);
            foreach (Direction direction in MazeGrid.Directions)
            {
                previous.DoorOf(direction).SetProgress(0f);
                previous.DoorOf(direction).SetHint(false);
            }

            Vector2Int offset = playerRoom - room;
            entrySide = null;
            foreach (Direction direction in MazeGrid.Directions)
            {
                if (MazeGrid.OffsetOf(direction) == offset && grid!.PassageAt(room, direction) != null)
                    entrySide = direction;
            }

            playerRoom = room;
            hintRevealed = false;
            ResetLevels();
            map.Visit(room);

            switch (grid!.KindOf(room))
            {
                case RoomKind.Exit:
                    Win();
                    break;
                case RoomKind.Trap:
                    RoomOf(room).ShowKind(RoomKind.Trap);
                    hud.Notify("A trap! Back to the start");
                    soundPlayer.Trap();
                    player.Teleport(RoomCenter(grid.Start));
                    EnterRoom(grid.Start);
                    break;
                case RoomKind.Bonus when usedBonuses.Add(room):
                    map.Reveal(room, BonusRevealRadius);
                    hud.Notify("Bonus room: the map around you is revealed");
                    soundPlayer.Bonus();
                    break;
                case RoomKind.Hint:
                    grid.TryGetHint(room, out EmotionInfo hint);
                    hud.Notify($"Hint room: feel {hint.Emotion} to reveal the way out");
                    break;
            }
        }

        private void ShowPassage(Passage passage)
        {
            RoomOf(passage.From).DoorOf(passage.Side).SetOpen(passage.IsOpen);
            RoomOf(passage.To).DoorOf(MazeGrid.Opposite(passage.Side)).SetOpen(passage.IsOpen);
        }

        private void GenerateRooms()
        {
            roomsRoot = new GameObject("GeneratedRooms");
            Transform parent = roomsRoot.transform;
            rooms = new RoomController[grid!.Size, grid.Size];

            for (int x = 0; x < grid.Size; x++)
            {
                for (int z = 0; z < grid.Size; z++)
                {
                    GameObject roomObject = Instantiate(roomPrefab, new Vector3(x * roomSpacing, 0f, z * roomSpacing), Quaternion.identity, parent);
                    roomObject.name = $"Room_{x}_{z}";
                    RoomController room = roomObject.GetComponent<RoomController>();
                    room.Setup(grid, new Vector2Int(x, z), icons, look);
                    rooms[x, z] = room;
                }
            }
        }

        private RoomController RoomOf(Vector2Int room)
        {
            return rooms[room.x, room.y];
        }

        private Vector2Int RoomAt(Vector3 position)
        {
            int x = Mathf.Clamp(Mathf.RoundToInt(position.x / roomSpacing), 0, grid!.Size - 1);
            int z = Mathf.Clamp(Mathf.RoundToInt(position.z / roomSpacing), 0, grid.Size - 1);
            return new Vector2Int(x, z);
        }

        private Vector3 RoomCenter(Vector2Int room)
        {
            return new Vector3(room.x * roomSpacing, PlayerHeight, room.y * roomSpacing);
        }

        private void Win()
        {
            playerWon = true;
            doorViews.Clear();
            hud.SetDoors(doorViews);
            soundPlayer.StopCharge();
            soundPlayer.Win();
            if (run.IsUnlimited)
            {
                MazeSave.RecordUnlimited(run.Round + 1);
                hud.ShowResult($"Maze {run.Round + 1} cleared", $"Next: Maze {run.Round + 2}");
                StartCoroutine(ContinueAfterDelay(MazeRun.Unlimited(run.Round + 1)));
                return;
            }

            MazeSave.CompleteLevel(run.LevelIndex);
            MazeSave.RecordTime(run.LevelIndex, runTime);
            StartCoroutine(ShowClearedAfterDelay(run.LevelIndex, runTime));
        }

        private IEnumerator ShowClearedAfterDelay(int level, float seconds)
        {
            yield return new WaitForSeconds(ClearedDelay);
            EndRun();
            OpenMenu();
            menu!.ShowCleared(level, seconds);
        }

        private IEnumerator ContinueAfterDelay(MazeRun next)
        {
            yield return new WaitForSeconds(ResultDelay);
            StartRun(next);
        }
    }
}
