namespace GameHub.RhythmGame
{
    public sealed class RhythmSounds
    {
        private readonly IRhythmHost host;

        public RhythmSounds(IRhythmHost host)
        {
            this.host = host;
        }

        public void Move() => host.Beep(1.8f, 0.05f);

        public void Confirm() => host.Beep(1.3f, 0.12f);

        public void Back() => host.Beep(0.9f, 0.08f);

        public void Flatline() => host.Flatline(0.6f);
    }
}
