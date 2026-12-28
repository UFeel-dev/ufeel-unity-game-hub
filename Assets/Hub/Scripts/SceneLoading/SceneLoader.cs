using System;
using System.Collections;
using System.Collections.Generic;
using GameHub.Common;
using GameHub.Platform;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameHub.Hub
{
    public class SceneLoader : MonoBehaviour, IWayBack
    {
        private const string SceneRootName = "Root";

        private static readonly Vector3 PendingRoomOffset = new(0f, 0f, -2000f);

        private readonly List<GameObject> deferredCameras = new();
        private readonly RoomWalk walk = new();
        private readonly RoomSkip skip = new();
        private RenderSettingsSnapshot? hubSettings;
        private RoomPortal? portal;
        private LobbyView? lobbyView;
        private string? roomScene;
        private Action? onRoomUnloaded;
        private Scene hubScene;
        private bool roomEntered;
        private bool loadCancelled;

        public static SceneLoader? Instance { get; private set; }

        public static bool IsHubActive =>
            SceneManager.GetActiveScene().name == SceneNames.Hub
            || (Instance != null && Instance.roomScene != null && Instance.portal != null && !Instance.portal.InRoom);

        public bool IsLoading { get; private set; }

        public bool HasPendingRoom => roomScene != null;

        public bool IsWalkingIn => walk.IsWalking;

        public bool IsEntering => skip.IsActive;

        private RoomState Room
        {
            get
            {
                if (IsLoading)
                    return RoomState.Loading;
                return HasPendingRoom ? RoomState.Open : RoomState.Closed;
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            GameFlow.WayBack = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            CloseLobbyView();
            Watch(null);
            if (Instance != this)
                return;

            Instance = null;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (ReferenceEquals(GameFlow.WayBack, this))
                GameFlow.WayBack = null;
            PlayerScene.Pinned = null;
        }

        public void LoadAdditiveSceneAtPosition(string sceneName, Vector3 position, Action? onLoaded = null, Action? onUnloaded = null)
        {
            if (!IsLoading && !HasPendingRoom)
                StartCoroutine(LoadAdditiveScene(sceneName, position, onLoaded, onUnloaded));
        }

        public void WalkIn(FirstPersonController player, DoorTrigger door, Func<bool> stairsReady) => walk.Start(player, door, stairsReady);

        public void StopWalking() => walk.Stop();

        public void EnterNow(FirstPersonController player, DoorTrigger door, Action bringDoor) => skip.Start(player, door, bringDoor, transform);

        private void Update()
        {
            skip.Tick(Time.unscaledDeltaTime, Room, this);
            walk.Tick(Time.deltaTime, Room, roomEntered, portal != null ? portal.RoomOffset : Vector3.zero);
        }

        private void LateUpdate()
        {
            MeshRenderer? screen = roomEntered && portal != null && HubView.Screen != null ? HubView.Screen : null;
            if (lobbyView != null && lobbyView.Screen != screen)
            {
                CloseLobbyView();
                if (roomEntered && portal != null)
                    portal.HubRoot.SetActive(false);
            }

            if (lobbyView == null && screen != null && hubSettings != null)
            {
                portal!.HubRoot.SetActive(true);
                lobbyView = new LobbyView(screen, portal.ScreenMaterial, portal.HubMask, hubSettings);
            }

            lobbyView?.Follow();
        }

        private void CloseLobbyView()
        {
            lobbyView?.Dispose();
            lobbyView = null;
        }

        public bool Open()
        {
            if (!roomEntered || portal == null)
                return false;

            portal.HubRoot.SetActive(true);
            portal.Wake();
            return true;
        }

        public void UnloadPendingRoom()
        {
            if (IsLoading)
                loadCancelled = true;
            else if (roomScene != null && portal != null && !portal.InRoom)
                UnloadRoom();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single)
                return;

            if (IsLoading)
                loadCancelled = true;

            walk.Stop();
            skip.Cancel();
            CloseLobbyView();
            Watch(null);
            deferredCameras.Clear();
            roomScene = null;
            onRoomUnloaded = null;
            roomEntered = false;
            hubSettings = null;
            PlayerScene.Pinned = null;
        }

        private static void HideHub()
        {
            GameObject player = GameObject.FindGameObjectWithTag(Tags.Player);
            if (player != null)
                player.SetActive(false);

            GameObject environment = GameObject.FindGameObjectWithTag(Tags.Environment);
            if (environment != null)
                environment.SetActive(false);
        }

        private IEnumerator LoadAdditiveScene(string sceneName, Vector3 position, Action? onLoaded, Action? onUnloaded)
        {
            IsLoading = true;
            loadCancelled = false;
            hubScene = SceneManager.GetActiveScene();

            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

            Scene loadedScene = SceneManager.GetSceneByName(sceneName);
            GameObject[] rootObjects = loadedScene.GetRootGameObjects();
            if (loadCancelled)
            {
                foreach (GameObject rootObject in rootObjects)
                    rootObject.SetActive(false);

                yield return SceneManager.UnloadSceneAsync(loadedScene);
                IsLoading = false;
                yield break;
            }

            GameObject root = Array.Find(rootObjects, rootObject => rootObject.name == SceneRootName);
            if (root == null)
            {
                HideHub();
                SceneManager.SetActiveScene(loadedScene);
            }
            else
            {
                root.transform.position = position;
                foreach (GameObject rootObject in rootObjects)
                    rootObject.transform.position += PendingRoomOffset;
                Physics.SyncTransforms();

                roomScene = sceneName;
                roomEntered = false;
                PlayerScene.Pinned = hubScene.name;
                onRoomUnloaded = onUnloaded;
                DeferUntilEntered(rootObjects);

                RenderSettingsSnapshot hub = RenderSettingsSnapshot.Capture();
                hubSettings = hub;
                SceneManager.SetActiveScene(loadedScene);
                RenderSettingsSnapshot room = RenderSettingsSnapshot.Capture();
                hub.Apply();

                Watch(FindAnyObjectByType<RoomPortal>());
                if (portal != null)
                    portal.Open(position + PendingRoomOffset, rootObjects, hub, room);
            }

            onLoaded?.Invoke();

            IsLoading = false;
        }

        private void Watch(RoomPortal? watched)
        {
            if (portal != null)
            {
                portal.Crossed -= OnCrossed;
                portal.Settled -= OnSettled;
            }

            portal = watched;
            if (portal != null)
            {
                portal.Crossed += OnCrossed;
                portal.Settled += OnSettled;
            }
        }

        private void OnCrossed(bool intoRoom)
        {
            PlayerScene.Pinned = intoRoom ? null : hubScene.name;
        }

        private void OnSettled(bool inRoom)
        {
            if (inRoom && !roomEntered && portal != null)
            {
                roomEntered = true;
                portal.Sleep();
                portal.HubRoot.SetActive(false);
                foreach (GameObject deferredCamera in deferredCameras)
                {
                    if (deferredCamera != null)
                        deferredCamera.SetActive(true);
                }

                deferredCameras.Clear();
            }
            else if (!inRoom && roomEntered)
                UnloadRoom();
        }

        private void UnloadRoom()
        {
            HubServices.UFeel.StopSpeech();
            string? scene = roomScene;
            Action? unloaded = onRoomUnloaded;
            if (portal != null)
                portal.Close();

            Watch(null);
            deferredCameras.Clear();
            roomScene = null;
            onRoomUnloaded = null;
            roomEntered = false;
            PlayerScene.Pinned = null;
            SceneManager.SetActiveScene(hubScene);
            hubSettings?.Apply();
            hubSettings = null;
            unloaded?.Invoke();
            if (scene != null)
                SceneManager.UnloadSceneAsync(scene);
        }

        private void DeferUntilEntered(GameObject[] rootObjects)
        {
            List<GameObject> roomPlayers = new();
            foreach (GameObject rootObject in rootObjects)
            {
                foreach (Transform child in rootObject.GetComponentsInChildren<Transform>())
                {
                    if (child.CompareTag(Tags.Player))
                        roomPlayers.Add(child.gameObject);
                    else if (child.TryGetComponent(out Camera _))
                        deferredCameras.Add(child.gameObject);
                }
            }

            foreach (GameObject roomPlayer in roomPlayers)
                roomPlayer.SetActive(false);

            foreach (GameObject deferredCamera in deferredCameras)
                deferredCamera.SetActive(false);
        }
    }
}
