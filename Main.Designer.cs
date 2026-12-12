namespace snake_nazimova
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // ==================== ЭЛЕМЕНТЫ УПРАВЛЕНИЯ ====================
        private System.Windows.Forms.Panel gamePanel;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblScoreCaption;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label labelDiff;
        private System.Windows.Forms.ComboBox cbDifficulty;
        private System.Windows.Forms.Label labelLvl;
        private System.Windows.Forms.ComboBox cbLevel;
        private System.Windows.Forms.Label labelVol;
        private System.Windows.Forms.TrackBar tbVolume;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblControlsTitle;
        private System.Windows.Forms.Label lblControls;
        private System.Windows.Forms.Label lblLegendTitle;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.Label lblFooter;

        // ==================== ИГРОВЫЕ ПОЛЯ ====================
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer bonusTimer;

        private System.Collections.Generic.List<System.Drawing.Point> snake { get; set; } = new System.Collections.Generic.List<System.Drawing.Point>();
        private System.Collections.Generic.List<Food> foods { get; set; } = new System.Collections.Generic.List<Food>();
        private System.Collections.Generic.List<System.Drawing.Point> walls { get; set; } = new System.Collections.Generic.List<System.Drawing.Point>();
        private System.Collections.Generic.List<System.Drawing.Point> portals { get; set; } = new System.Collections.Generic.List<System.Drawing.Point>();

        private System.Drawing.Point dir;
        private System.Drawing.Point nextDir;
        private int gridW;
        private int gridH;
        private int cell;
        private int baseSpeed;
        private int speed;
        private double speedFactor;
        private bool wrap;
        private int score;
        private int levelIndex;
        private bool gameOver;
        private bool paused;
        private bool started;
        private System.Random rnd;
        private System.DateTime boostUntil;
        private System.DateTime freezeUntil;
        private System.DateTime ghostUntil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.gamePanel = new System.Windows.Forms.Panel();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblScoreCaption = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.labelDiff = new System.Windows.Forms.Label();
            this.cbDifficulty = new System.Windows.Forms.ComboBox();
            this.labelLvl = new System.Windows.Forms.Label();
            this.cbLevel = new System.Windows.Forms.ComboBox();
            this.labelVol = new System.Windows.Forms.Label();
            this.tbVolume = new System.Windows.Forms.TrackBar();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblControlsTitle = new System.Windows.Forms.Label();
            this.lblControls = new System.Windows.Forms.Label();
            this.lblLegendTitle = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.bonusTimer = new System.Windows.Forms.Timer(this.components);

            // === ИНИЦИАЛИЗАЦИЯ ПЕРЕМЕННЫХ ===
            this.dir = new System.Drawing.Point(1, 0);
            this.nextDir = new System.Drawing.Point(1, 0);
            this.gridW = 25;
            this.gridH = 20;
            this.cell = 25;
            this.baseSpeed = 180;
            this.speed = 180;
            this.speedFactor = 0.97;
            this.wrap = false;
            this.score = 0;
            this.levelIndex = 0;
            this.gameOver = false;
            this.paused = false;
            this.started = false;
            this.rnd = new System.Random();
            this.boostUntil = System.DateTime.MinValue;
            this.freezeUntil = System.DateTime.MinValue;
            this.ghostUntil = System.DateTime.MinValue;

            // === БОКОВАЯ ПАНЕЛЬ ===
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Size = new System.Drawing.Size(340, 1000);
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(18, 18, 30);

            // === ЗАГОЛОВОК ===
            this.lblTitle.Text = "🐍 ЗМЕЙКА";
            this.lblTitle.Location = new System.Drawing.Point(15, 12);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 26F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.LimeGreen;

            // === СЧЁТ ===
            this.lblScoreCaption.Text = "СЧЁТ";
            this.lblScoreCaption.Location = new System.Drawing.Point(15, 68);
            this.lblScoreCaption.AutoSize = true;
            this.lblScoreCaption.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.lblScoreCaption.ForeColor = System.Drawing.Color.Gray;

            this.lblScore.Text = "0";
            this.lblScore.Location = new System.Drawing.Point(15, 92);
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Consolas", 40F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.LimeGreen;

            // === УРОВЕНЬ ===
            this.lblLevel.Location = new System.Drawing.Point(15, 158);
            this.lblLevel.AutoSize = true;
            this.lblLevel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.Orange;

            // === СТАТУС ЭФФЕКТОВ ===
            this.lblStatus.Location = new System.Drawing.Point(15, 185);
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Pink;

            // === ВЫБОР КАРТЫ ===
            this.labelLvl.Location = new System.Drawing.Point(15, 222);
            this.labelLvl.AutoSize = true;
            this.labelLvl.ForeColor = System.Drawing.Color.White;
            this.labelLvl.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.labelLvl.Text = "🗺  КАРТА:";

            this.cbLevel.Location = new System.Drawing.Point(15, 250);
            this.cbLevel.Size = new System.Drawing.Size(310, 34);
            this.cbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbLevel.BackColor = System.Drawing.Color.FromArgb(40, 40, 55);
            this.cbLevel.ForeColor = System.Drawing.Color.White;
            this.cbLevel.Font = new System.Drawing.Font("Arial", 12F);
            this.cbLevel.Items.AddRange(new object[] { "Уровень 1: Телепорт", "Уровень 2: Арена", "Уровень 3: Лабиринт" });
            this.cbLevel.SelectedIndex = 0;
            this.cbLevel.SelectedIndexChanged += new System.EventHandler(this.CmbLevel_Changed);

            // === СЛОЖНОСТЬ ===
            this.labelDiff.Location = new System.Drawing.Point(15, 298);
            this.labelDiff.AutoSize = true;
            this.labelDiff.ForeColor = System.Drawing.Color.White;
            this.labelDiff.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.labelDiff.Text = "⚙  СЛОЖНОСТЬ:";

            this.cbDifficulty.Location = new System.Drawing.Point(15, 326);
            this.cbDifficulty.Size = new System.Drawing.Size(310, 34);
            this.cbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDifficulty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbDifficulty.BackColor = System.Drawing.Color.FromArgb(40, 40, 55);
            this.cbDifficulty.ForeColor = System.Drawing.Color.White;
            this.cbDifficulty.Font = new System.Drawing.Font("Arial", 12F);
            this.cbDifficulty.Items.AddRange(new object[] { "Легко", "Средне", "Сложно" });
            this.cbDifficulty.SelectedIndex = 1;
            this.cbDifficulty.SelectedIndexChanged += new System.EventHandler(this.CmbDifficulty_Changed);

            // === ГРОМКОСТЬ ===
            this.labelVol.Location = new System.Drawing.Point(15, 376);
            this.labelVol.AutoSize = true;
            this.labelVol.ForeColor = System.Drawing.Color.White;
            this.labelVol.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.labelVol.Text = "🔊  ГРОМКОСТЬ:";

            this.tbVolume.Location = new System.Drawing.Point(15, 404);
            this.tbVolume.Size = new System.Drawing.Size(310, 60);
            this.tbVolume.Minimum = 0;
            this.tbVolume.Maximum = 100;
            this.tbVolume.Value = 50;
            this.tbVolume.Scroll += new System.EventHandler(this.TbVolume_Scroll);

            // === КНОПКА СТАРТ ===
            this.btnStart.Location = new System.Drawing.Point(15, 480);
            this.btnStart.Size = new System.Drawing.Size(310, 62);
            this.btnStart.Text = "▶  СТАРТ";
            this.btnStart.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(30, 144, 255);
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.btnStart.FlatAppearance.BorderSize = 3;
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);

            // === КНОПКА НОВАЯ ИГРА ===
            this.btnRestart.Location = new System.Drawing.Point(15, 554);
            this.btnRestart.Size = new System.Drawing.Size(310, 58);
            this.btnRestart.Text = "🔄  ЗАНОВО";
            this.btnRestart.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold);
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.FlatAppearance.BorderColor = System.Drawing.Color.LimeGreen;
            this.btnRestart.FlatAppearance.BorderSize = 3;
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.Click += new System.EventHandler(this.BtnRestart_Click);

            // === КНОПКА ПАУЗА ===
            this.btnPause.Location = new System.Drawing.Point(15, 624);
            this.btnPause.Size = new System.Drawing.Size(310, 58);
            this.btnPause.Text = "⏸  ПАУЗА";
            this.btnPause.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.BackColor = System.Drawing.Color.FromArgb(70, 50, 140);
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.FlatAppearance.BorderColor = System.Drawing.Color.MediumPurple;
            this.btnPause.FlatAppearance.BorderSize = 3;
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);

            // === КНОПКА ВЫХОД ===
            this.btnExit.Location = new System.Drawing.Point(15, 694);
            this.btnExit.Size = new System.Drawing.Size(310, 45);
            this.btnExit.Text = "🚪  ВЫХОД";
            this.btnExit.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(180, 50, 50);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnExit.FlatAppearance.BorderSize = 2;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);

            // === УПРАВЛЕНИЕ ===
            this.lblControlsTitle.Location = new System.Drawing.Point(15, 752);
            this.lblControlsTitle.AutoSize = true;
            this.lblControlsTitle.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblControlsTitle.ForeColor = System.Drawing.Color.Gold;
            this.lblControlsTitle.Text = "🎮  УПРАВЛЕНИЕ";

            this.lblControls.Location = new System.Drawing.Point(15, 782);
            this.lblControls.AutoSize = true;
            this.lblControls.Font = new System.Drawing.Font("Consolas", 12F);
            this.lblControls.ForeColor = System.Drawing.Color.Silver;
            this.lblControls.Text = "↑ ↓ ← →  — движение\r\nP  — пауза\r\nR  — заново\r\nEsc — выход\r\n\r\nНельзя разворачиваться\r\nна 180°!";

            // === ЛЕГЕНДА ===
            this.lblLegendTitle.Location = new System.Drawing.Point(15, 900);
            this.lblLegendTitle.AutoSize = true;
            this.lblLegendTitle.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblLegendTitle.ForeColor = System.Drawing.Color.Gold;

            this.lblLegend.Location = new System.Drawing.Point(15, 930);
            this.lblLegend.AutoSize = true;
            this.lblLegend.Font = new System.Drawing.Font("Consolas", 11F);
            this.lblLegend.ForeColor = System.Drawing.Color.Silver;
            this.lblLegend.Text = "🔴 Красное  — +10\r\n🟡 Золото    — +20 / ускор.\r\n⚪ Ножницы  — короче\r\n🔵 Заморозка — медленно\r\n🟣 Призрак   — сквозь себя";

            // === ФУТЕР ===
            this.lblFooter.Location = new System.Drawing.Point(15, 1050);
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Italic);
            this.lblFooter.ForeColor = System.Drawing.Color.DimGray;

            this.sidePanel.Controls.Add(this.lblTitle);
            this.sidePanel.Controls.Add(this.lblScoreCaption);
            this.sidePanel.Controls.Add(this.lblScore);
            this.sidePanel.Controls.Add(this.lblLevel);
            this.sidePanel.Controls.Add(this.lblStatus);
            this.sidePanel.Controls.Add(this.labelLvl);
            this.sidePanel.Controls.Add(this.cbLevel);
            this.sidePanel.Controls.Add(this.labelDiff);
            this.sidePanel.Controls.Add(this.cbDifficulty);
            this.sidePanel.Controls.Add(this.labelVol);
            this.sidePanel.Controls.Add(this.tbVolume);
            this.sidePanel.Controls.Add(this.btnStart);
            this.sidePanel.Controls.Add(this.btnRestart);
            this.sidePanel.Controls.Add(this.btnPause);
            this.sidePanel.Controls.Add(this.btnExit);
            this.sidePanel.Controls.Add(this.lblControlsTitle);
            this.sidePanel.Controls.Add(this.lblControls);
            this.sidePanel.Controls.Add(this.lblLegendTitle);
            this.sidePanel.Controls.Add(this.lblLegend);
            this.sidePanel.Controls.Add(this.lblFooter);

            // === ПАНЕЛЬ ИГРЫ ===
            this.gamePanel.Location = new System.Drawing.Point(360, 15);
            this.gamePanel.Size = new System.Drawing.Size(850, 850);
            this.gamePanel.BackColor = System.Drawing.Color.FromArgb(10, 12, 20);
            this.gamePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GamePanel_Paint);

            // === НАСТРОЙКИ ФОРМЫ (НА ВЕСЬ ЭКРАН) ===
            this.ClientSize = new System.Drawing.Size(1230, 880);
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 35);
            this.KeyPreview = true;
            this.Text = "🐍 ЗМЕЙКА — Неоновая версия 🐍";
            this.Font = new System.Drawing.Font("Arial", 10F);

            // Полноэкранный режим
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;

            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);

            this.Controls.Add(this.sidePanel);
            this.Controls.Add(this.gamePanel);
        }
    }
}