using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Управление уровнями: создание стен и порталов.
    /// </summary>
    public class LevelManager
    {
        /// <summary>
        /// Создаёт уровень по индексу.
        /// </summary>
        /// <param name="index">0 — телепорт, 1 — арена, 2 — лабиринт.</param>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        /// <returns>Сконфигурированный уровень.</returns>
        public GameLevel Create(int index, int width, int height)
        {
            var level = new GameLevel(width, height, wrap: index == 0);
            if (index == 0) return level;

            AddBorder(level);
            if (index == 2)
            {
                AddMaze(level);
                level.Portals.Add(new Point(2, 2));
                level.Portals.Add(new Point(width - 3, height - 3));
            }
            return level;
        }

        /// <summary>
        /// Добавляет стены по периметру.
        /// </summary>
        private static void AddBorder(GameLevel level)
        {
            for (int x = 0; x < level.Width; x++)
            {
                level.Walls.Add(new Point(x, 0));
                level.Walls.Add(new Point(x, level.Height - 1));
            }
            for (int y = 0; y < level.Height; y++)
            {
                level.Walls.Add(new Point(0, y));
                level.Walls.Add(new Point(level.Width - 1, y));
            }
        }

        /// <summary>
        /// Добавляет лабиринт для 3-го уровня.
        /// </summary>
        private static void AddMaze(GameLevel level)
        {
            int w = level.Width, h = level.Height;
            for (int x = 3; x < w / 2 - 2; x++) level.Walls.Add(new Point(x, 4));
            for (int x = w / 2 + 2; x < w - 3; x++) level.Walls.Add(new Point(x, h - 5));
            for (int y = 4; y < h - 5; y++)
                if (y < h / 2 - 2 || y > h / 2 + 2) level.Walls.Add(new Point(w / 2, y));
        }
    }
}