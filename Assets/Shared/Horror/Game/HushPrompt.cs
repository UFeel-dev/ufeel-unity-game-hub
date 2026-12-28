namespace GameHub.Horror
{
    public sealed record HushPrompt(string Hint, string Verb, bool Keyed)
    {
        public static HushPrompt None { get; } = new(string.Empty, string.Empty, false);
    }
}
