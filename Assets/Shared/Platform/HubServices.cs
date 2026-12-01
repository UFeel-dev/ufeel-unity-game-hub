namespace GameHub.Platform
{
    /// <summary>The engine parts the shared code uses. Each engine installs its own at startup.</summary>
    public static class HubServices
    {
        public static IPreferences Preferences { get; private set; } = new MemoryPreferences();

        public static IGameClock Clock { get; private set; } = new StopwatchClock();

        public static IHubLog Log { get; private set; } = new ConsoleLog();

        public static IUFeel UFeel { get; private set; } = new StoppedUFeel();

        public static IHubSounds Sounds { get; private set; } = new SilentSounds();

        public static IHubKeys Keys { get; private set; } = new NoKeys();

        public static IHubDisplay Display { get; private set; } = new NoDisplay();

        public static IHubFlow Flow { get; private set; } = new NoFlow();

        public static void Install(IPreferences preferences, IGameClock clock, IHubLog log, IUFeel ufeel, IHubSounds sounds, IHubKeys keys, IHubDisplay display, IHubFlow flow)
        {
            Preferences = preferences;
            Clock = clock;
            Log = log;
            UFeel = ufeel;
            Sounds = sounds;
            Keys = keys;
            Display = display;
            Flow = flow;
        }
    }
}
