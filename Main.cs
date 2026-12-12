using System;
using System.Collections.Generic;
using System.Drawing;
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
        private double currentVolume = 0.5; /// <summary>Текущая громкость (0.0 - 1.0)</summary>

        public MainForm()
        {
            try
            {
                InitializeComponent();

                /// <summary>Анти-мерцание</summary>
                typeof(Panel).InvokeMember("DoubleBuffered",
                    BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                    null, gamePanel, new object[] { true });

                InitSounds();
                InitTimers();
                LoadLevel(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка инициализации: " + ex.Message);
            }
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
                    keyData == Keys.R || keyData == Keys.P)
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

        private void BtnRestart_Click(object sender, EventArgs e) => LoadLevel(levelIndex);
        private void BtnPause_Click(object sender, EventArgs e) => TogglePause();

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopMusic();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.R) { LoadLevel(levelIndex); return; }
                if (e.KeyCode == Keys.P) { TogglePause(); return; }
                if (paused || gameOver) return;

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
            catch (Exception ex) { MessageBox.Show("Ввод: " + ex.Message); }
        }

        private void TogglePause()
        {
            try
            {
                if (gameOver) return;
                paused = !paused;
                btnPause.Text = paused ? "Продолжить" : "Пауза";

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

                int safeW = Math.Max(1, gridW);
                int safeH = Math.Max(1, gridH);
                cell = Math.Max(1, Math.Min(650 / safeW, 650 / safeH));

                gamePanel.Size = new Size(cell * gridW, cell * gridH);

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
                btnPause.Text = "Пауза";
                foods.Clear();
                boostUntil = freezeUntil = ghostUntil = DateTime.MinValue;
                portalPulse = 0;

                SpawnFood();

                gameTimer.Interval = speed;
                gameTimer.Start();
                bonusTimer.Start();

                StartMusic();

                lblLevel.Text = idx == 0 ? "Уровень 1: Открытое поле "
                              : idx == 1 ? "Уровень 2: Замкнутая арена"
                              : "Уровень 3: Лабиринт";
                UpdateStatus();
                gamePanel.Invalidate();
            }
            catch (Exception ex) { MessageBox.Show("Загрузка уровня: " + ex.Message); }
        }

        /// <summary>ИГРОВОЙ ЦИКЛ</summary>

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (paused || gameOver) return;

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
            catch (Exception ex) { MessageBox.Show("Шаг игры: " + ex.Message); }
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
                if (paused || gameOver) return;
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
                gameTimer.Stop();
                bonusTimer.Stop();
                StopMusic();
                PlayShortSound(sndCrash);
                gamePanel.Invalidate();
            }
            catch { }
        }

        private void UpdateStatus()
        {
            try
            {
                lblScore.Text = "СЧЕТ: " + score;
                var s = new List<string>();
                if (DateTime.Now < boostUntil) s.Add("Ускорение");
                if (DateTime.Now < freezeUntil) s.Add("Заморозка");
                if (DateTime.Now < ghostUntil) s.Add("Призрак");
                lblStatus.Text = s.Count > 0 ? "Эффекты: " + string.Join(", ", s) : "";
            }
            catch { }
        }

        /// <summary>РИСОВАНИЕ</summary> 

        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;

                using (var pen = new Pen(Color.FromArgb(30, 30, 40)))
                {
                    for (int x = 0; x <= gridW; x++) g.DrawLine(pen, x * cell, 0, x * cell, gridH * cell);
                    for (int y = 0; y <= gridH; y++) g.DrawLine(pen, 0, y * cell, gridW * cell, y * cell);
                }

                foreach (var w in walls)
                {
                    var rect = new Rectangle(w.X * cell, w.Y * cell, cell, cell);
                    using (var brush = new SolidBrush(Color.DimGray)) g.FillRectangle(brush, rect);
                    using (var pen = new Pen(Color.Gray, 1)) g.DrawRectangle(pen, rect);
                }

                foreach (var p in portals)
                {
                    int offset = (portalPulse % 5);
                    int size = cell - 6 - offset * 2;
                    if (size < 2) size = 2;

                    using (var brush = new SolidBrush(Color.DeepSkyBlue))
                        g.FillEllipse(brush, p.X * cell + 3 + offset, p.Y * cell + 3 + offset, size, size);

                    using (var pen = new Pen(Color.White, 1))
                        g.DrawEllipse(pen, p.X * cell + 3 + offset, p.Y * cell + 3 + offset, size, size);
                }

                foreach (var f in foods)
                {
                    Color c = f.Type == FoodType.Normal ? Color.Red
                            : f.Type == FoodType.Golden ? Color.Gold
                            : f.Type == FoodType.Scissors ? Color.Silver
                            : f.Type == FoodType.Freeze ? Color.Cyan
                            : Color.MediumPurple;

                    using (var b = new SolidBrush(c))
                        g.FillEllipse(b, f.Pos.X * cell + 2, f.Pos.Y * cell + 2, cell - 4, cell - 4);
                }

                bool ghost = DateTime.Now < ghostUntil;
                for (int i = 0; i < snake.Count; i++)
                {
                    Color c = i == 0 ? Color.LimeGreen
                            : ghost ? Color.FromArgb(120, 0, 255, 0)
                            : Color.Green;
                    using (var b = new SolidBrush(c))
                        g.FillRectangle(b, snake[i].X * cell + 1, snake[i].Y * cell + 1, cell - 2, cell - 2);
                }

                if (gameOver)
                {
                    using (var f = new Font("Arial", 30, FontStyle.Bold))
                        g.DrawString("GAME OVER", f, Brushes.Red, 130, gamePanel.Height / 2 - 30);
                    using (var f = new Font("Arial", 14))
                        g.DrawString("Нажмите R", f, Brushes.White, 260, gamePanel.Height / 2 + 20);
                }
                else if (paused)
                {
                    using (var f = new Font("Arial", 30, FontStyle.Bold))
                        g.DrawString("ПАУЗА", f, Brushes.Yellow, 240, gamePanel.Height / 2 - 30);
                }
            }
            catch (Exception ex) { MessageBox.Show("Отрисовка: " + ex.Message); }
        }
    }
}