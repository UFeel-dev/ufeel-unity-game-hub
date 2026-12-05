using System.Collections.Generic;

namespace GameHub.Survivor
{
    public static class SurvivorEvolutions
    {
        public static readonly IReadOnlyList<SurvivorEvolutionDefinition> All = new SurvivorEvolutionDefinition[]
        {
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.MeteorShower,
                SecondSpell = SurvivorSpells.Fireball,
                Evolved = SurvivorSpells.Armageddon,
            },
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.SlowTime,
                SecondSpell = SurvivorSpells.Blizzard,
                Evolved = SurvivorSpells.AbsoluteZero,
            },
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.BlackHole,
                SecondSpell = SurvivorSpells.ToxicCloud,
                Evolved = SurvivorSpells.PlagueVortex,
            },
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.Cleaver,
                SecondSpell = SurvivorSpells.Whirlwind,
                Evolved = SurvivorSpells.BladeCyclone,
            },
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.Decoy,
                SecondSpell = SurvivorSpells.ShadowStep,
                Evolved = SurvivorSpells.PhantomLegion,
            },
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.Leap,
                SecondSpell = SurvivorSpells.Shockwave,
                Evolved = SurvivorSpells.Earthshatter,
            },
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.Dash,
                SecondSpell = SurvivorSpells.Thrust,
                Evolved = SurvivorSpells.CometLance,
            },
            new SurvivorEvolutionDefinition
            {
                FirstSpell = SurvivorSpells.Scythe,
                SecondSpell = SurvivorSpells.Grapple,
                Evolved = SurvivorSpells.ReapersHarvest,
            },
        };
    }
}
