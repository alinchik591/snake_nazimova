namespace snake_game
{
    /// <summary>
    /// Состояние игрового процесса (структура).
    /// </summary>
    public struct GameState
    {
        /// <summary>Игра запущена.</summary>
        public bool Started;
        /// <summary>Игра на паузе.</summary>
        public bool Paused;
        /// <summary>Игра окончена.</summary>
        public bool GameOver;
        /// <summary>Текущий счёт.</summary>
        public int Score;
        /// <summary>Индекс текущего уровня.</summary>
        public int LevelIndex;
        /// <summary>Текущая скорость (интервал таймера, мс).</summary>
        public int Speed;

        /// <summary>Начальное состояние игры.</summary>
        public static GameState Initial => new GameState
        {
            Started = false,
            Paused = false,
            GameOver = false,
            Score = 0,
            LevelIndex = 0,
            Speed = 180
        };
    }
}