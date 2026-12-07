using System.Linq;

namespace GameHub.Survivor
{
    public static class SurvivorValidation
    {
        public static bool IsPositive(float value) => float.IsFinite(value) && value > 0f;

        public static bool IsNonNegative(float value) => float.IsFinite(value) && value >= 0f;

        public static bool IsValidId(string? id)
        {
            return !string.IsNullOrWhiteSpace(id) &&
                   id.All(character => char.IsLetterOrDigit(character) || character == '_' || character == '-');
        }
    }
}
