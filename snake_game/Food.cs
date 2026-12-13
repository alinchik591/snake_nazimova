using System;
using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Типы еды и бонусов на игровом поле.
    /// </summary>
    public enum FoodType
    {
        /// <summary>Обычная еда (+10).</summary>
        Normal,
        /// <summary>Золотое яблоко (+20 и ускорение).</summary>
        Golden,
        /// <summary>Ножницы (укорачивают змейку).</summary>
        Scissors,
        /// <summary>Заморозка (замедляет).</summary>
        Freeze,
        /// <summary>Призрак (проходит сквозь себя).</summary>
        Ghost
    }

    /// <summary>
    /// Объект на игровом поле: еда или бонус.
    /// </summary>
    public class Food
    {
        /// <summary>Позиция на сетке.</summary>
        public Point Position { get; set; }

        /// <summary>Тип бонуса.</summary>
        public FoodType Type { get; set; }

        /// <summary>Количество очков за поедание.</summary>
        public int Score { get; set; }

        /// <summary>Оставшееся время жизни (тики). -1 = бесконечно.</summary>
        public int Life { get; set; }

        /// <summary>
        /// Создаёт объект еды.
        /// </summary>
        /// <param name="position">Позиция на сетке.</param>
        /// <param name="type">Тип еды.</param>
        /// <param name="score">Очки за поедание (не может быть отрицательным).</param>
        /// <param name="life">Время жизни в тиках (-1 = бесконечно).</param>
        public Food(Point position, FoodType type, int score, int life = -1)
        {
            if (score < 0) throw new ArgumentOutOfRangeException(nameof(score));
            Position = position;
            Type = type;
            Score = score;
            Life = life;
        }

        /// <summary>
        /// Уменьшает оставшееся время жизни.
        /// </summary>
        /// <returns>true, если еда исчезла (Life стало 0).</returns>
        public bool TickLife()
        {
            if (Life <= 0) return false;
            Life--;
            return Life == 0;
        }
    }
}