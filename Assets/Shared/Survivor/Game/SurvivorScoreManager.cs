using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorScoreManager
    {
        private const int PointsPerKill = 10;

        public float SurvivalTime { get; private set; }

        public int EnemiesDefeated { get; private set; }

        public int Score { get; private set; }

        public void BeginRun()
        {
            SurvivalTime = 0f;
            EnemiesDefeated = 0;
            Score = 0;
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaTime));

            SurvivalTime += deltaTime;
        }

        public void RegisterEnemyDefeated(float multiplier)
        {
            if (multiplier < 1f)
                throw new ArgumentOutOfRangeException(nameof(multiplier));

            EnemiesDefeated++;
            Score = checked(Score + (int)MathF.Round(PointsPerKill * multiplier));
        }

        public void Skip(float seconds)
        {
            SurvivorGuard.Positive(seconds, nameof(seconds));
            SurvivalTime += seconds;
        }

        public void AddBonus(int points)
        {
            SurvivorGuard.Positive(points, nameof(points));
            Score = checked(Score + points);
        }
    }
}
