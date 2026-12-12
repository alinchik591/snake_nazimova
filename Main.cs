using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Windows.Forms;

namespace snake_nazimova
{
    public partial class MainForm : Form
    {
        private int portalPulse = 0;

        /// <summary>ЗВУКОВЫЕ ПЛЕЕРЫ</summary>
        private SoundPlayer sndEat;
        private SoundPlayer sndBonus;
        private SoundPlayer sndCrash;

        private System.Windows.Media.MediaPlayer sndMusic;
        private double currentVolume = 0.5;

        public MainForm()
        {
            try
            {
                InitializeComponent();

                typeof(Panel).InvokeMember("DoubleBuffered",
                    BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                    null, gamePanel, new object[] { true });

                InitSounds();
                InitTimers();

                /// <summary>Подгоняем размеры под экран</summary>
                this.Resize += (s, e) => FitToScreen();
                LoadLevel(0);
                FitToScreen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка инициализации: " + ex.Message);
            }
        }

        /// <summary>МАСШТАБИРОВАНИЕ</summary>

        private void FitToScreen()
        {
            try
            {
                /// <summary> Боковая панель всегда на всю высоту экрана</summary>
                sidePanel.Height = this.ClientSize.Height;

                /// <summary>Доступное место для игры (справа от меню)</summary>
                int availableWidth = this.ClientSize.Width - sidePanel.Width - 40;
                int availableHeight = this.ClientSize.Height - 40;

                if (availableWidth > 0 && availableHeight > 0)
                {
                    /// <summary> Берем минимальное, чтобы поле вписалось в экран</summary>
                    int maxBoardSize = Math.Min(availableWidth, availableHeight);

                    /// <summary>Пересчитываем размер клетки</summary>
                    int safeW = Math.Max(1, gridW);
                    int safeH = Math.Max(1, gridH);
                    cell = Math.Max(1, Math.Min(maxBoardSize / safeW, maxBoardSize / safeH));

                    /// <summary>Ставим точный размер поля</summary>
                    gamePanel.Size = new Size(cell * gridW, cell * gridH);

                    /// <summary> Центрируем по правой части и по вертикали</summary>
                    int xPos = sidePanel.Width + (availableWidth - gamePanel.Width) / 2 + 10;
                    int yPos = (this.ClientSize.Height - gamePanel.Height) / 2;

                    gamePanel.Location = new Point(xPos, yPos);
                    gamePanel.Invalidate();
                }
            }
            catch { }
        }

        /// <summary>ЗВУКИ</summary>

        private void InitSounds()
        {
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "Sound\\";

                if (File.Exists(path + "eat.wav")) sndEat = new SoundPlayer(path + "eat.wav");
                if (File.Exists(path + "ding.wav")) sndBonus = new SoundPlayer(path + "ding.wav");
                if (File.Exists(path + "crash.wav")) sndCrash = new SoundPlayer(path + "crash.wav");

                if (File.Exists(path + "music.wav"))
                {
                    sndMusic = new System.Windows.Media.MediaPlayer();
                    sndMusic.Open(new Uri(path + "music.wav"));
                    sndMusic.MediaEnded += (s, e) =>
                    {
                        sndMusic.Position = TimeSpan.Zero;
                        sndMusic.Play();
                    };
                    sndMusic.Volume = currentVolume;
                }
            }
            catch { }
        }

        private void TbVolume_Scroll(object sender, EventArgs e)
        {
            try
            {
                currentVolume = tbVolume.Value / 100.0;
                if (sndMusic != null) sndMusic.Volume = currentVolume;
            }
            catch { }
        }

        private void StartMusic()
        {
            try
            {
                if (sndMusic != null)
                {
                    sndMusic.Volume = currentVolume;
                    sndMusic.Position = TimeSpan.Zero;
                    sndMusic.Play();
                }
            }
            catch { }
        }

        private void StopMusic()
        {
            try { sndMusic?.Pause(); } catch { }
        }

        private void PlayShortSound(SoundPlayer player)
        {
            if (player == null) return;
            if (currentVolume <= 0.01) return;

            try { player.Play(); } catch { }
        }

        /// <summary>ТАЙМЕРЫ</summary>

        private void InitTimers()
        {
            try
            {
                gameTimer.Tick += GameTimer_Tick;
                bonusTimer.Interval = 3000;
                bonusTimer.Tick += BonusTimer_Tick;
            }
            catch (Exception ex) { MessageBox.Show("Таймеры: " + ex.Message); }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            try
            {
                if (keyData == Keys.Up || keyData == Keys.Down ||
                    keyData == Keys.Left || keyData == Keys.Right ||
                    keyData == Keys.R || keyData == Keys.P ||
                    keyData == Keys.Space || keyData == Keys.Enter ||
                    keyData == Keys.Escape)
                {
                    KeyEventArgs e = new KeyEventArgs(keyData);
                    MainForm_KeyDown(this, e);
                    return true;
                }
            }
            catch { }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>ОБРАБОТЧИКИ UI</summary>

        private void CmbDifficulty_Changed(object sender, EventArgs e)
        {
            try
            {
                switch (cbDifficulty.SelectedIndex)
                {
                    case 0: baseSpeed = 250; speedFactor = 0.99; gridW = 20; gridH = 15; break;
                    case 2: baseSpeed = 120; speedFactor = 0.95; gridW = 30; gridH = 25; break;
                    default: baseSpeed = 180; speedFactor = 0.97; gridW = 25; gridH = 20; break;
                }
                LoadLevel(levelIndex);
            }
            catch (Exception ex) { MessageBox.Show("Смена сложности: " + ex.Message); }
        }

        private void CmbLevel_Changed(object sender, EventArgs e)
        {
            try { LoadLevel(cbLevel.SelectedIndex); }
            catch (Exception ex) { MessageBox.Show("Смена уровня: " + ex.Message); }
        }

        private void BtnStart_Click(object sender, EventArgs e) => StartGame();

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            LoadLevel(levelIndex);
        }

        private void BtnPause_Click(object sender, EventArgs e) => TogglePause();

        private void BtnExit_Click(object sender, EventArgs e)
        {
            StopMusic();
            Application.Exit();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopMusic();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    StopMusic();
                    Application.Exit();
                    return;
                }

                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                {
                    if (!started || gameOver) { StartGame(); return; }
                }

                if (e.KeyCode == Keys.R) { LoadLevel(levelIndex); return; }
                if (e.KeyCode == Keys.P) { TogglePause(); return; }

                if (!started || paused || gameOver) return;

                Point nd = dir;
                if (e.KeyCode == Keys.Up) nd = new Point(0, -1);
                else if (e.KeyCode == Keys.Down) nd = new Point(0, 1);
                else if (e.KeyCode == Keys.Left) nd = new Point(-1, 0);
                else if (e.KeyCode == Keys.Right) nd = new Point(1, 0);

                if (nd.X != -dir.X || nd.Y != -dir.Y)
                {
                    nextDir = nd;
                    SystemSounds.Beep.Play();
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка ввода: " + ex.Message); }
        }

        private void StartGame()
        {
            try
            {
                if (gameOver) { LoadLevel(levelIndex); }

                if (started && !paused && !gameOver) return;

                started = true;
                paused = false;
                gameOver = false;

                btnPause.Text = "⏸  ПАУЗА";
                btnStart.Text = "▶  СТАРТ";
                btnStart.BackColor = Color.FromArgb(30, 144, 255);

                gameTimer.Interval = speed;
                gameTimer.Start();
                bonusTimer.Start();
                StartMusic();

                gamePanel.Invalidate();
            }
            catch { }
        }

        private void TogglePause()
        {
            try
            {
                if (gameOver || !started) return;
                paused = !paused;
                btnPause.Text = paused ? "▶  ПРОДОЛЖИТЬ" : "⏸  ПАУЗА";

                if (paused) StopMusic();
                else StartMusic();

                gamePanel.Invalidate();
            }
            catch { }
        }

        /// <summary>УРОВНИ</summary>

        private void LoadLevel(int idx)
        {
            try
            {
                if (gridW <= 0 || gridH <= 0)
                {
                    if (cbDifficulty.SelectedIndex == 0) { gridW = 20; gridH = 15; }
                    else if (cbDifficulty.SelectedIndex == 2) { gridW = 30; gridH = 25; }
                    else { gridW = 25; gridH = 20; }
                }

                levelIndex = idx;
                walls.Clear();
                portals.Clear();

                if (idx == 0)
                {
                    wrap = true;
                }
                else if (idx == 1)
                {
                    wrap = false;
                    for (int x = 0; x < gridW; x++)
                    {
                        walls.Add(new Point(x, 0));
                        walls.Add(new Point(x, gridH - 1));
                    }
                    for (int y = 0; y < gridH; y++)
                    {
                        walls.Add(new Point(0, y));
                        walls.Add(new Point(gridW - 1, y));
                    }
                }
                else if (idx == 2)
                {
                    wrap = false;
                    for (int x = 0; x < gridW; x++)
                    {
                        walls.Add(new Point(x, 0));
                        walls.Add(new Point(x, gridH - 1));
                    }
                    for (int y = 0; y < gridH; y++)
                    {
                        walls.Add(new Point(0, y));
                        walls.Add(new Point(gridW - 1, y));
                    }

                    for (int x = 3; x < gridW / 2 - 2; x++) walls.Add(new Point(x, 4));
                    for (int x = gridW / 2 + 2; x < gridW - 3; x++) walls.Add(new Point(x, gridH - 5));
                    for (int y = 4; y < gridH - 5; y++)
                        if (y < gridH / 2 - 2 || y > gridH / 2 + 2)
                            walls.Add(new Point(gridW / 2, y));

                    portals.Add(new Point(2, 2));
                    portals.Add(new Point(gridW - 3, gridH - 3));
                }

                snake.Clear();
                snake.Add(new Point(5, 5));
                snake.Add(new Point(4, 5));
                snake.Add(new Point(3, 5));
                dir = new Point(1, 0);
                nextDir = dir;
                score = 0;
                speed = baseSpeed;
                gameOver = false;
                paused = false;
                started = false;
                btnPause.Text = "⏸  ПАУЗА";
                btnStart.Text = "▶  СТАРТ";
                btnStart.BackColor = Color.FromArgb(30, 144, 255);

                foods.Clear();
                boostUntil = freezeUntil = ghostUntil = DateTime.MinValue;
                portalPulse = 0;

                SpawnFood();

                gameTimer.Stop();
                bonusTimer.Stop();
                StopMusic();

                lblLevel.Text = idx == 0 ? "🌍 Уровень 1: Открытое поле"
                              : idx == 1 ? "🏟 Уровень 2: Замкнутая арена"
                              : "🌀 Уровень 3: Лабиринт + порталы";
                UpdateStatus();

                /// <summary> Обязательно подгоняем размер поля под новый уровень/сложность</summary>
                FitToScreen();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки уровня: " + ex.Message); }
        }

        /// <summary>ИГРОВОЙ ЦИКЛ</summary>

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!started || paused || gameOver) return;

                portalPulse = (portalPulse + 1) % 10;

                dir = nextDir;
                Point head = snake[0];
                Point nh = new Point(head.X + dir.X, head.Y + dir.Y);

                nh = HandlePortals(nh);

                if (nh.X < 0 || nh.X >= gridW || nh.Y < 0 || nh.Y >= gridH)
                {
                    if (wrap)
                    {
                        nh.X = (nh.X + gridW) % gridW;
                        nh.Y = (nh.Y + gridH) % gridH;
                    }
                    else
                    {
                        GameOver();
                        return;
                    }
                }

                if (walls.Contains(nh)) { GameOver(); return; }

                bool ghost = DateTime.Now < ghostUntil;
                if (!ghost && snake.Contains(nh)) { GameOver(); return; }

                snake.Insert(0, nh);

                Food eaten = foods.FirstOrDefault(f => f.Pos == nh);
                if (eaten != null)
                {
                    score += eaten.Score;
                    foods.Remove(eaten);
                    ApplyBonus(eaten);
                    if (eaten.Type == FoodType.Normal)
                    {
                        speed = Math.Max(50, (int)(speed * speedFactor));
                        gameTimer.Interval = speed;
                        SpawnFood();
                        PlayShortSound(sndEat);
                    }
                }
                else snake.RemoveAt(snake.Count - 1);

                for (int i = foods.Count - 1; i >= 0; i--)
                    if (foods[i].Life > 0 && --foods[i].Life == 0) foods.RemoveAt(i);

                UpdateStatus();
                gamePanel.Invalidate();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка шага игры: " + ex.Message); }
        }

        private Point HandlePortals(Point nh)
        {
            for (int i = 0; i < portals.Count; i++)
            {
                if (nh == portals[i])
                {
                    int j = (i % 2 == 0) ? i + 1 : i - 1;
                    if (j >= 0 && j < portals.Count)
                    {
                        nh = portals[j];
                        SystemSounds.Asterisk.Play();
                    }
                    break;
                }
            }
            return nh;
        }

        private void ApplyBonus(Food f)
        {
            try
            {
                PlayShortSound(sndBonus);

                switch (f.Type)
                {
                    case FoodType.Golden:
                        boostUntil = DateTime.Now.AddSeconds(5);
                        speed = Math.Max(50, speed - 50);
                        gameTimer.Interval = speed;
                        break;
                    case FoodType.Scissors:
                        int n = Math.Min(3, snake.Count - 1);
                        for (int i = 0; i < n; i++) snake.RemoveAt(snake.Count - 1);
                        break;
                    case FoodType.Freeze:
                        freezeUntil = DateTime.Now.AddSeconds(5);
                        gameTimer.Interval = baseSpeed * 2;
                        break;
                    case FoodType.Ghost:
                        ghostUntil = DateTime.Now.AddSeconds(5);
                        break;
                }
            }
            catch { }
        }

        private void SpawnFood()
        {
            try
            {
                Point p = FreeCell();
                if (p.X >= 0) foods.Add(new Food { Pos = p, Type = FoodType.Normal, Score = 10, Life = -1 });
            }
            catch { }
        }

        private void BonusTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!started || paused || gameOver) return;
                if (foods.Count(f => f.Type != FoodType.Normal) >= 3) return;

                int r = rnd.Next(4);
                FoodType t = r == 0 ? FoodType.Golden
                           : r == 1 ? FoodType.Scissors
                           : r == 2 ? FoodType.Freeze : FoodType.Ghost;

                Point p = FreeCell();
                if (p.X >= 0) foods.Add(new Food { Pos = p, Type = t, Score = t == FoodType.Golden ? 20 : 10, Life = 60 });
            }
            catch { }
        }

        private Point FreeCell()
        {
            for (int i = 0; i < 2000; i++)
            {
                int minX = (levelIndex == 0) ? 0 : 1;
                int minY = (levelIndex == 0) ? 0 : 1;
                int maxX = (levelIndex == 0) ? gridW : gridW - 1;
                int maxY = (levelIndex == 0) ? gridH : gridH - 1;

                var p = new Point(rnd.Next(minX, maxX), rnd.Next(minY, maxY));

                if (snake.Contains(p) || walls.Contains(p) || portals.Contains(p)) continue;
                if (foods.Any(f => f.Pos == p)) continue;
                return p;
            }
            return new Point(-1, -1);
        }

        private void GameOver()
        {
            try
            {
                gameOver = true;
                started = true;
                gameTimer.Stop();
                bonusTimer.Stop();
                StopMusic();
                PlayShortSound(sndCrash);

                btnStart.Text = "▶  СТАРТ";
                btnStart.BackColor = Color.FromArgb(30, 144, 255);

                gamePanel.Invalidate();
            }
            catch { }
        }

        private void UpdateStatus()
        {
            try
            {
                lblScore.Text = score.ToString();
                var s = new List<string>();
                if (DateTime.Now < boostUntil) s.Add("⚡ УСКОРЕНИЕ");
                if (DateTime.Now < freezeUntil) s.Add("❄ ЗАМОРОЗКА");
                if (DateTime.Now < ghostUntil) s.Add("👻 ПРИЗРАК");
                lblStatus.Text = s.Count > 0 ? string.Join("  ", s) : "";
            }
            catch { }
        }

        /// <summary>РИСОВАНИЕ</summary>

        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var bg = new SolidBrush(Color.FromArgb(10, 12, 20)))
                    g.FillRectangle(bg, 0, 0, gridW * cell, gridH * cell);

                using (var pen = new Pen(Color.FromArgb(28, 28, 45)))
                {
                    for (int x = 0; x <= gridW; x++) g.DrawLine(pen, x * cell, 0, x * cell, gridH * cell);
                    for (int y = 0; y <= gridH; y++) g.DrawLine(pen, 0, y * cell, gridW * cell, y * cell);
                }

                foreach (var w in walls)
                {
                    var rect = new Rectangle(w.X * cell, w.Y * cell, cell, cell);
                    using (var brush = new SolidBrush(Color.FromArgb(60, 60, 80))) g.FillRectangle(brush, rect);
                    using (var pen = new Pen(Color.FromArgb(120, 120, 160), 1)) g.DrawRectangle(pen, rect);
                }

                foreach (var p in portals)
                {
                    int cx = p.X * cell + cell / 2;
                    int cy = p.Y * cell + cell / 2;
                    int baseR = cell / 2 - 2;
                    for (int k = 0; k < 3; k++)
                    {
                        int r = baseR - k * 3 + (portalPulse % 3);
                        if (r <= 0) continue;
                        using (var pen = new Pen(Color.FromArgb(200 - k * 60, Color.DeepSkyBlue), 2))
                            g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
                    }
                    using (var b = new SolidBrush(Color.FromArgb(180, Color.White)))
                        g.FillEllipse(b, cx - 2, cy - 2, 4, 4);
                }

                foreach (var f in foods)
                {
                    Color c = f.Type == FoodType.Normal ? Color.Crimson
                            : f.Type == FoodType.Golden ? Color.Gold
                            : f.Type == FoodType.Scissors ? Color.Silver
                            : f.Type == FoodType.Freeze ? Color.Cyan
                            : Color.MediumPurple;

                    int x = f.Pos.X * cell, y = f.Pos.Y * cell;
                    int pad = f.Type == FoodType.Normal ? 3 : 2;

                    using (var glow = new SolidBrush(Color.FromArgb(60, c)))
                        g.FillEllipse(glow, x - 2, y - 2, cell + 4, cell + 4);

                    using (var b = new SolidBrush(c))
                        g.FillEllipse(b, x + pad, y + pad, cell - pad * 2, cell - pad * 2);

                    using (var pen = new Pen(Color.White, 1))
                        g.DrawEllipse(pen, x + pad, y + pad, cell - pad * 2, cell - pad * 2);
                }

                bool ghost = DateTime.Now < ghostUntil;
                for (int i = snake.Count - 1; i >= 0; i--)
                {
                    Color c = i == 0 ? Color.LimeGreen
                            : ghost ? Color.FromArgb(120, 0, 255, 0)
                            : Color.FromArgb(40, 160, 60);

                    var rect = new Rectangle(snake[i].X * cell + 1, snake[i].Y * cell + 1, cell - 2, cell - 2);

                    if (i == 0)
                    {
                        using (var glow = new SolidBrush(Color.FromArgb(80, Color.LimeGreen)))
                            g.FillRectangle(glow, rect.X - 3, rect.Y - 3, rect.Width + 6, rect.Height + 6);
                    }

                    using (var b = new SolidBrush(c)) g.FillRectangle(b, rect);
                    using (var pen = new Pen(i == 0 ? Color.White : Color.FromArgb(80, 255, 255, 255), 1))
                        g.DrawRectangle(pen, rect);
                }

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                if (!started && !gameOver)
                {
                    using (var b = new SolidBrush(Color.FromArgb(170, 0, 0, 0)))
                        g.FillRectangle(b, 0, 0, gamePanel.Width, gamePanel.Height);

                    using (var f = new Font("Arial", 46, FontStyle.Bold))
                        g.DrawString(" ГОТОВ?", f, Brushes.LimeGreen, new RectangleF(0, -20, gamePanel.Width, gamePanel.Height), sf);

                    using (var f = new Font("Arial", 26, FontStyle.Bold))
                        g.DrawString("Нажмите  ▶ СТАРТ", f, Brushes.White, new RectangleF(0, 60, gamePanel.Width, gamePanel.Height), sf);

                    using (var f = new Font("Arial", 16, FontStyle.Italic))
                        g.DrawString("или клавишу  ПРОБЕЛ", f, Brushes.Silver, new RectangleF(0, 140, gamePanel.Width, gamePanel.Height), sf);
                }
                else if (gameOver)
                {
                    using (var b = new SolidBrush(Color.FromArgb(190, 0, 0, 0)))
                        g.FillRectangle(b, 0, 0, gamePanel.Width, gamePanel.Height);

                    using (var f = new Font("Arial", 56, FontStyle.Bold))
                        g.DrawString("ИГРА ОКОНЧЕНА", f, Brushes.Red, new RectangleF(0, -30, gamePanel.Width, gamePanel.Height), sf);

                    using (var f = new Font("Arial", 22, FontStyle.Bold))
                        g.DrawString("Счёт: " + score, f, Brushes.Gold, new RectangleF(0, 50, gamePanel.Width, gamePanel.Height), sf);

                    using (var f = new Font("Arial", 18, FontStyle.Bold))
                        g.DrawString("▶ СТАРТ / ПРОБЕЛ / R", f, Brushes.White, new RectangleF(0, 120, gamePanel.Width, gamePanel.Height), sf);
                }
                else if (paused)
                {
                    using (var b = new SolidBrush(Color.FromArgb(170, 0, 0, 0)))
                        g.FillRectangle(b, 0, 0, gamePanel.Width, gamePanel.Height);

                    using (var f = new Font("Arial", 56, FontStyle.Bold))
                        g.DrawString("⏸ ПАУЗА", f, Brushes.Yellow, new RectangleF(0, 0, gamePanel.Width, gamePanel.Height - 40), sf);
                    using (var f = new Font("Arial", 20))
                        g.DrawString("Нажмите P чтобы продолжить", f, Brushes.White, new RectangleF(0, 40, gamePanel.Width, gamePanel.Height), sf);
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка отрисовки: " + ex.Message); }
        }
    }
}