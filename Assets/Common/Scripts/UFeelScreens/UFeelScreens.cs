using System.IO;
using GameHub.Sessions;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class UFeelScreens : MonoBehaviour
    {
        private static UFeelScreens? instance;

        private readonly PointerInput mouse = new();
        private SessionRecorder recorder;
        private UFeelOverlay overlay;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (instance == null)
                new GameObject(nameof(UFeelScreens)).AddComponent<UFeelScreens>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            recorder = new SessionRecorder(Path.Combine(Application.persistentDataPath, "Sessions"));

            UiKit kit = UiKit.Shared;
            RectTransform canvas = UiCanvas.Create("UFeelScreens", transform, UiCanvas.SystemOrder);
            overlay = new UFeelOverlay(new UnityHubUi(kit, canvas), new UnityUFeelViews(kit, canvas));
            overlay.Start();
        }

        private void OnDestroy()
        {
            if (instance != this)
                return;

            recorder.Finish();
            overlay.Stop();
            instance = null;
        }

        private void Update()
        {
            if (instance != this)
                return;

            mouse.Tick();
            recorder.Tick();
            overlay.Tick(Time.unscaledDeltaTime, mouse);
        }

        private void OnApplicationQuit()
        {
            if (instance == this)
                recorder.Finish();
        }
    }
}
