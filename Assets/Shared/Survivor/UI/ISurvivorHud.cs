using GameHub.Common;

namespace GameHub.Survivor
{
    public interface ISurvivorHud
    {
        void SetBoss(string? name, float healthRatio);

        void SetVisible(bool visible);

        void RefreshLanguage();

        void Tick(float deltaTime);

        void SetCombo(int count);

        void ShowBanner(string text, Rgba color);

        void SetTarget(SurvivorEnemyBase? target);

        void SetGaze((float X, float Y)? gazePoint, bool steering, float deltaTime);

        void SetGazeGrid(bool visible, int column, int row);

        void SetControlMode(bool mouseControl);

        void SetVoiceInput(bool enabled);

        void SetStats(float survivalTime, int score, int health, int maxHealth);

        void SetProgression(int level, int experience, int experienceToNextLevel);

        void SetWave(float survivalTime, SurvivorWaveEvent waveEvent);

        void SetSpellCooldown(string spellId, float remaining, float duration);

        void FlashSpell(string spellId);

        void SetSpellLevel(string spellId, int level);
    }
}
