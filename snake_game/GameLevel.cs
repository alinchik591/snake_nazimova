using System;
using System.Collections.Generic;
using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Описание игрового уровня: размеры, стены, порталы, режим переноса.
    /// </summary>
    public class GameLevel
    {
        /// <summary>Ширина поля в клетках.</summary>
        public int Width { get; }
        /// <summary>Высота поля в клетках.</summary>
        public int Height { get; }
        /// <summary>Перенос за край (телепорт).</summary>
        public bool Wrap { get; }
        /// <summary>Множество стен (HashSet для быстрого поиска).</summary>
        public HashSet<Point> Walls { get; }
        /// <summary>Список порталов (парами).</summary>
        public List<Point> Portals { get; }

        /// <summary>
        /// Создаёт уровень с контролем размеров.
        /// </summary>
        public GameLevel(int width, int height, bool wrap)
        {
            if (width < 10 || width > 100)
                throw new ArgumentOutOfRangeException(nameof(width), "Ширина должна быть от 10 до 100.");
            if (height < 10 || height > 100)
                throw new ArgumentOutOfRangeException(nameof(height), "Высота должна быть от 10 до 100.");

            Width = width;
            Height = height;
            Wrap = wrap;
            Walls = new HashSet<Point>();
            Portals = new List<Point>();
        }
    }
}