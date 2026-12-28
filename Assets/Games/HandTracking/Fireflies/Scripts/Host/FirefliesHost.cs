using System;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Fireflies
{
    public sealed class FirefliesHost : MonoBehaviour
    {
        private FirefliesGame game = null!;

        private void Awake() => game = new FirefliesGame(new UnityUiLayers(UiKit.Shared, transform), PointerInput.ShowCursor, Environment.TickCount);

        private void OnDestroy() => game.Close();

        private void Update() => game.Tick(Time.deltaTime, Time.unscaledDeltaTime);
    }
}
