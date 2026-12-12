using System.Collections.Generic;
using System.Linq;
using GameHub.Speech;
using UFeel;

namespace GameHub.EscapeRoom
{
    public sealed class EscapeRoomTexts
    {
        public static readonly EscapeRoomTexts French = new(
            new Dictionary<EscapeStep, VoiceCommand>
            {
                [EscapeStep.Light] = new("LightOn", VoicePart.Of("TurnOn", "allume", "active", "allumer", "activer"), VoicePart.Of("Light", "la lumière", "la lampe", "l'éclairage")),
                [EscapeStep.Radio] = new("RadioOff", VoicePart.Of("TurnOff", 0.68f, "éteins", "coupe", "arrête", "éteindre", "couper", "arrêter"), VoicePart.Of("Radio", 0.78f, "la radio")),
                [EscapeStep.Window] = new("WindowClose", VoicePart.Of("Close", "ferme", "fermer"), VoicePart.Of("Window", "la fenêtre")),
                [EscapeStep.BlueLight] = new("PurpleLight", VoicePart.OptionalOf("TurnOn", "allume", "active", "allumer", "activer"), VoicePart.Of("Light", "la lumière", "la lampe", "l'éclairage"), VoicePart.Of("Purple", "violette", "violet")),
                [EscapeStep.Tv] = new("TvOn", VoicePart.Of("TurnOn", "allume", "active", "allumer", "activer"), VoicePart.Of("Screen", "l'écran", "la télé", "la télévision")),
                [EscapeStep.Door] = new("DoorOpen", VoicePart.Of("Open", "ouvre", "ouvrir"), VoicePart.Of("Door", 0.78f, "la porte")),
            },
            fillers: VoiceFillers.French,
            or: "ou",
            endTitle: "Évasion réussie",
            radioClue: "Faites-la taire",
            windowClue: "Les traces les plus discrètes ne se révèlent qu'à la lumière violette.",
            bookClue: "Ecran",
            tvClue: "Les mots justes ouvrent les portes");

        public static readonly EscapeRoomTexts English = new(
            new Dictionary<EscapeStep, VoiceCommand>
            {
                [EscapeStep.Light] = new("LightOn", VoicePart.Of("TurnOn", "turn on", "switch on"), VoicePart.Of("Light", "the light", "the lamp")),
                [EscapeStep.Radio] = new("RadioOff", VoicePart.Of("TurnOff", 0.68f, "turn off", "switch off", "stop"), VoicePart.Of("Radio", 0.78f, "the radio")),
                [EscapeStep.Window] = new("WindowClose", VoicePart.Of("Close", "close", "shut"), VoicePart.Of("Window", "the window")),
                [EscapeStep.BlueLight] = new("PurpleLight", VoicePart.OptionalOf("TurnOn", "turn on", "switch on"), VoicePart.Of("Purple", "the purple", "the violet"), VoicePart.Of("Light", "light", "lamp")),
                [EscapeStep.Tv] = new("TvOn", VoicePart.Of("TurnOn", "turn on", "switch on"), VoicePart.Of("Screen", "the screen", "the television")),
                [EscapeStep.Door] = new("DoorOpen", VoicePart.Of("Open", "open"), VoicePart.Of("Door", 0.78f, "the door")),
            },
            fillers: VoiceFillers.English,
            or: "or",
            endTitle: "You escaped",
            radioClue: "Silence it",
            windowClue: "The faintest traces only show under purple light.",
            bookClue: "Screen",
            tvClue: "The right words open doors");

        private readonly IReadOnlyDictionary<EscapeStep, VoiceCommand> commands;
        private readonly string or;

        private EscapeRoomTexts(
            IReadOnlyDictionary<EscapeStep, VoiceCommand> commands,
            IReadOnlyList<string> fillers,
            string or,
            string endTitle,
            string radioClue,
            string windowClue,
            string bookClue,
            string tvClue)
        {
            this.commands = commands;
            this.or = or;
            EndTitle = endTitle;
            RadioClue = radioClue;
            WindowClue = windowClue;
            BookClue = bookClue;
            TvClue = tvClue;
            Voice = new VoiceVocabulary(commands.Values.SelectMany(command => command.VoicePhrases()), fillers);
            Vocabulary = Voice.GrammarPhrases();
        }

        /// <summary>Gets the phrases of every step, so the other steps' commands are not heard as the current one.</summary>
        public VoiceVocabulary Voice { get; }

        public IReadOnlyList<string> Vocabulary { get; }

        public string EndTitle { get; }

        public string RadioClue { get; }

        public string WindowClue { get; }

        public string BookClue { get; }

        public string TvClue { get; }

        /// <summary>Gets the texts for the language, French for a language the room does not speak.</summary>
        public static EscapeRoomTexts For(SpeechLanguage language)
        {
            return language == SpeechLanguage.English ? English : French;
        }

        public SpeechCommand? Command(EscapeStep step)
        {
            return commands.TryGetValue(step, out VoiceCommand? command) ? command.ToSpeechCommand() : null;
        }

        public string? CommandId(EscapeStep step)
        {
            return commands.TryGetValue(step, out VoiceCommand? command) ? command.Id : null;
        }

        public IReadOnlyList<string> PromptParts(EscapeStep step)
        {
            return commands.TryGetValue(step, out VoiceCommand? command) ? command.PromptParts() : System.Array.Empty<string>();
        }

        public string PromptAlternative(EscapeStep step)
        {
            string? alternative = commands.TryGetValue(step, out VoiceCommand? command) ? command.Alternative() : null;
            return alternative == null ? string.Empty : $"{or} {alternative}";
        }

        public bool[] Heard(EscapeStep step, string transcript)
        {
            return commands.TryGetValue(step, out VoiceCommand? command) ? command.Heard(transcript) : System.Array.Empty<bool>();
        }
    }
}
