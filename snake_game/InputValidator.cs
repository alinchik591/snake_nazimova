namespace snake_game
{
    /// <summary>Валидация входных данных.</summary>
    public static class InputValidator
    {
        public static bool IsValidGridSize(int w, int h) => w >= 10 && w <= 100 && h >= 10 && h <= 100;
        public static bool IsValidSpeed(int speed) => speed >= 30 && speed <= 2000;
        public static bool IsValidVolume(double v) => v >= 0.0 && v <= 1.0;
        public static bool IsValidLevelIndex(int index, int count) => index >= 0 && index < count;
        public static bool TryParseInt(string text, int min, int max, out int result)
        {
            result = 0;
            if (!int.TryParse(text, out int value)) return false;
            if (value < min || value > max) return false;
            result = value;
            return true;
        }
    }
}