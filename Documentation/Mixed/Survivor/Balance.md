# Survivor balance

> [<- Survivor](README.md)

The numbers every Survivor spell, enemy, stage and upgrade is tuned against. `m` is the minute of the stage.

## Voice economy

Every cast costs one utterance. A practiced player manages about one cast every 1.3 s, so the voice, not the cooldowns, limits damage.

- A base cooldown is at least 1.5 s. After levels and Quick thinking it never goes below 1 s.
- A spell is valued per cast, not per second. A long cooldown buys a bigger cast.

## Spell budget

The budget of one level 1 cast is the damage it deals to a standard pack of 6 enemies within 200 px of the target.

`budget(C) = 5 * (C / 1.5) ^ 0.65` HP, for a base cooldown of `C` seconds.

| Cooldown | 1.5 s | 2.5 s | 6 s | 9 s | 12 s | 15 s | 20 s |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Budget | 5 | 7 | 12 | 16 | 19 | 22 | 27 |

Enemies hit per cast, by shape:

- single target 1
- area under 100 px 3
- area of 100 to 200 px 6
- larger area 10
- chain lightning 1 per jump

Damage over time counts in full.

| Role | Share of the budget as damage | The rest is worth |
| --- | --- | --- |
| Damage | 100% | - |
| Area | 100% | - |
| Control | 40% | the status |
| Mobility | 30% | the move and its invulnerability |
| Defense | 0% | the shield, heal or buff |

## Level scaling

Each level above 1 multiplies the cooldown by 0.92, so level 5 has 72% of the base cooldown. The rest depends on the role. Spells that deal no damage, such as Confusion, Silence, Slow Time, Dash and Teleport, skip the damage bonus.

| Role | Damage per level | Area per level | Effect per level |
| --- | --- | --- | --- |
| Damage | +30% | +5% | - |
| Area | +20% | +10% | - |
| Control | +10% | +8% | status duration +15% |
| Mobility | +15% | - | distance +8% |
| Defense | - | - | amount and duration +20% |

## Enemies

`stat = tier base * stage multiplier * curve(m)`

- Health curve `h(m) = 1 + 0.15 * m + 0.02 * m^2`, so x2.25 at 5 min and x4.5 at 10 min. The Rift grows slower, with 0.01 instead of 0.02.
- Contact damage `round(tier damage * (1 + 0.1 * m))`, so 1 becomes 2 at 5 min.
- Speed +1.5% per minute, up to +15%.

| Tier | Health | Damage | Speed | XP | Example |
| --- | --- | --- | --- | --- | --- |
| Fodder | 2 | 1 | 100 | 1 | Chaser, bat, slime piece |
| Regular | 6 | 1 | 85 | 2 | Brute, spitter, shield-bearer |
| Heavy | 16 | 2 | 65 | 5 | Big chaser, necromancer |
| Elite | base mob x4 | base mob +1 | base mob x1.15 | base mob x5 | Any mob with a modifier, drops a chest |
| Boss | 600 | 2 | - | 50 | One per stage, scaled by the stage multipliers only |

| Stage | Health | Damage |
| --- | --- | --- |
| Verdant Grove | x1 | x1 |
| Ember Wastes | x1.7 | x1.25 |
| Hollow Crypt | x2.6 | x1.5 |
| Rift | x2.6, +8% per minute after 10 min | x1.5 |

## Time to kill

Casts of a typical damage spell at the level a player usually has by then.

| Tier | 1 min | 5 min | 10 min |
| --- | --- | --- | --- |
| Fodder | 1 | 1 | 1 |
| Regular | 2 | 2 to 3 | 3 |
| Heavy | 4 | 4 to 6 | 5 to 6 |
| Elite | - | about 10 s of focus | 10 to 12 s |
| Boss | - | - | 60 to 90 s |

Expected damage multiplier: x1 at 1 min, x1.8 at 5 min (main spell level 3, one damage upgrade), x3.2 at 10 min (level 5, three damage upgrades).

## Pressure

| Minute | 0 | 1 | 3 | 5 | 8 | 10 |
| --- | --- | --- | --- | --- | --- | --- |
| Enemies alive | 0 | 8 | 25 | 40 | 60 | boss + 30 |

- Waves last 45 s with a 5 s break. A horde moment near the end of a wave doubles spawns for 8 s.
- An elite wave comes at the middle of the stage. The boss warning comes 10 s before the boss.
- The enemy cap is 80, and 120 during a horde.

## Statuses

| Status | Effect | Stacking | Elites | Bosses |
| --- | --- | --- | --- | --- |
| Burn | 1 damage per s for 3 s, blocks regeneration | refreshes | full | full |
| Poison | 1 damage per s per stack for 4 s | up to 3 stacks | full | full |
| Bleed | 1 damage per s, 2 while moving, 4 s | refreshes | full | full |
| Chill | -55% speed for 1.3 s, the third chill within it freezes for 1 s | 3 then freeze | half | no freeze |
| Stun | no movement or attack for 1.2 s | refreshes | half | quarter |
| Mark | +50% damage taken for 5 s | refreshes | full | full |
| Corrosion | -2 armor for 6 s | refreshes | full | full |
| Confusion | attacks the nearest enemy that is not confused, 4 s | refreshes | half | immune |
| Silence | no attacks, 4 s | refreshes | half | immune |
| Time slow | -70% speed for 4 s | refreshes | full | half |

Damage over time scales with the caster's damage multiplier when applied.

## Player

- 5 health, Vitality adds 1 up to 10. A heart heals 1. Hits leave 0.85 s of invulnerability.
- Level `L` needs `5 + 2 * (L - 1)` XP. Target 3 level-ups per minute for the first 3 minutes, then 1.5.
- Caps per run: move speed +100%, cooldown -50%, pickup range and orb pull +200%, area +200%, projectile speed +200%, piercing 5, critical chance 30%. Damage has no cap.

## Evolutions

- Cooldown is 1.2 times the longer base cooldown of the pair.
- A cast is worth 2.5 times the sum of both spells' level 5 budgets.

## Meta progression

All permanent upgrades together add at most 30% power. Verdant Grove stays winnable without them, and later stages expect some.
