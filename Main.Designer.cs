namespace snake_nazimova
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        //  ЭЛЕМЕНТЫ УПРАВЛЕНИЯ 
        private System.Windows.Forms.Panel gamePanel;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label labelDiff;
        private System.Windows.Forms.ComboBox cbDifficulty;
        private System.Windows.Forms.Label labelLvl;
        private System.Windows.Forms.ComboBox cbLevel;
        private System.Windows.Forms.Label labelVol;
        private System.Windows.Forms.TrackBar tbVolume;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnPause;

        // ИГРОВЫЕ ПОЛЯ 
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
            this.lblScore = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.labelDiff = new System.Windows.Forms.Label();
            this.cbDifficulty = new System.Windows.Forms.ComboBox();
            this.labelLvl = new System.Windows.Forms.Label();
            this.cbLevel = new System.Windows.Forms.ComboBox();
            this.labelVol = new System.Windows.Forms.Label();
            this.tbVolume = new System.Windows.Forms.TrackBar();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.bonusTimer = new System.Windows.Forms.Timer(this.components);

            // ИНИЦИАЛИЗАЦИЯ ПЕРЕМЕННЫХ 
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
            this.rnd = new System.Random();
            this.boostUntil = System.DateTime.MinValue;
            this.freezeUntil = System.DateTime.MinValue;
            this.ghostUntil = System.DateTime.MinValue;

            //  ПАНЕЛЬ ИГРЫ
            this.gamePanel.Location = new System.Drawing.Point(220, 15);
            this.gamePanel.Size = new System.Drawing.Size(650, 650);
            this.gamePanel.BackColor = System.Drawing.Color.FromArgb(15, 15, 25);
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GamePanel_Paint);

            //  МЕНЮ СЛЕВА 
            this.lblScore.Location = new System.Drawing.Point(15, 20);
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblScore.Text = "СЧЕТ: 0";

            this.lblLevel.Location = new System.Drawing.Point(15, 60);
            this.lblLevel.AutoSize = true;
            this.lblLevel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Italic);
            this.lblLevel.ForeColor = System.Drawing.Color.Orange;

            this.lblStatus.Location = new System.Drawing.Point(15, 85);
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Arial", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.Pink;

            this.labelLvl.Location = new System.Drawing.Point(15, 130);
            this.labelLvl.AutoSize = true;
            this.labelLvl.ForeColor = System.Drawing.Color.White;
            this.labelLvl.Text = "Выбрать карту:";

            this.cbLevel.Location = new System.Drawing.Point(15, 155);
            this.cbLevel.Size = new System.Drawing.Size(180, 25);
            this.cbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLevel.Items.AddRange(new object[] { "Уровень 1: Телепорт", "Уровень 2: Арена", "Уровень 3: Лабиринт" });
            this.cbLevel.SelectedIndex = 0;
            this.cbLevel.SelectedIndexChanged += new System.EventHandler(this.CmbLevel_Changed);

            this.labelDiff.Location = new System.Drawing.Point(15, 200);
            this.labelDiff.AutoSize = true;
            this.labelDiff.ForeColor = System.Drawing.Color.White;
            this.labelDiff.Text = "Уровень сложности:";

            this.cbDifficulty.Location = new System.Drawing.Point(15, 225);
            this.cbDifficulty.Size = new System.Drawing.Size(180, 25);
            this.cbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDifficulty.Items.AddRange(new object[] { "Легко", "Средне", "Сложно" });
            this.cbDifficulty.SelectedIndex = 1;
            this.cbDifficulty.SelectedIndexChanged += new System.EventHandler(this.CmbDifficulty_Changed);

            this.labelVol.Location = new System.Drawing.Point(15, 270);
            this.labelVol.AutoSize = true;
            this.labelVol.ForeColor = System.Drawing.Color.White;
            this.labelVol.Text = "Громкость звуков:";

            this.tbVolume.Location = new System.Drawing.Point(15, 295);
            this.tbVolume.Size = new System.Drawing.Size(180, 45);
            this.tbVolume.Minimum = 0;
            this.tbVolume.Maximum = 100;
            this.tbVolume.Value = 50;
            this.tbVolume.Scroll += new System.EventHandler(this.TbVolume_Scroll);

            this.btnRestart.Location = new System.Drawing.Point(15, 380);
            this.btnRestart.Size = new System.Drawing.Size(180, 40);
            this.btnRestart.Text = "Новая игра";
            this.btnRestart.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Click += new System.EventHandler(this.BtnRestart_Click);

            this.btnPause.Location = new System.Drawing.Point(15, 430);
            this.btnPause.Size = new System.Drawing.Size(180, 40);
            this.btnPause.Text = "Пауза";
            this.btnPause.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);

            // НАСТРОЙКИ ФОРМЫ 
            this.ClientSize = new System.Drawing.Size(890, 680);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 40);
            this.KeyPreview = true;
            this.Text = "Snake Game - Project";

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);

            this.Controls.Add(this.gamePanel);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.labelLvl);
            this.Controls.Add(this.cbLevel);
            this.Controls.Add(this.labelDiff);
            this.Controls.Add(this.cbDifficulty);
            this.Controls.Add(this.labelVol);
            this.Controls.Add(this.tbVolume);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.btnPause);
        }
    }
}