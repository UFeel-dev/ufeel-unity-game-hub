using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private static readonly SurvivorSpellRole[] SpellbookRoles = (SurvivorSpellRole[])Enum.GetValues(typeof(SurvivorSpellRole));

        private void OpenSpellbook(Action back, bool revealAll = false, int page = 0)
        {
            ISurvivorSpellbookScreen screen = ui.Spellbook(SpellbookPages(revealAll), page);
            OpenScreen(screen, _ => back());
            reopenScreen = () => OpenSpellbook(back, revealAll, screen.Page);
        }

        private string SpellbookProgress()
        {
            int known = spellController.SpellDefinitions.Count(spell => SurvivorMetaProgress.HasCast(spell.Id));
            return $"{known.ToString(CultureInfo.InvariantCulture)}/{spellController.SpellDefinitions.Count.ToString(CultureInfo.InvariantCulture)}";
        }

        private string LearnAllSpells()
        {
            SurvivorMetaProgress.RecordSpells(spellController.SpellDefinitions.Select(spell => (spell.Id, 0, 0)));
            return "Every spell learned";
        }

        private List<SurvivorSpellbookPage> SpellbookPages(bool revealAll)
        {
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            List<SurvivorSpellDefinition> spells = spellController.SpellDefinitions.ToList();
            List<SurvivorSpellbookPage> pages = new();
            foreach (SurvivorSpellRole role in SpellbookRoles)
            {
                List<SurvivorSpellbookEntry> entries = spells
                    .Where(spell => spell.Role == role && !spellController.IsEvolution(spell.Id))
                    .Select(spell => SpellEntry(spell, language, revealAll))
                    .ToList();
                if (entries.Count > 0)
                    pages.Add(new SurvivorSpellbookPage(RoleTitle(role), entries));
            }

            List<SurvivorSpellbookEntry> evolutions = spells.Where(spell => spellController.IsEvolution(spell.Id)).Select(spell => SpellEntry(spell, language, revealAll)).ToList();
            pages.Add(new SurvivorSpellbookPage(SurvivorLocalization.Text("Evolutions", "Évolutions"), evolutions));
            return pages;
        }

        private static string RoleTitle(SurvivorSpellRole role)
        {
            return role switch
            {
                SurvivorSpellRole.Damage => SurvivorLocalization.Text("Damage", "Dégâts"),
                SurvivorSpellRole.Area => SurvivorLocalization.Text("Area", "Zone"),
                SurvivorSpellRole.Control => SurvivorLocalization.Text("Control", "Contrôle"),
                SurvivorSpellRole.Mobility => SurvivorLocalization.Text("Mobility", "Mobilité"),
                _ => SurvivorLocalization.Text("Defense", "Défense"),
            };
        }

        private static string Phrase(IReadOnlyList<string> phrases) => phrases.Count > 0 ? phrases[0] : string.Empty;

        private SurvivorSpellbookEntry SpellEntry(SurvivorSpellDefinition spell, SpeechLanguage language, bool revealAll)
        {
            string name = spell.DisplayNameFor(language);
            if (!revealAll && !SurvivorMetaProgress.HasCast(spell.Id))
                return new SurvivorSpellbookEntry(name, false, spell.IconColor, string.Empty, string.Empty, string.Empty, string.Empty, Array.Empty<(string, string, Rgba)>(), null);

            bool evolution = spellController.IsEvolution(spell.Id);
            SurvivorSpellFacts facts = SurvivorSpellFacts.Of(spell);
            List<(string Caption, string Value, Rgba Tint)> tiles = new()
            {
                (SurvivorLocalization.Text("Damage", "Dégâts"), facts.Damage > 0f ? Whole(facts.Damage) : "-", UiPalette.Danger),
                (SurvivorLocalization.Text("Cooldown", "Recharge"), $"{spell.CooldownSeconds.ToString("0.#", CultureInfo.InvariantCulture)}s", UiPalette.Accent),
                (SurvivorLocalization.Text("Range", "Portée"), facts.Range > 0f ? Whole(facts.Range) : "-", UiPalette.Text),
                (SurvivorLocalization.Text("Casts", "Lancers"), Whole(SurvivorMetaProgress.CastsOf(spell.Id)), UiPalette.Text),
                (SurvivorLocalization.Text("Kills", "Éliminations"), Whole(SurvivorMetaProgress.SpellKillsOf(spell.Id)), UiPalette.Warning),
            };
            string pair = string.Empty;
            if (evolution && spellController.Evolutions.FirstOrDefault(candidate => candidate.Evolved?.Id == spell.Id) is SurvivorEvolutionDefinition definition)
                pair = $"{definition.FirstSpell!.DisplayNameFor(language)} + {definition.SecondSpell!.DisplayNameFor(language)}";

            return new SurvivorSpellbookEntry(
                name,
                true,
                spell.IconColor,
                Phrase(spellController.SpokenPhrases(spell.Id)),
                spell.DescriptionFor(language),
                string.Join(", ", facts.Effects.Select(SurvivorSpellFacts.EffectName)),
                pair,
                tiles,
                () => new SurvivorSpellPreview(spell, evolution, ui));
        }
    }
}
