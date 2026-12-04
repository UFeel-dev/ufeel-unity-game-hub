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
            say: "Dites :",
            or: "ou",
            endTitle: "Félicitations !",
            endSubtitle: "Vous avez réussi à vous échapper !",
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
            say: "Say:",
            or: "or",
            endTitle: "Congratulations!",
            endSubtitle: "You escaped the room!",
            radioClue: "Silence it",
            windowClue: "The faintest traces only show under purple light.",
            bookClue: "Screen",
            tvClue: "The right words open doors");

        private readonly IReadOnlyDictionary<EscapeStep, VoiceCommand> commands;
        private readonly string say;
        private readonly string or;

        private EscapeRoomTexts(
            IReadOnlyDictionary<EscapeStep, VoiceCommand> commands,
            IReadOnlyList<string> fillers,
            string say,
            string or,
            string endTitle,
            string endSubtitle,
            string radioClue,
            string windowClue,
            string bookClue,
            string tvClue)
        {
            this.commands = commands;
            this.say = say;
            this.or = or;
            EndTitle = endTitle;
            EndSubtitle = endSubtitle;
            RadioClue = radioClue;
            WindowClue = windowClue;
            BookClue = bookClue;
            TvClue = tvClue;
            Voice = new VoiceVocabulary(commands.Values.SelectMany(command => command.VoicePhrases()), fillers);
            Vocabulary = Voice.GrammarPhrases();
        }

        /// <summary>Gets the phrases of every step, so the other steps' commands are not heard as the current one.</summary>
        public VoiceVocabulary Voice { get; }

        /// <summary>Gets the speech vocabulary: every command phrase and the filler words.</summary>
        public IReadOnlyList<string> Vocabulary { get; }

        public string EndTitle { get; }

        public string EndSubtitle { get; }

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

        public string Hint(EscapeStep step)
        {
            return commands.TryGetValue(step, out VoiceCommand? command) ? command.Hint(say, or) : string.Empty;
        }
    }
}
