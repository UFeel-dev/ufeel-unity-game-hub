using UnityEngine;

namespace GameHub.Common
{
    [DefaultExecutionOrder(AfterEscapeHandlers)]
    public class PauseMenu : MonoBehaviour
    {
        private const int AfterEscapeHandlers = 1000;

        private readonly PointerInput mouse = new();

        private PauseScreen screen;

        private void Awake()
        {
            RectTransform canvas = UiCanvas.Create("Pause", transform, UiCanvas.PauseOrder);
            screen = new PauseScreen(new UnityHubUi(UiKit.Shared, canvas));
        }

        private void OnDestroy()
        {
            screen.Close();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (!focus && !GamePause.HandleFocusLost())
                screen.OnFocusLost();
        }

        private void Update()
        {
            mouse.Tick();
            screen.Tick(Time.unscaledDeltaTime, mouse);
        }
    }
}
