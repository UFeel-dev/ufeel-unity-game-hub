using System.Collections.Generic;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Horror
{
    public sealed class HushDebugTools
    {
        public static readonly (string Name, float Tension, float Valence)[] Moods =
        {
            ("Calm", 0f, 0f),
            ("Uneasy", 0.35f, -0.2f),
            ("Afraid", 0.7f, -0.6f),
            ("Panic", 1f, -0.9f),
            ("Amused", 0.45f, 0.9f),
        };

        public static readonly (KeyAction Key, ScareKind Kind)[] ScareKeys =
        {
            (KeyAction.HushScareNoise, ScareKind.Sound),
            (KeyAction.HushScareLights, ScareKind.Lights),
            (KeyAction.HushScareApparition, ScareKind.Apparition),
            (KeyAction.HushScareChase, ScareKind.Chase),
        };

        private readonly IAffectSource live;

        public HushDebugTools(HushGame game, SimulatedAffectSource simulated, IAffectSource live)
        {
            Game = game;
            Simulated = simulated;
            this.live = live;
        }

        public HushGame Game { get; }

        public SimulatedAffectSource Simulated { get; }

        public bool KeysEnabled { get; set; }

        public int Mood { get; private set; }

        public string MoodName => Moods[Mood].Name;

        public bool IsSimulated => Game.Session.Source.IsSimulated;

        public void SetMood(int mood)
        {
            Mood = ((mood % Moods.Length) + Moods.Length) % Moods.Length;
            Simulated.Tension = Moods[Mood].Tension;
            Simulated.Valence = Moods[Mood].Valence;
            Game.Session.Source = Simulated;
        }

        public void ToggleSource() => Game.Session.Source = IsSimulated ? live : Simulated;

        public void HandleKeys(IHubKeys keys)
        {
            if (!KeysEnabled)
                return;

            if (keys.Down(KeyAction.HushPreset))
                SetMood(Mood + 1);
            if (keys.Down(KeyAction.HushStartle))
                Simulated.Startle();
            if (keys.Down(KeyAction.HushSkip))
                Game.Skip();
            if (keys.Down(KeyAction.HushFreeze))
                Game.MonsterFrozen = !Game.MonsterFrozen;

            foreach ((KeyAction key, ScareKind kind) in ScareKeys)
            {
                if (keys.Down(key))
                    Game.Session.ForceScare(kind);
            }
        }

        public string KeyLegend(IHubKeys keys)
        {
            List<string> parts = new() { $"{keys.Label(KeyAction.DebugOptions)} Options" };
            if (!KeysEnabled)
                return parts[0];

            parts.Add($"{keys.Label(KeyAction.HushPreset)} Mood");
            parts.Add($"{keys.Label(KeyAction.HushStartle)} Startle");
            parts.Add($"{keys.Label(KeyAction.HushSkip)} Next step");
            parts.Add($"{keys.Label(KeyAction.HushFreeze)} Freeze");
            foreach ((KeyAction key, ScareKind kind) in ScareKeys)
                parts.Add($"{keys.Label(key)} {HorrorSession.ScareLabel(kind)}");
            return string.Join("   ", parts);
        }
    }
}
