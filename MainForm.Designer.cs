namespace snake_nazimova
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel gamePanel, sidePanel;
        private System.Windows.Forms.Label lblTitle, lblScore, lblScoreCaption, lblLevel, lblStatus, labelDiff, labelLvl, labelVol;
        private System.Windows.Forms.ComboBox cbDifficulty, cbLevel;
        private System.Windows.Forms.TrackBar tbVolume;
        private System.Windows.Forms.Button btnStart, btnRestart, btnPause, btnExit;
        private System.Windows.Forms.Label lblControlsTitle, lblControls, lblLegendTitle, lblLegend, lblFooter;
        private System.Windows.Forms.Timer gameTimer, bonusTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.gamePanel = new System.Windows.Forms.Panel();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblScoreCaption = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.labelLvl = new System.Windows.Forms.Label();
            this.cbLevel = new System.Windows.Forms.ComboBox();
            this.labelDiff = new System.Windows.Forms.Label();
            this.cbDifficulty = new System.Windows.Forms.ComboBox();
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
            this.sidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbVolume)).BeginInit();
            this.SuspendLayout();
            // 
            // gamePanel
            // 
            this.gamePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(12)))), ((int)(((byte)(20)))));
            this.gamePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gamePanel.Location = new System.Drawing.Point(360, 15);
            this.gamePanel.Name = "gamePanel";
            this.gamePanel.Size = new System.Drawing.Size(850, 850);
            this.gamePanel.TabIndex = 1;
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GamePanel_Paint);
            // 
            // sidePanel
            // 
            this.sidePanel.AutoScroll = true;
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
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
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(340, 1080);
            this.sidePanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 26F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblTitle.Location = new System.Drawing.Point(15, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(193, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🐍 ЗМЕЙКА";
            // 
            // lblScoreCaption
            // 
            this.lblScoreCaption.AutoSize = true;
            this.lblScoreCaption.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.lblScoreCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblScoreCaption.Location = new System.Drawing.Point(15, 68);
            this.lblScoreCaption.Name = "lblScoreCaption";
            this.lblScoreCaption.Size = new System.Drawing.Size(59, 21);
            this.lblScoreCaption.TabIndex = 1;
            this.lblScoreCaption.Text = "СЧЁТ";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Consolas", 40F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblScore.Location = new System.Drawing.Point(15, 92);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(57, 64);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "0";
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.Orange;
            this.lblLevel.Location = new System.Drawing.Point(15, 158);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(0, 19);
            this.lblLevel.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Pink;
            this.lblStatus.Location = new System.Drawing.Point(15, 185);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 19);
            this.lblStatus.TabIndex = 4;
            // 
            // labelLvl
            // 
            this.labelLvl.AutoSize = true;
            this.labelLvl.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.labelLvl.ForeColor = System.Drawing.Color.White;
            this.labelLvl.Location = new System.Drawing.Point(15, 222);
            this.labelLvl.Name = "labelLvl";
            this.labelLvl.Size = new System.Drawing.Size(108, 21);
            this.labelLvl.TabIndex = 5;
            this.labelLvl.Text = "🗺  КАРТА:";
            // 
            // cbLevel
            // 
            this.cbLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.cbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbLevel.Font = new System.Drawing.Font("Arial", 12F);
            this.cbLevel.ForeColor = System.Drawing.Color.White;
            this.cbLevel.Items.AddRange(new object[] {
            "Уровень 1: Телепорт",
            "Уровень 2: Арена",
            "Уровень 3: Лабиринт"});
            this.cbLevel.Location = new System.Drawing.Point(15, 250);
            this.cbLevel.Name = "cbLevel";
            this.cbLevel.Size = new System.Drawing.Size(310, 26);
            this.cbLevel.TabIndex = 6;
            this.cbLevel.TabStop = false;
            this.cbLevel.SelectedIndexChanged += new System.EventHandler(this.CmbLevel_Changed);
            // 
            // labelDiff
            // 
            this.labelDiff.AutoSize = true;
            this.labelDiff.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.labelDiff.ForeColor = System.Drawing.Color.White;
            this.labelDiff.Location = new System.Drawing.Point(15, 298);
            this.labelDiff.Name = "labelDiff";
            this.labelDiff.Size = new System.Drawing.Size(170, 21);
            this.labelDiff.TabIndex = 7;
            this.labelDiff.Text = "⚙  СЛОЖНОСТЬ:";
            // 
            // cbDifficulty
            // 
            this.cbDifficulty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.cbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDifficulty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbDifficulty.Font = new System.Drawing.Font("Arial", 12F);
            this.cbDifficulty.ForeColor = System.Drawing.Color.White;
            this.cbDifficulty.Items.AddRange(new object[] {
            "Легко",
            "Средне",
            "Сложно"});
            this.cbDifficulty.Location = new System.Drawing.Point(15, 326);
            this.cbDifficulty.Name = "cbDifficulty";
            this.cbDifficulty.Size = new System.Drawing.Size(310, 26);
            this.cbDifficulty.TabIndex = 8;
            this.cbDifficulty.TabStop = false;
            this.cbDifficulty.SelectedIndexChanged += new System.EventHandler(this.CmbDifficulty_Changed);
            // 
            // labelVol
            // 
            this.labelVol.AutoSize = true;
            this.labelVol.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.labelVol.ForeColor = System.Drawing.Color.White;
            this.labelVol.Location = new System.Drawing.Point(15, 376);
            this.labelVol.Name = "labelVol";
            this.labelVol.Size = new System.Drawing.Size(162, 21);
            this.labelVol.TabIndex = 9;
            this.labelVol.Text = "🔊  ГРОМКОСТЬ:";
            // 
            // tbVolume
            // 
            this.tbVolume.Location = new System.Drawing.Point(15, 404);
            this.tbVolume.Maximum = 100;
            this.tbVolume.Name = "tbVolume";
            this.tbVolume.Size = new System.Drawing.Size(310, 45);
            this.tbVolume.TabIndex = 10;
            this.tbVolume.TabStop = false;
            this.tbVolume.Value = 50;
            this.tbVolume.Scroll += new System.EventHandler(this.TbVolume_Scroll);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.btnStart.FlatAppearance.BorderSize = 3;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(15, 480);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(310, 62);
            this.btnStart.TabIndex = 11;
            this.btnStart.TabStop = false;
            this.btnStart.Text = "▶  СТАРТ";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.FlatAppearance.BorderColor = System.Drawing.Color.LimeGreen;
            this.btnRestart.FlatAppearance.BorderSize = 3;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold);
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.Location = new System.Drawing.Point(15, 554);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(310, 58);
            this.btnRestart.TabIndex = 12;
            this.btnRestart.TabStop = false;
            this.btnRestart.Text = "🔄  ЗАНОВО";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.BtnRestart_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(50)))), ((int)(((byte)(140)))));
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.FlatAppearance.BorderColor = System.Drawing.Color.MediumPurple;
            this.btnPause.FlatAppearance.BorderSize = 3;
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Location = new System.Drawing.Point(15, 624);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(310, 58);
            this.btnPause.TabIndex = 13;
            this.btnPause.TabStop = false;
            this.btnPause.Text = "⏸  ПАУЗА";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnExit.FlatAppearance.BorderSize = 2;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(15, 694);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(310, 45);
            this.btnExit.TabIndex = 14;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "🚪  ВЫХОД";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // lblControlsTitle
            // 
            this.lblControlsTitle.AutoSize = true;
            this.lblControlsTitle.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblControlsTitle.ForeColor = System.Drawing.Color.Gold;
            this.lblControlsTitle.Location = new System.Drawing.Point(15, 752);
            this.lblControlsTitle.Name = "lblControlsTitle";
            this.lblControlsTitle.Size = new System.Drawing.Size(171, 22);
            this.lblControlsTitle.TabIndex = 15;
            this.lblControlsTitle.Text = "🎮  УПРАВЛЕНИЕ";
            // 
            // lblControls
            // 
            this.lblControls.AutoSize = true;
            this.lblControls.Font = new System.Drawing.Font("Consolas", 12F);
            this.lblControls.ForeColor = System.Drawing.Color.Silver;
            this.lblControls.Location = new System.Drawing.Point(15, 782);
            this.lblControls.Name = "lblControls";
            this.lblControls.Size = new System.Drawing.Size(207, 133);
            this.lblControls.TabIndex = 16;
            this.lblControls.Text = "↑ ↓ ← →  — движение\r\nP  — пауза\r\nR  — заново\r\nEsc — выход\r\n\r\nНельзя разворачивать" +
    "ся\r\nна 180°!";
            // 
            // lblLegendTitle
            // 
            this.lblLegendTitle.AutoSize = true;
            this.lblLegendTitle.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblLegendTitle.ForeColor = System.Drawing.Color.Gold;
            this.lblLegendTitle.Location = new System.Drawing.Point(15, 900);
            this.lblLegendTitle.Name = "lblLegendTitle";
            this.lblLegendTitle.Size = new System.Drawing.Size(0, 22);
            this.lblLegendTitle.TabIndex = 17;
            // 
            // lblLegend
            // 
            this.lblLegend.AutoSize = true;
            this.lblLegend.Font = new System.Drawing.Font("Consolas", 11F);
            this.lblLegend.ForeColor = System.Drawing.Color.Silver;
            this.lblLegend.Location = new System.Drawing.Point(15, 930);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new System.Drawing.Size(223, 90);
            this.lblLegend.TabIndex = 18;
            this.lblLegend.Text = "🔴 Красное  — +10\r\n🟡 Золото    — +20 / ускор.\r\n⚪ Ножницы  — короче\r\n🔵 Заморозка" +
    " — медленно\r\n🟣 Призрак   — сквозь себя";
            // 
            // lblFooter
            // 
            this.lblFooter.Location = new System.Drawing.Point(0, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(100, 23);
            this.lblFooter.TabIndex = 0;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1230, 880);
            this.Controls.Add(this.sidePanel);
            this.Controls.Add(this.gamePanel);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🐍 ЗМЕЙКА";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.sidePanel.ResumeLayout(false);
            this.sidePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbVolume)).EndInit();
            this.ResumeLayout(false);

        }
    }
}