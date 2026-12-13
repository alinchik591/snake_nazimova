using System;

namespace snake_game
{
    /// <summary>
    /// Направление движения змейки (структура, неизменяемая).
    /// </summary>
    public struct Direction : IEquatable<Direction>
    {
        /// <summary>Смещение по X (-1, 0 или 1).</summary>
        public int Dx { get; }
        /// <summary>Смещение по Y (-1, 0 или 1).</summary>
        public int Dy { get; }

        /// <summary>
        /// Создаёт направление с проверкой корректности.
        /// </summary>
        public Direction(int dx, int dy)
        {
            if (dx < -1 || dx > 1) throw new ArgumentOutOfRangeException(nameof(dx));
            if (dy < -1 || dy > 1) throw new ArgumentOutOfRangeException(nameof(dy));
            if (dx != 0 && dy != 0) throw new ArgumentException("Направление должно быть ортогональным.");
            Dx = dx;
            Dy = dy;
        }

        public static Direction Up => new Direction(0, -1);
        public static Direction Down => new Direction(0, 1);
        public static Direction Left => new Direction(-1, 0);
        public static Direction Right => new Direction(1, 0);

        /// <summary>
        /// Проверяет, противоположно ли направление (разворот на 180°).
        /// </summary>
        public bool IsOpposite(Direction other) => Dx == -other.Dx && Dy == -other.Dy;

        public bool Equals(Direction other) => Dx == other.Dx && Dy == other.Dy;
        public override bool Equals(object obj) => obj is Direction d && Equals(d);
        public override int GetHashCode() => Dx * 397 ^ Dy;
        public static bool operator ==(Direction a, Direction b) => a.Equals(b);
        public static bool operator !=(Direction a, Direction b) => !a.Equals(b);
    }
}