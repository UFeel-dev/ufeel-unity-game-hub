using GameHub.Common;
using UnityEngine;

namespace GameHub.Maze
{
    public class MazeManager : MonoBehaviour, IMazeStage
    {
        private const float PlayerHeight = 1f;
        private const float NearClip = 0.05f;

        [SerializeField] private GameObject roomPrefab;
        [SerializeField] private GameObject playerObject;
        [SerializeField] private MazeCatalog catalog;
        [SerializeField] private MazeSoundSet sounds;

        private FirstPersonController player;
        private MazeGame game;
        private RoomController[,] rooms = new RoomController[0, 0];
        private GameObject? roomsRoot;
        private MazeMinimap? map;
        private RectTransform? mapCanvas;
        private MazeIcons icons;
        private MazeLook look;
        private MazeAudio soundPlayer;

        public System.Numerics.Vector2 PlayerPosition => Planar(player.transform.position);

        public System.Numerics.Vector2 ViewDirection => Planar(player.transform.forward);

        private void Start()
        {
            player = playerObject.GetComponent<FirstPersonController>();
            if (player.ViewCamera != null)
                player.ViewCamera.nearClipPlane = NearClip;
            icons = new MazeIcons();
            look = roomPrefab.GetComponent<RoomController>().CreateLook();
            soundPlayer = new MazeAudio(transform, sounds);
            game = new MazeGame(this, new UnityUiLayers(UiKit.Shared, transform), catalog.ToShared(), new System.Random());
        }

        private void OnDestroy()
        {
            game?.Close();
            icons?.Release();
            look?.Release();
        }

        private void Update()
        {
            soundPlayer.Tick(Time.deltaTime);
            game.Tick(Time.deltaTime);
            map?.Track(PlayerPosition.ToUnity() / RoomGeometry.Spacing, player.transform.eulerAngles.y);
        }

        public System.Numerics.Vector2? Project(MazeRoom room, Direction side)
        {
            if (player.ViewCamera == null)
                return null;

            Vector3 point = player.ViewCamera.WorldToViewportPoint(DoorOf(room, side).transform.position);
            return point.z > 0f ? new System.Numerics.Vector2(point.x, 1f - point.y) : null;
        }

        public void ShowCursor()
        {
            if (Cursor.lockState != CursorLockMode.None)
                PointerInput.ShowCursor(true);
        }

        public void SetWalking(bool walking)
        {
            player.enabled = walking;
            if (!walking)
                return;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Teleport(System.Numerics.Vector2 position) => player.Teleport(World(position));

        public void Build(MazeMap known)
        {
            MazeGrid grid = known.Grid;
            mapCanvas = UiCanvas.Create("MazeMap", transform, UiCanvas.GameOrder);
            map = new MazeMinimap(UiKit.Shared, mapCanvas, known, icons);
            roomsRoot = new GameObject("GeneratedRooms");
            rooms = new RoomController[grid.Size, grid.Size];
            foreach (MazeRoom place in grid.Rooms())
            {
                GameObject roomObject = Instantiate(roomPrefab, new Vector3(place.Center.X, 0f, place.Center.Y), Quaternion.identity, roomsRoot.transform);
                roomObject.name = $"Room_{place.X}_{place.Y}";
                RoomController room = roomObject.GetComponent<RoomController>();
                room.Setup(grid, place, icons, look);
                rooms[place.X, place.Y] = room;
            }
        }

        public void Clear()
        {
            if (roomsRoot != null)
            {
                roomsRoot.SetActive(false);
                Destroy(roomsRoot);
            }

            if (mapCanvas != null)
                Destroy(mapCanvas.gameObject);
            map = null;
        }

        public void RefreshMap() => map?.Refresh();

        public void ShowKind(MazeRoom room, RoomKind kind) => rooms[room.X, room.Y].ShowKind(kind);

        public void SetProgress(MazeRoom room, Direction side, float progress) => DoorOf(room, side).SetProgress(progress);

        public void SetHint(MazeRoom room, Direction side, bool shown) => DoorOf(room, side).SetHint(shown);

        public void SetOpen(MazeRoom room, Direction side, bool open) => DoorOf(room, side).SetOpen(open);

        public void Charge(MazeRoom room, Direction side, float progress) => soundPlayer.Charge(DoorOf(room, side).transform.position, progress);

        public void StopCharge() => soundPlayer.StopCharge();

        public void PlayDoorOpened(MazeRoom room, Direction side) => soundPlayer.DoorOpened(DoorOf(room, side).transform.position);

        public void PlayDoorClosed(Passage passage) => soundPlayer.DoorClosed(World(passage.Doorway));

        public void Play(MazeCue cue) => soundPlayer.Play(cue);

        private static System.Numerics.Vector2 Planar(Vector3 position) => new(position.x, position.z);

        private static Vector3 World(System.Numerics.Vector2 position) => new(position.X, PlayerHeight, position.Y);

        private DoorFog DoorOf(MazeRoom room, Direction side) => rooms[room.X, room.Y].DoorOf(side);
    }
}
