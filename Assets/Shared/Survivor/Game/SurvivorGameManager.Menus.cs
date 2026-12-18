using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Survivor
{
    public sealed partial class SurvivorGameManager
    {
        private static readonly Vector2 StageMenuSize = new(1240f, 720f);
        private static readonly Vector2 ShopSize = new(1760f, 980f);
        private static readonly int[] RunMenuGroups = { 2, 3, 3 };
        private const string DialMenuKey = "Survivor.DialMenu";

        private readonly SurvivorSecretCode secretCode = new();
        private ISurvivorMenuScreen? runMenu;
        private Func<(string Heading, string Primary, string Details)>? runMenuTexts;

        private void OpenMainMenu()
        {
            OpenRunMenu(() => ("Survivor", SurvivorLocalization.Text("Start", "Démarrer"), SurvivorLocalization.BestLine()));
        }

        private void OpenRunMenu(Func<(string Heading, string Primary, string Details)> texts, int selected = 0)
        {
            (string heading, string primary, string details) = texts();
            MenuEntry[] entries =
            {
                new(primary),
                new(SurvivorLocalization.Text("Stage", "Niveau"), StageName(stage)),
                new(SurvivorLocalization.Text("Upgrades", "Améliorations"), SurvivorMetaProgress.Essence.ToString(CultureInfo.InvariantCulture)),
                new(SurvivorLocalization.Text("Bestiary", "Bestiaire"), BestiaryProgress()),
                new(SurvivorLocalization.Text("Spellbook", "Grimoire"), SpellbookProgress()),
                new(SettingsText()),
                new(SurvivorLocalization.Text("Hub", "Accueil")),
                new(ExitText()),
            };
            ISurvivorMenuScreen menu = HubServices.Preferences.GetInt(DialMenuKey, 0) == 1
                ? ui.Dial(heading, details, entries, 6, selected, 2)
                : ui.MainMenu(heading, details, entries, RunMenuGroups, 6, selected, 2);
            OpenScreen(menu, selection =>
            {
                switch (selection)
                {
                    case 0:
                        CloseScreen();
                        StartGame();
                        break;
                    case 1:
                        OpenStageSelect(() => OpenRunMenu(texts, 1));
                        break;
                    case 2:
                        OpenShop(() => OpenRunMenu(texts, 2));
                        break;
                    case 3:
                        OpenBestiary(() => OpenRunMenu(texts, 3));
                        break;
                    case 4:
                        OpenSpellbook(() => OpenRunMenu(texts, 4));
                        break;
                    case 5:
                        OpenScreen(ui.Settings(), _ => OpenRunMenu(texts, 5));
                        break;
                    case 6:
                        CloseScreen();
                        LeaveToHub();
                        break;
                    default:
                        CloseScreen();
                        ExitGame();
                        break;
                }
            });
            reopenScreen = () => OpenRunMenu(texts, menu.Selected);
            runMenu = menu;
            runMenuTexts = texts;
        }

        private bool TrySwapRunMenu()
        {
            if (activeScreen is not ISurvivorMenuScreen menu || menu != runMenu || !secretCode.Tick())
                return false;

            HubServices.Preferences.SetInt(DialMenuKey, HubServices.Preferences.GetInt(DialMenuKey, 0) == 1 ? 0 : 1);
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            OpenRunMenu(runMenuTexts!, menu.Selected);
            return true;
        }

        private static string StageName(SurvivorStageDefinition definition)
        {
            return definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage);
        }

        private static string EssenceText()
        {
            return $"{SurvivorMetaProgress.Essence.ToString(CultureInfo.InvariantCulture)} essence";
        }

        private void OpenStageSelect(Action back)
        {
            TableColumn[] columns =
            {
                new(SurvivorLocalization.Text("Stage", "Niveau"), Weight: 1.3f),
                new("Boss", Weight: 1f),
                new(SurvivorLocalization.Text("Length", "Durée"), 140f),
                new(SurvivorLocalization.Text("Enemy health", "Vie ennemie"), 180f, Align: TextAlign.Center),
                new(string.Empty, Weight: 1f),
            };
            List<TableRow> rows = new();
            foreach (SurvivorStageDefinition candidate in SurvivorStages.All)
                rows.Add(StageRow(candidate));

            int selected = Math.Max(0, IndexOf(SurvivorStages.All, stage));
            ISurvivorTableScreen screen = ui.Table(
                SurvivorLocalization.Text("Stage", "Niveau"),
                columns,
                rows,
                selected,
                SurvivorLocalization.Text("Choose", "Choisir"),
                StageMenuSize);
            OpenScreen(screen, selection =>
            {
                if (selection == ISurvivorTableScreen.Back)
                {
                    back();
                    return;
                }

                SurvivorStageDefinition chosen = SurvivorStages.All[selection];
                if (!SurvivorMetaProgress.IsUnlocked(chosen))
                {
                    World.Sounds.Denied();
                    return;
                }

                HubServices.Sounds.Play(SoundCue.MenuConfirm);
                SelectStage(chosen);
                SurvivorMetaProgress.LastStage = chosen.Id;
                back();
            });
            reopenScreen = () => OpenStageSelect(back);
        }

        private static int IndexOf<T>(IReadOnlyList<T> list, T item)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(list[i], item))
                    return i;
            }

            return -1;
        }

        private TableRow StageRow(SurvivorStageDefinition candidate)
        {
            bool unlocked = SurvivorMetaProgress.IsUnlocked(candidate);
            bool cleared = SurvivorMetaProgress.IsCleared(candidate.Id);
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            string bossName = candidate.Endless
                ? SurvivorLocalization.Text($"Every {candidate.BossInterval / 60f:0} min", $"Toutes les {candidate.BossInterval / 60f:0} min")
                : candidate.Boss?.DisplayNameFor(language) ?? "-";
            string length = candidate.Endless ? SurvivorLocalization.Text("Endless", "Sans fin") : SurvivorLocalization.Time((int)candidate.DurationSeconds);
            string difficulty = FormattableString.Invariant($"x{candidate.HealthMultiplier:0.#}");
            (UiIcon icon, Rgba tint) = unlocked switch
            {
                false => (UiIcon.Lock, UiPalette.TextFaint),
                true when cleared => (UiIcon.Checked, UiPalette.Accent),
                _ => (UiIcon.Circle, candidate == stage ? UiPalette.Accent : UiPalette.TextDim),
            };

            TableCell status;
            if (!unlocked)
                status = TableCell.Plain(SurvivorLocalization.Text($"Beat {RequiredStageName(candidate)}", $"Battez {RequiredStageName(candidate)}"), UiPalette.TextFaint);
            else if (cleared)
                status = TableCell.Empty;
            else
                status = TableCell.Plain(SurvivorLocalization.Text("New", "Nouveau"), UiPalette.Warning);

            return new TableRow(
                new[]
                {
                    TableCell.Iconed(icon, StageName(candidate), tint, true),
                    TableCell.Plain(unlocked ? bossName : "?"),
                    TableCell.Plain(length),
                    TableCell.Plain(difficulty),
                    status,
                },
                unlocked);
        }

        private static string RequiredStageName(SurvivorStageDefinition candidate)
        {
            foreach (SurvivorStageDefinition other in SurvivorStages.All)
            {
                if (other.Id == candidate.RequiredStage)
                    return StageName(other);
            }

            return candidate.RequiredStage;
        }

        private void OpenShop(Action back, int selected = 0)
        {
            TableColumn[] columns =
            {
                new(SurvivorLocalization.Text("Upgrade", "Amélioration"), Weight: 1f),
                new(SurvivorLocalization.Text("Effect", "Effet"), Weight: 1.6f),
                new(SurvivorLocalization.Text("Rank", "Rang"), 150f),
                new(SurvivorLocalization.Text("Cost", "Prix"), 130f, Align: TextAlign.Right),
            };
            ISurvivorTableScreen screen = ui.Table(
                SurvivorLocalization.Text("Upgrades", "Améliorations"),
                columns,
                ShopRows(),
                selected,
                SurvivorLocalization.Text("Buy", "Acheter"),
                ShopSize);
            screen.SetInfo(EssenceText());
            OpenScreen(screen, selection =>
            {
                if (selection == ISurvivorTableScreen.Back)
                {
                    back();
                    return;
                }

                bool bought = SurvivorMetaProgress.Buy(SurvivorMetaProgress.Upgrades[selection]);
                if (bought)
                    HubServices.Sounds.Play(SoundCue.Success);
                else
                    World.Sounds.Denied();

                screen.SetRows(ShopRows());
                screen.SetInfo(EssenceText());
            });
            reopenScreen = () => OpenShop(back, screen.Selected);
        }

        private static List<TableRow> ShopRows()
        {
            List<TableRow> rows = new();
            foreach (SurvivorMetaUpgrade upgrade in SurvivorMetaProgress.Upgrades)
            {
                int rank = SurvivorMetaProgress.Rank(upgrade);
                int max = SurvivorMetaProgress.MaxRank(upgrade);
                bool maxed = rank >= max;
                int cost = SurvivorMetaProgress.Cost(upgrade);
                TableCell price = maxed
                    ? TableCell.Plain("Max", UiPalette.Accent, true)
                    : TableCell.Plain(cost.ToString(CultureInfo.InvariantCulture), SurvivorMetaProgress.Essence >= cost ? UiPalette.Text : UiPalette.Danger, true);
                rows.Add(new TableRow(
                    new[]
                    {
                        TableCell.Plain(SurvivorLocalization.MetaName(upgrade), bold: true),
                        rank > 0
                            ? TableCell.Plain(SurvivorLocalization.MetaEffect(upgrade, rank), UiPalette.Accent)
                            : TableCell.Plain(SurvivorLocalization.MetaEffect(upgrade, 1), UiPalette.TextDim),
                        TableCell.Pips(rank, max, UiPalette.Warning),
                        price,
                    }));
            }

            return rows;
        }
    }
}
