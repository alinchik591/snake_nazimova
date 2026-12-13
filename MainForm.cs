using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using snake_game;

namespace snake_nazimova
{
    /// <summary>
    /// Главная форма приложения, связывающая интерфейс пользователя с игровой логикой.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly AudioManager _audio = new AudioManager();
        private readonly SnakeEngine _engine;
        private readonly LevelManager _levels = new LevelManager();
        private readonly ScoreManager _scores = new ScoreManager();
        private readonly BonusManager _bonuses = new BonusManager();

        private GameRenderer _renderer;
        private int _cell = 25;
        private int _baseSpeed = 180;
        private int _gridW = 25, _gridH = 20;
        private int _levelIndex = 0;
        private int _portalPulse = 0;

        /// <summary>
        /// Конструктор формы. Инициализирует компоненты, звук и игровые таймеры.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.None;

            _audio.Initialize();
            _engine = new SnakeEngine(_audio);

            typeof(Panel).InvokeMember("DoubleBuffered", BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic, null, gamePanel, new object[] { true });
            _renderer = new GameRenderer(_cell, _gridW, _gridH);

            gameTimer.Tick += GameTimer_Tick;
            bonusTimer.Interval = 3000;
            bonusTimer.Tick += BonusTimer_Tick;

            this.Resize += (s, e) => FitToScreen();
            this.Shown += (s, e) => { FitToScreen(); this.ActiveControl = null; };

            LoadLevel(0);
        }

        /// <summary>
        /// Масштабирует и центрирует игровое поле, заполняя всё доступное пространство.
        /// </summary>
        private void FitToScreen()
        {
            try
            {
                if (this.WindowState == FormWindowState.Minimized) return;

                sidePanel.Height = this.ClientSize.Height;

                int availableWidth = this.ClientSize.Width - sidePanel.Width - 40;
                int availableHeight = this.ClientSize.Height - 40;

                if (availableWidth <= 0 || availableHeight <= 0) return;

                int cellWidth = availableWidth / Math.Max(1, _gridW);
                int cellHeight = availableHeight / Math.Max(1, _gridH);
                _cell = Math.Max(1, Math.Min(cellWidth, cellHeight));

                gamePanel.Size = new Size(_cell * _gridW, _cell * _gridH);

                int xPos = sidePanel.Width + (availableWidth - gamePanel.Width) / 2 + 10;
                int yPos = (this.ClientSize.Height - gamePanel.Height) / 2;

                gamePanel.Location = new Point(xPos, yPos);
                gamePanel.Invalidate();
            }
            catch { }
        }

        /// <summary>
        /// Загружает указанный уровень и сбрасывает текущий игровой прогресс.
        /// </summary>
        /// <param name="idx">Индекс уровня (0, 1 или 2).</param>
        private void LoadLevel(int idx)
        {
            if (idx < 0 || idx > 2) idx = 0;
            if (_gridW < 10 || _gridW > 100 || _gridH < 10 || _gridH > 100) { _gridW = 25; _gridH = 20; }

            _levelIndex = idx;
            var level = _levels.Create(idx, _gridW, _gridH);
            _engine.Initialize(level, _baseSpeed);
            _scores.Reset();
            _bonuses.Reset();
            _portalPulse = 0;

            _renderer = new GameRenderer(_cell, _gridW, _gridH);

            gameTimer.Stop();
            bonusTimer.Stop();
            _audio.StopMusic();

            lblLevel.Text = idx == 0 ? "🌍 Уровень 1: Открытое поле" : idx == 1 ? "🏟 Уровень 2: Арена" : "🌀 Уровень 3: Лабиринт";
            UpdateStatus();
            FitToScreen();
        }

        /// <summary>
        /// Обработчик тика основного игрового таймера.
        /// </summary>
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!_engine.State.Started || _engine.State.Paused || _engine.State.GameOver) return;

            _portalPulse = (_portalPulse + 1) % 10;
            bool alive = _engine.Step(_bonuses.IsGhostActive);
            if (!alive) { GameOver(); return; }

            if (_engine.State.Speed != gameTimer.Interval) gameTimer.Interval = _engine.State.Speed;
            UpdateStatus();
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Обработчик тика таймера появления бонусов.
        /// </summary>
        private void BonusTimer_Tick(object sender, EventArgs e)
        {
            if (!_engine.State.Started || _engine.State.Paused || _engine.State.GameOver) return;
            if (_engine.Foods.Count > 5) return;
            var rnd = new Random();
            _engine.SpawnBonus((FoodType)rnd.Next(1, 5));
        }

        /// <summary>
        /// Завершает игру, останавливает таймеры и воспроизводит звук проигрыша.
        /// </summary>
        private void GameOver()
        {
            var state = _engine.State;
            state.Started = true;
            state.Paused = false;
            state.GameOver = true;
            _engine.State = state;

            gameTimer.Stop();
            bonusTimer.Stop();
            _audio.StopMusic();
            _audio.PlayCrash();
            _scores.CommitRound();
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Обновляет интерфейс (счет и активные бонусы).
        /// </summary>
        private void UpdateStatus()
        {
            lblScore.Text = _engine.State.Score.ToString();
            lblStatus.Text = _bonuses.GetStatusText();
        }

        /// <summary>
        /// Запускает новую игру или возобновляет текущую.
        /// </summary>
        private void StartGame()
        {
            if (_engine.State.GameOver) LoadLevel(_levelIndex);
            if (_engine.State.Started && !_engine.State.Paused && !_engine.State.GameOver) return;

            var state = _engine.State;
            state.Started = true;
            state.Paused = false;
            state.GameOver = false;
            _engine.State = state;

            gameTimer.Interval = _engine.State.Speed;
            gameTimer.Start();
            bonusTimer.Start();
            _audio.StartMusic();
            gamePanel.Invalidate();
            this.ActiveControl = null;
        }

        /// <summary>
        /// Ставит игру на паузу или снимает с нее.
        /// </summary>
        private void TogglePause()
        {
            if (!_engine.State.Started || _engine.State.GameOver) return;
            var state = _engine.State;
            state.Paused = !state.Paused;
            _engine.State = state;

            if (_engine.State.Paused) _audio.StopMusic();
            else _audio.StartMusic();
            gamePanel.Invalidate();
            this.ActiveControl = null;
        }

        /// <summary>
        /// Отрисовывает все элементы игры на панели.
        /// </summary>
        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            _renderer = new GameRenderer(_cell, _gridW, _gridH);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            _renderer.DrawBackground(e.Graphics);
            _renderer.DrawWalls(e.Graphics, _engine.Level);
            _renderer.DrawPortals(e.Graphics, _engine.Level, _portalPulse);
            _renderer.DrawFoods(e.Graphics, _engine.Foods);
            _renderer.DrawSnake(e.Graphics, _engine.Snake, _bonuses.IsGhostActive);

            if (!_engine.State.Started && !_engine.State.GameOver)
                _renderer.DrawOverlay(e.Graphics, gamePanel.Width, gamePanel.Height, "🐍 ГОТОВ?", "Нажмите СТАРТ или ПРОБЕЛ", Color.LimeGreen);
            else if (_engine.State.GameOver)
                _renderer.DrawOverlay(e.Graphics, gamePanel.Width, gamePanel.Height, "ИГРА ОКОНЧЕНА", "Счёт: " + _engine.State.Score, Color.Red);
            else if (_engine.State.Paused)
                _renderer.DrawOverlay(e.Graphics, gamePanel.Width, gamePanel.Height, "⏸ ПАУЗА", "Нажмите P чтобы продолжить", Color.Yellow);
        }

        /// <summary>
        /// Перехватывает нажатия клавиш, чтобы кнопки интерфейса не забирали фокус.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right ||
                keyData == Keys.R || keyData == Keys.P || keyData == Keys.Space || keyData == Keys.Escape)
            {
                MainForm_KeyDown(this, new KeyEventArgs(keyData));
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Старт".
        /// </summary>
        private void BtnStart_Click(object sender, EventArgs e) => StartGame();

        /// <summary>
        /// Обработчик нажатия кнопки "Заново".
        /// </summary>
        private void BtnRestart_Click(object sender, EventArgs e) => LoadLevel(_levelIndex);

        /// <summary>
        /// Обработчик нажатия кнопки "Пауза".
        /// </summary>
        private void BtnPause_Click(object sender, EventArgs e) => TogglePause();

        /// <summary>
        /// Обработчик нажатия кнопки "Выход".
        /// </summary>
        private void BtnExit_Click(object sender, EventArgs e) { _audio.StopMusic(); Application.Exit(); }

        /// <summary>
        /// Обработчик закрытия формы. Останавливает музыку.
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) => _audio.StopMusic();

        /// <summary>
        /// Обрабатывает нажатия клавиш клавиатуры для управления змейкой.
        /// </summary>
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { _audio.StopMusic(); Application.Exit(); return; }
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                if (!_engine.State.Started || _engine.State.GameOver) { StartGame(); return; }
            if (e.KeyCode == Keys.R) { LoadLevel(_levelIndex); return; }
            if (e.KeyCode == Keys.P) { TogglePause(); return; }
            if (!_engine.State.Started || _engine.State.Paused || _engine.State.GameOver) return;

            Direction nd = _engine.CurrentDir;
            if (e.KeyCode == Keys.Up) nd = Direction.Up;
            else if (e.KeyCode == Keys.Down) nd = Direction.Down;
            else if (e.KeyCode == Keys.Left) nd = Direction.Left;
            else if (e.KeyCode == Keys.Right) nd = Direction.Right;
            _engine.ChangeDirection(nd);
        }

        /// <summary>
        /// Обработчик смены сложности в выпадающем списке.
        /// </summary>
        private void CmbDifficulty_Changed(object sender, EventArgs e)
        {
            switch (cbDifficulty.SelectedIndex)
            {
                case 0: _baseSpeed = 250; _gridW = 20; _gridH = 15; break;
                case 2: _baseSpeed = 120; _gridW = 30; _gridH = 25; break;
                default: _baseSpeed = 180; _gridW = 25; _gridH = 20; break;
            }
            LoadLevel(_levelIndex);
        }

        /// <summary>
        /// Обработчик смены уровня в выпадающем списке.
        /// </summary>
        private void CmbLevel_Changed(object sender, EventArgs e) => LoadLevel(cbLevel.SelectedIndex);

        /// <summary>
        /// Обработчик изменения громкости.
        /// </summary>
        private void TbVolume_Scroll(object sender, EventArgs e) { _audio.Volume = tbVolume.Value / 100.0; }
    }
}