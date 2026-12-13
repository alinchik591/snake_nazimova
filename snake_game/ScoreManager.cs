using System;
using System.Collections.Generic;

namespace snake_game
{
    /// <summary>
    /// Управление очками и рекордами.
    /// </summary>
    public class ScoreManager
    {
        private readonly List<int> _history = new List<int>();
        private int _current;

        /// <summary>Текущий счёт.</summary>
        public int Current => _current;

        /// <summary>Лучший результат.</summary>
        public int Best { get; private set; }

        /// <summary>История раундов.</summary>
        public IReadOnlyList<int> History => _history;

        /// <summary>
        /// Сбрасывает текущий счёт в 0.
        /// </summary>
        public void Reset() => _current = 0;

        /// <summary>
        /// Добавляет очки.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Если points отрицательный.</exception>
        public void Add(int points)
        {
            if (points < 0) throw new ArgumentOutOfRangeException(nameof(points));
            _current += points;
            if (_current > Best) Best = _current;
        }

        /// <summary>
        /// Фиксирует раунд в истории.
        /// </summary>
        public void CommitRound() => _history.Add(_current);
    }
}