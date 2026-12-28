using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Horror
{
    public sealed class HushPlay
    {
        public const string SimulateArgument = "--horror-sim";
        public const string DebugArgument = "--horror-debug";

        private readonly SimulatedAffectSource simulated = new();
        private readonly HushDebugTools tools;
        private readonly HushOptionsScreen options;
        private readonly HushHud hud;
        private readonly HushBreathingView breathing;
        private readonly HushHidingView hiding;
        private readonly HushEndScreen end;
        private readonly HushDebugView debug;
        private readonly bool debugAvailable;
        private readonly HushPreview? preview;

        public HushPlay(IHushStage stage, IUiLayers layers, IAffectSource live, IReadOnlyList<string> arguments, bool isDebugBuild)
        {
            bool simulate = arguments.Contains(SimulateArgument);
            debugAvailable = isDebugBuild || arguments.Contains(DebugArgument);
            Game = new HushGame(stage, HushLevel.House, simulate ? simulated : live, new Random());
            hiding = new HushHidingView(layers);
            breathing = new HushBreathingView(layers);
            hud = new HushHud(layers);
            end = new HushEndScreen(layers);
            debug = new HushDebugView(layers);
            tools = new HushDebugTools(Game, simulated, live);
            options = new HushOptionsScreen(layers, tools);
            string? previewScreen = arguments.FirstOrDefault(argument => argument.StartsWith(HushPreview.Argument, StringComparison.Ordinal));
            if (previewScreen != null)
                preview = new HushPreview(previewScreen.Substring(HushPreview.Argument.Length));

            EyeControl.Reserve(this);
            Game.Caught += hud.Flash;
            Game.Session.ScareMeasured += debug.Measured;
        }

        public HushGame Game { get; }

        public HorrorAtmosphere Atmosphere => Game.Session.Atmosphere;

        public bool IsOver => end.IsShown;

        public float Dread => Game.Dread;

        public void Update(float deltaTime)
        {
            if (preview != null)
            {
                preview.Show(hud, breathing, hiding, end, deltaTime);
                return;
            }

            if (end.IsShown)
            {
                if (end.Update())
                    GameFlow.ReturnToHub();
                return;
            }

            options.Tick();
            if (options.IsOpen)
                return;

            IHubKeys keys = HubServices.Keys;
            if (debugAvailable && UiFocus.IsFree)
            {
                if (keys.Down(KeyAction.DebugOptions))
                {
                    options.Show();
                    return;
                }

                if (keys.Down(MenuKey.Debug))
                    debug.Toggle();
                tools.HandleKeys(keys);
            }

            Game.Tick(deltaTime, UiFocus.IsFree && keys.Down(KeyAction.Interact));
            if (Game.IsOver)
            {
                hud.Clear();
                debug.Hide();
                hiding.Update(null, false, deltaTime);
                breathing.Update(false, Game.Session.Breathing, deltaTime);
                end.Show(Game.Session);
                return;
            }

            HorrorSession session = Game.Session;
            bool guiding = session.Stage == HorrorStage.Prologue || session.Hiding != null;
            breathing.Update(guiding, session.Hiding?.Guide ?? session.Breathing, deltaTime);
            hiding.Update(session.Hiding, session.Sample.EyesClosed, deltaTime);
            hud.Update(Game, keys.Label(KeyAction.Interact), deltaTime);
            debug.Update(tools, deltaTime);
        }

        public void UpdatePhysics(float deltaTime)
        {
            if (!options.IsOpen && preview == null)
                Game.TickMonster(deltaTime);
        }

        public void Close()
        {
            EyeControl.Unreserve(this);
            Game.Caught -= hud.Flash;
            Game.Session.ScareMeasured -= debug.Measured;
            hud.Close();
            breathing.Close();
            hiding.Close();
            end.Close();
            debug.Close();
            options.Close();
        }
    }
}
