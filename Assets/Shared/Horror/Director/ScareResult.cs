namespace GameHub.Horror
{
    public readonly struct ScareResult
    {
        public ScareResult(ScareKind kind, float effect)
        {
            Kind = kind;
            Effect = effect;
        }

        public ScareKind Kind { get; }

        public float Effect { get; }
    }
}
