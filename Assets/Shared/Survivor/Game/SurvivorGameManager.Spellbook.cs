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
            bool evolution = spellController.IsEvolution(spell.Id);
            if (!revealAll && !SurvivorMetaProgress.HasCast(spell.Id))
                return new SurvivorSpellbookEntry(spell.Id, name, RoleTitle(spell.Role), false, evolution, spell.IconColor, string.Empty, string.Empty, Array.Empty<(string, string)>(), Array.Empty<(string, string)>(), null, null);

            SurvivorSpellFacts facts = SurvivorSpellFacts.Of(spell);
            List<(string Value, string Unit)> figures = new();
            if (facts.Damage > 0f)
                figures.Add((Whole(facts.Damage), SurvivorLocalization.Text("damage", "dégâts")));

            if (facts.Healing > 0)
                figures.Add(($"+{facts.Healing.ToString(CultureInfo.InvariantCulture)}", SurvivorLocalization.Text("health", "vie")));

            figures.Add(($"{spell.CooldownSeconds.ToString("0.#", CultureInfo.InvariantCulture)}s", SurvivorLocalization.Text("cooldown", "recharge")));
            if (facts.Range > 0f)
                figures.Add((Whole(facts.Range), SurvivorLocalization.Text("range", "portée")));

            foreach (object effect in facts.Effects)
                figures.Add((SurvivorSpellFacts.EffectName(effect), string.Empty));

            return new SurvivorSpellbookEntry(
                spell.Id,
                name,
                RoleTitle(spell.Role),
                true,
                evolution,
                spell.IconColor,
                Phrase(spellController.SpokenPhrases(spell.Id)),
                spell.DescriptionFor(language),
                figures,
                new[]
                {
                    (Whole(SurvivorMetaProgress.CastsOf(spell.Id)), SurvivorLocalization.Text("casts", "lancers")),
                    (Whole(SurvivorMetaProgress.SpellKillsOf(spell.Id)), SurvivorLocalization.Text("kills", "éliminations")),
                },
                Link(spell, evolution, language, revealAll),
                () => new SurvivorSpellPreview(spell, ui));
        }

        private SurvivorSpellbookLink? Link(SurvivorSpellDefinition spell, bool evolution, SpeechLanguage language, bool revealAll)
        {
            foreach (SurvivorEvolutionDefinition definition in spellController.Evolutions)
            {
                if (definition.FirstSpell == null || definition.SecondSpell == null || definition.Evolved == null)
                    continue;

                if (evolution && definition.Evolved.Id == spell.Id)
                    return new SurvivorSpellbookLink(definition.FirstSpell.Id, definition.FirstSpell.DisplayNameFor(language), Known(definition.FirstSpell), definition.SecondSpell.Id, definition.SecondSpell.DisplayNameFor(language), Known(definition.SecondSpell));

                SurvivorSpellDefinition? partner = null;
                if (definition.FirstSpell.Id == spell.Id)
                    partner = definition.SecondSpell;
                else if (definition.SecondSpell.Id == spell.Id)
                    partner = definition.FirstSpell;

                if (partner != null)
                    return new SurvivorSpellbookLink(partner.Id, partner.DisplayNameFor(language), Known(partner), definition.Evolved.Id, definition.Evolved.DisplayNameFor(language), Known(definition.Evolved));
            }

            return null;

            bool Known(SurvivorSpellDefinition candidate) => revealAll || SurvivorMetaProgress.HasCast(candidate.Id);
        }
    }
}
