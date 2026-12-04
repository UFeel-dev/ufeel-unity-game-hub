using System;
using System.Collections.Generic;
using UFeel;

namespace GameHub.Speech
{
    /// <summary>
    /// Common words added to a command vocabulary. The recognizer maps any speech onto its vocabulary, so without
    /// them everyday talk turns into commands.
    /// </summary>
    public static class VoiceFillers
    {
        public static readonly IReadOnlyList<string> French = new[]
        {
            "et", "à", "en", "il", "elle", "on", "je", "tu", "nous", "vous", "ils", "est", "sont", "ai", "as", "a",
            "avons", "fait", "faut", "faire", "va", "vais", "aller", "bon", "bien", "oui", "non", "mais", "alors",
            "donc", "là", "ici", "où", "quoi", "que", "qui", "comment", "pourquoi", "ça", "c'est", "cette", "ce",
            "ces", "mon", "ton", "son", "trop", "très", "plus", "moins", "tout", "tous", "partout", "attends",
            "regarde", "vite", "encore", "puis", "après", "avant", "gauche", "droite", "haut", "bas", "monstre",
            "monstres", "score", "carte", "fond", "vraiment", "lent", "rapide", "temps",
        };

        public static readonly IReadOnlyList<string> English = new[]
        {
            "and", "or", "but", "so", "then", "now", "here", "there", "this", "that", "these", "those", "i", "you",
            "he", "she", "we", "they", "it", "is", "are", "was", "be", "do", "did", "does", "get", "got", "have",
            "has", "had", "can", "will", "would", "should", "think", "know", "see", "look", "wait", "yes", "no",
            "okay", "right", "left", "up", "down", "over", "too", "many", "much", "very", "really", "more", "less",
            "all", "every", "everywhere", "monster", "monsters", "score", "map", "thing", "quick", "quickly", "good",
            "bad", "nice", "what", "where", "why", "how", "who", "come", "on", "let", "us", "me", "my", "your",
        };

        public static IReadOnlyList<string> For(SpeechLanguage language)
        {
            return language switch
            {
                SpeechLanguage.French => French,
                SpeechLanguage.English => English,
                _ => Array.Empty<string>(),
            };
        }
    }
}
