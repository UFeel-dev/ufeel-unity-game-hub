using System;
using System.Globalization;
using GameHub.Common;
using GameHub.Platform;
using UnityEngine;
using NumericsVector2 = System.Numerics.Vector2;

namespace GameHub.Survivor
{
    public sealed class SurvivorHost : MonoBehaviour
    {
        private const int WorldOrder = UiCanvas.GameOrder - 2;

        private SurvivorWorld world = null!;
        private SurvivorGameManager game = null!;
        private UnitySurvivorCanvas canvas = null!;
        private UnitySurvivorInput input = null!;
        private UnitySurvivorAudio sounds = null!;
        private NumericsVector2 focus;

        private void Awake()
        {
            UiKit kit = UiKit.Shared;
            sounds = gameObject.AddComponent<UnitySurvivorAudio>();
            RectTransform layer = UiCanvas.Create("SurvivorWorld", transform, WorldOrder, false);
            RectTransform area = UiKit.NewRect("World", layer);
            UiLayout.Stretch(area);
            canvas = new UnitySurvivorCanvas(area, kit);
            input = new UnitySurvivorInput();
            world = new SurvivorWorld(sounds, input);
            SurvivorLaunch launch = new(Environment.GetCommandLineArgs(), Debug.isDebugBuild, HubServices.Flow.IsInHub)
            {
                EngineStats = () => string.Format(CultureInfo.InvariantCulture, "frame {0:0.00} ms", Time.unscaledDeltaTime * 1000f),
            };
            game = world.Add(new SurvivorGameManager(launch, new SurvivorUi(new UnitySurvivorUiBackend(kit, transform), world.Sounds)));
            GamePause.UseCustomPause(game.OnFocusLost);
        }

        private void OnDestroy()
        {
            GamePause.ReleaseCustomPause(game.OnFocusLost);
            world.Clear(_ => true);
        }

        private void Update()
        {
            world.Tick(Time.deltaTime, Time.unscaledDeltaTime);
            if (world.Player is SurvivorPlayerController player)
                focus = player.Position + world.CameraOffset;

            NumericsVector2 size = UiCanvas.Size.ToNumerics();
            NumericsVector2 corner = focus - (size / 2f);
            input.Corner = corner;
            sounds.Listener = focus;
            sounds.ViewWidth = size.X;
            canvas.View = new SurvivorRect(corner, size);
            canvas.Begin();
            canvas.PushTransform(-corner, 0f, NumericsVector2.One);
            world.Draw(canvas);
            canvas.PopTransform();
            canvas.End();
        }
    }
}
