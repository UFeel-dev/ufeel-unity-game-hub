using System;
using GameHub.Platform;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

namespace GameHub.Common
{
    public static class UnityServices
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Install()
        {
            HubServices.Install(new Preferences(), new Clock(), new Log(), new UFeelPort(), new Sounds(), new Keys(), new Display(), new Flow());
            if (AutomatedRun.IsOn)
                Application.runInBackground = true;
            UFeelOverlay.ResetSession();
            UiFocus.Reset();
            PlayerScene.Reset();
        }

        public sealed class Preferences : IPreferences
        {
            public bool Has(string key) => PlayerPrefs.HasKey(key);

            public int GetInt(string key, int fallback) => PlayerPrefs.GetInt(key, fallback);

            public long GetLong(string key, long fallback) => long.TryParse(PlayerPrefs.GetString(key, string.Empty), out long value) ? value : fallback;

            public float GetFloat(string key, float fallback) => PlayerPrefs.GetFloat(key, fallback);

            public string GetString(string key, string fallback) => PlayerPrefs.GetString(key, fallback);

            public void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);

            public void SetLong(string key, long value) => PlayerPrefs.SetString(key, value.ToString(System.Globalization.CultureInfo.InvariantCulture));

            public void SetFloat(string key, float value) => PlayerPrefs.SetFloat(key, value);

            public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);

            public void Delete(string key) => PlayerPrefs.DeleteKey(key);

            public void Save() => PlayerPrefs.Save();
        }

        private sealed class Clock : IGameClock
        {
            public float UnscaledTime => Time.unscaledTime;

            public float ScaledTime => Time.time;

            public long Frame => Time.frameCount;

            public float TimeScale
            {
                get => Time.timeScale;
                set => Time.timeScale = value;
            }
        }

        private sealed class Log : IHubLog
        {
            public void Info(string message) => Debug.Log(message);

            public void Warning(string message) => Debug.LogWarning(message);

            public void Failure(string message) => Debug.LogError(message);

            public void Exception(Exception exception) => Debug.LogException(exception);
        }

        private sealed class Sounds : IHubSounds
        {
            public void Play(SoundCue cue) => GameSounds.Play(cue);

            public void SetVolumes(float master, float music, float effects) => GameAudio.SetVolumes(master, music, effects);
        }

        private sealed class Keys : IHubKeys
        {
            public bool IsCapturing
            {
                get => KeyBinds.IsCapturing;
                set => KeyBinds.IsCapturing = value;
            }

            public bool Down(KeyAction action) => KeyBinds.Down(action);

            public bool Held(KeyAction action) => KeyBinds.Held(action);

            public bool UsesGamepad => PadInput.IsActive;

            public PadStyle PadStyle => PadInput.Style;

            public string Label(KeyAction action) => KeyBinds.Label(action);

            public string KeyLabel(KeyAction action) => KeyBinds.KeyLabel(action);

            public string PadLabel(KeyAction action) => KeyBinds.PadLabel(action);

            public bool Down(MenuKey key)
            {
                bool keyDown = LayoutInput.GetKeyDown(Code(key)) || LayoutInput.GetKeyDown(SecondCode(key));
                return keyDown || (Button(key) is PadButton button && PadInput.Down(button)) || (key == MenuKey.Back && PadInput.Down(PadBindings.Pause));
            }

            public bool Held(MenuKey key)
            {
                bool keyHeld = key == MenuKey.Shift
                    ? LayoutInput.GetKey(KeyCode.LeftShift) || LayoutInput.GetKey(KeyCode.RightShift)
                    : LayoutInput.GetKey(Code(key));
                return keyHeld || (Button(key) is PadButton button && PadInput.Held(button));
            }

            public bool LetterDown(char letter) => LayoutInput.GetKeyDown((KeyCode)char.ToLowerInvariant(letter));

            public string TypedText => Input.inputString;

            public KeyBindResult? BindPressedKey(KeyAction action)
            {
                Key key = PressedKey();
                if (key == Key.None)
                    return null;

                return KeyBinds.IsReserved(key)
                    ? new KeyBindResult(KeyBinds.KeyLabel(key), true, null)
                    : new KeyBindResult(KeyBinds.KeyLabel(key), false, KeyBinds.Set(action, key));
            }

            public void ResetBindings() => KeyBinds.Reset();

            private static Key PressedKey()
            {
                Keyboard? keyboard = Keyboard.current;
                if (keyboard == null)
                    return Key.None;

                foreach (KeyControl control in keyboard.allKeys)
                {
                    if (control != null && control.wasPressedThisFrame)
                        return control.keyCode;
                }

                return Key.None;
            }

            private static KeyCode Code(MenuKey key)
            {
                return key switch
                {
                    MenuKey.Confirm => KeyCode.Return,
                    MenuKey.Back or MenuKey.Pause => KeyCode.Escape,
                    MenuKey.Up => KeyCode.UpArrow,
                    MenuKey.Down => KeyCode.DownArrow,
                    MenuKey.Left => KeyCode.LeftArrow,
                    MenuKey.Right => KeyCode.RightArrow,
                    MenuKey.Debug => KeyCode.F9,
                    MenuKey.Tab => KeyCode.Tab,
                    MenuKey.Space => KeyCode.Space,
                    MenuKey.Reset => KeyCode.R,
                    MenuKey.Options => KeyCode.O,
                    MenuKey.Clear => KeyCode.Backspace,
                    MenuKey.PageUp => KeyCode.PageUp,
                    MenuKey.PageDown => KeyCode.PageDown,
                    MenuKey.Minus => KeyCode.Minus,
                    MenuKey.Plus => KeyCode.Equals,
                    MenuKey.Shift => KeyCode.LeftShift,
                    _ => KeyCode.None,
                };
            }

            private static KeyCode SecondCode(MenuKey key)
            {
                return key switch
                {
                    MenuKey.Confirm => KeyCode.KeypadEnter,
                    MenuKey.Clear => KeyCode.Delete,
                    MenuKey.Minus => KeyCode.KeypadMinus,
                    MenuKey.Plus => KeyCode.KeypadPlus,
                    _ => KeyCode.None,
                };
            }

            private static PadButton? Button(MenuKey key)
            {
                return key switch
                {
                    MenuKey.Confirm => PadBindings.Confirm,
                    MenuKey.Back => PadBindings.Back,
                    MenuKey.Pause => PadBindings.Pause,
                    MenuKey.Up => PadButton.Up,
                    MenuKey.Down => PadButton.Down,
                    MenuKey.Left => PadButton.Left,
                    MenuKey.Right => PadButton.Right,
                    MenuKey.Shift => PadBindings.Fine,
                    MenuKey.Reset => PadBindings.Reset,
                    MenuKey.Tab => PadBindings.NextTab,
                    MenuKey.PreviousTab => PadBindings.PreviousTab,
                    MenuKey.Options => PadBindings.Options,
                    MenuKey.Clear => PadBindings.Clear,
                    _ => null,
                };
            }
        }

        private sealed class Display : IHubDisplay
        {
            public bool IsFullscreen => Screen.fullScreen;

            public void Apply(bool fullscreen, bool vsync)
            {
                QualitySettings.vSyncCount = vsync ? 1 : 0;
                FullScreenMode mode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
                if (Screen.fullScreenMode != mode)
                    Screen.fullScreenMode = mode;
            }
        }

        private sealed class Flow : IHubFlow
        {
            public string LoadedScene => SceneManager.GetActiveScene().name;

            public void LoadHub() => SceneManager.LoadScene(SceneNames.Hub);

            public void Quit()
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }
    }
}
