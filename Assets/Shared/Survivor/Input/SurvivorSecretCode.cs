using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorSecretCode
    {
        private static readonly SurvivorCodeKey[] Sequence =
        {
            SurvivorCodeKey.Up, SurvivorCodeKey.Up, SurvivorCodeKey.Down, SurvivorCodeKey.Down,
            SurvivorCodeKey.Left, SurvivorCodeKey.Right, SurvivorCodeKey.Left, SurvivorCodeKey.Right,
            SurvivorCodeKey.B, SurvivorCodeKey.A,
        };

        private int progress;

        public bool Tick()
        {
            IHubKeys keys = HubServices.Keys;
            if (keys.Down(MenuKey.Up))
                return Feed(SurvivorCodeKey.Up);
            if (keys.Down(MenuKey.Down))
                return Feed(SurvivorCodeKey.Down);
            if (keys.Down(MenuKey.Left))
                return Feed(SurvivorCodeKey.Left);
            if (keys.Down(MenuKey.Right))
                return Feed(SurvivorCodeKey.Right);
            if (keys.LetterDown('b'))
                return Feed(SurvivorCodeKey.B);

            return keys.LetterDown('a') && Feed(SurvivorCodeKey.A);
        }

        public bool Feed(SurvivorCodeKey key)
        {
            if (key == Sequence[progress])
                progress++;
            else if (key == SurvivorCodeKey.Up)
                progress = progress == 2 ? 2 : 1;
            else
                progress = 0;

            if (progress < Sequence.Length)
                return false;

            progress = 0;
            return true;
        }
    }
}
