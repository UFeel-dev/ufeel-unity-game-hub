using GameHub.Common;

namespace GameHub.Hub
{
    public enum DoorSkipStep
    {
        None,
        BringDoor,
        Open,
        Place,
    }

    public sealed class DoorSkip
    {
        private const float FadeSeconds = 0.25f;
        private const float SettleSeconds = 0.2f;
        private const float MaxFrame = 1f / 30f;

        private readonly Fader fader = new();
        private Phase phase;
        private float settle;

        private enum Phase
        {
            Idle,
            Covering,
            Bringing,
            Loading,
            Settling,
        }

        public bool IsActive => phase != Phase.Idle;

        public float Cover => fader.Value;

        public void Start()
        {
            phase = Phase.Covering;
            fader.To(true, FadeSeconds);
        }

        public void Cancel()
        {
            phase = Phase.Idle;
            fader.To(false, 0f);
        }

        public DoorSkipStep Tick(float deltaTime, RoomState room)
        {
            float step = deltaTime < MaxFrame ? deltaTime : MaxFrame;
            fader.Tick(step);
            switch (phase)
            {
                case Phase.Covering when fader.Value >= 1f:
                    phase = Phase.Bringing;
                    return DoorSkipStep.BringDoor;
                case Phase.Bringing when room == RoomState.Closed:
                    phase = Phase.Loading;
                    return DoorSkipStep.Open;
                case Phase.Bringing when room == RoomState.Open:
                case Phase.Loading when room == RoomState.Open:
                    Settle();
                    return DoorSkipStep.Place;
                case Phase.Loading when room == RoomState.Closed:
                    Settle();
                    break;
                case Phase.Settling:
                    settle -= step;
                    if (settle <= 0f)
                    {
                        phase = Phase.Idle;
                        fader.To(false, FadeSeconds);
                    }

                    break;
            }

            return DoorSkipStep.None;
        }

        private void Settle()
        {
            phase = Phase.Settling;
            settle = SettleSeconds;
        }
    }
}
