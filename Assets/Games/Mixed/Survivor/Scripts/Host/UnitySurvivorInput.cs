using GameHub.Common;
using UnityEngine.InputSystem;
using NumericsVector2 = System.Numerics.Vector2;

namespace GameHub.Survivor
{
    public sealed class UnitySurvivorInput : ISurvivorInput
    {
        public NumericsVector2 Corner { get; set; }

        public NumericsVector2 MouseWorld
        {
            get
            {
                Mouse? mouse = Mouse.current;
                if (mouse == null)
                    return Corner + (UiCanvas.Size.ToNumerics() / 2f);

                UnityEngine.Vector2 pixel = mouse.position.ReadValue();
                return Corner + (new NumericsVector2(pixel.x, UnityEngine.Screen.height - pixel.y) / UiCanvas.PixelScale);
            }
        }

        public NumericsVector2 ScreenToWorld(float x, float y) => Corner + (UiCanvas.Size.ToNumerics() * new NumericsVector2(x, y));

        public NumericsVector2 WorldToScreen(NumericsVector2 world) => world - Corner;

        public void ShowCursor(bool visible) => PointerInput.ShowCursor(visible);
    }
}
