using System;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Semaphore
{
    public sealed class SemaphoreHost : MonoBehaviour
    {
        private SemaphoreGame game = null!;

        private void Awake() => game = new SemaphoreGame(new UnityUiLayers(UiKit.Shared, transform), PointerInput.ShowCursor, Environment.TickCount);

        private void OnDestroy() => game.Close();

        private void Update() => game.Tick(Time.deltaTime, Time.unscaledDeltaTime);
    }
}
