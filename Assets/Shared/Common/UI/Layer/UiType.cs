namespace GameHub.Common
{
    public static class UiType
    {
        public const float Display = 72f;
        public const float Title = 44f;
        public const float Heading = 32f;
        public const float Body = 26f;
        public const float Small = 21f;
        public const float Tiny = 17f;
        public const float Margin = 72f;
        public const float TableHeader = 34f;

        public static float TableHeight(int rowCount, float rowHeight, bool showHeader = true)
        {
            return (showHeader ? TableHeader : 0f) + (rowCount * rowHeight);
        }
    }
}
