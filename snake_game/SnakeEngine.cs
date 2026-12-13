using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace snake_game
{
    /// <summary>
    /// Основная игровая логика (движение змейки, проверка столкновений, поедание еды).
    /// </summary>
    public class SnakeEngine
    {
        private readonly List<Point> _snake = new List<Point>();
        private readonly List<Food> _foods = new List<Food>();
        private readonly Random _rnd = new Random();
        private readonly AudioManager _audio;

        /// <summary>Текущий игровой уровень.</summary>
        public GameLevel Level { get; private set; }

        /// <summary>Текущее состояние игры (счет, пауза и т.д.).</summary>
        public GameState State { get; set; }

        /// <summary>Текущее направление движения змейки.</summary>
        public Direction CurrentDir { get; private set; }

        /// <summary>Буферное направление (следующий шаг).</summary>
        public Direction NextDir { get; private set; }

        /// <summary>Список сегментов змейки (голова - первый элемент).</summary>
        public IReadOnlyList<Point> Snake => _snake;

        /// <summary>Список еды и бонусов на поле.</summary>
        public IReadOnlyList<Food> Foods => _foods;

        /// <summary>
        /// Событие, которое срабатывает, когда змейка съедает еду или бонус.
        /// </summary>
        public event Action<Food> FoodEaten;

        /// <summary>
        /// Создает экземпляр игрового движка.
        /// </summary>
        /// <param name="audio">Менеджер звуков для воспроизведения эффектов.</param>
        public SnakeEngine(AudioManager audio)
        {
            _audio = audio;
            State = GameState.Initial;
        }

        /// <summary>
        /// Инициализирует уровень и сбрасывает змейку в начальную позицию.
        /// </summary>
        /// <param name="level">Экземпляр уровня.</param>
        /// <param name="baseSpeed">Начальная скорость (в миллисекундах).</param>
        public void Initialize(GameLevel level, int baseSpeed)
        {
            Level = level;
            _snake.Clear();
            _snake.Add(new Point(5, 5));
            _snake.Add(new Point(4, 5));
            _snake.Add(new Point(3, 5));

            CurrentDir = Direction.Right;
            NextDir = CurrentDir;

            _foods.Clear();
            SpawnFood();

            var init = GameState.Initial;
            init.Speed = baseSpeed;
            State = init;
        }

        /// <summary>
        /// Задает новое направление движения (игнорирует разворот на 180 градусов).
        /// </summary>
        public void ChangeDirection(Direction newDir)
        {
            if (newDir.IsOpposite(CurrentDir)) return;
            NextDir = newDir;
        }

        /// <summary>
        /// Выполняет один шаг игрового цикла (движение, проверка коллизий, поедание).
        /// </summary>
        /// <param name="ghostActive">Включен ли бонус "Призрак".</param>
        /// <returns>Возвращает false, если змейка врезалась.</returns>
        public bool Step(bool ghostActive)
        {
            CurrentDir = NextDir;
            Point head = _snake[0];
            Point newHead = new Point(head.X + CurrentDir.Dx, head.Y + CurrentDir.Dy);

            newHead = HandlePortals(newHead);

            if (newHead.X < 0 || newHead.X >= Level.Width || newHead.Y < 0 || newHead.Y >= Level.Height)
            {
                if (Level.Wrap)
                {
                    newHead.X = (newHead.X + Level.Width) % Level.Width;
                    newHead.Y = (newHead.Y + Level.Height) % Level.Height;
                }
                else return false;
            }

            if (Level.Walls.Contains(newHead)) return false;
            if (!ghostActive && _snake.Contains(newHead)) return false;

            _snake.Insert(0, newHead);

            var eaten = _foods.FirstOrDefault(f => f.Position == newHead);
            if (eaten != null)
            {
                var nextState = State;
                nextState.Score += eaten.Score;
                State = nextState;

                _foods.Remove(eaten);

                // Воспроизводим звук и применяем эффект
                if (eaten.Type == FoodType.Normal)
                {
                    _audio.PlayEat();
                    var spedState = State;
                    spedState.Speed = Math.Max(50, (int)(State.Speed * 0.97)); // Постепенное ускорение от еды
                    State = spedState;
                    SpawnFood();
                }
                else
                {
                    _audio.PlayBonus();
                    if (eaten.Type == FoodType.Scissors) Shrink(3); // Укорачиваем змейку
                }

                // Вызываем событие, чтобы MainForm включил таймеры бонусов
                FoodEaten?.Invoke(eaten);
            }
            else
            {
                _snake.RemoveAt(_snake.Count - 1);
            }

            for (int i = _foods.Count - 1; i >= 0; i--)
                if (_foods[i].TickLife()) _foods.RemoveAt(i);

            return true;
        }

        /// <summary>
        /// Укорачивает змейку на заданное количество сегментов.
        /// </summary>
        public void Shrink(int count)
        {
            int n = Math.Min(count, _snake.Count - 1);
            for (int i = 0; i < n; i++) _snake.RemoveAt(_snake.Count - 1);
        }

        /// <summary>
        /// Создает бонус в случайной свободной клетке.
        /// </summary>
        public void SpawnBonus(FoodType type)
        {
            Point p = FindFreeCell();
            if (p.X < 0) return;
            int score = type == FoodType.Golden ? 20 : 10;
            _foods.Add(new Food(p, type, score, 60));
        }

        /// <summary>
        /// Создает обычную еду.
        /// </summary>
        private void SpawnFood()
        {
            Point p = FindFreeCell();
            if (p.X >= 0) _foods.Add(new Food(p, FoodType.Normal, 10));
        }

        /// <summary>
        /// Ищет свободную клетку для появления еды.
        /// </summary>
        private Point FindFreeCell()
        {
            for (int i = 0; i < 2000; i++)
            {
                int minX = Level.Wrap ? 0 : 1, minY = Level.Wrap ? 0 : 1;
                int maxX = Level.Wrap ? Level.Width : Level.Width - 1;
                int maxY = Level.Wrap ? Level.Height : Level.Height - 1;
                var p = new Point(_rnd.Next(minX, maxX), _rnd.Next(minY, maxY));
                if (_snake.Contains(p) || Level.Walls.Contains(p) || Level.Portals.Contains(p)) continue;
                if (_foods.Any(f => f.Position == p)) continue;
                return p;
            }
            return new Point(-1, -1);
        }

        /// <summary>
        /// Обрабатывает телепортацию через порталы.
        /// </summary>
        private Point HandlePortals(Point p)
        {
            for (int i = 0; i < Level.Portals.Count; i++)
            {
                if (p == Level.Portals[i])
                {
                    int j = (i % 2 == 0) ? i + 1 : i - 1;
                    if (j >= 0 && j < Level.Portals.Count) return Level.Portals[j];
                }
            }
            return p;
        }
    }
}