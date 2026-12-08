using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorRunProgression
    {
        public int Level { get; private set; } = 1;

        public int Experience { get; private set; }

        public int ExperienceToNextLevel => 5 + ((Level - 1) * 2);

        public void Reset()
        {
            Level = 1;
            Experience = 0;
        }

        public int AddExperience(int amount)
        {
            SurvivorGuard.Positive(amount, nameof(amount));

            Experience += amount;
            int levelsGained = 0;
            while (Experience >= ExperienceToNextLevel)
            {
                Experience -= ExperienceToNextLevel;
                Level++;
                levelsGained++;
            }

            return levelsGained;
        }
    }
}
