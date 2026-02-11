namespace PetSimulator
{
    partial class MainGameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainGameForm));
            this.picPet = new System.Windows.Forms.PictureBox();
            this.barHappiness = new System.Windows.Forms.ProgressBar();
            this.lblPetName = new System.Windows.Forms.Label();
            this.barSadness = new System.Windows.Forms.ProgressBar();
            this.barHunger = new System.Windows.Forms.ProgressBar();
            this.lblHappiness = new System.Windows.Forms.Label();
            this.lblSadness = new System.Windows.Forms.Label();
            this.lblHunger = new System.Windows.Forms.Label();
            this.timeStats = new System.Windows.Forms.Timer(this.components);
            this.btnFeed = new System.Windows.Forms.PictureBox();
            this.btnPlay = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picPet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPlay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // picPet
            // 
            this.picPet.BackColor = System.Drawing.Color.Transparent;
            this.picPet.Location = new System.Drawing.Point(346, 65);
            this.picPet.Name = "picPet";
            this.picPet.Size = new System.Drawing.Size(200, 200);
            this.picPet.TabIndex = 0;
            this.picPet.TabStop = false;
            // 
            // barHappiness
            // 
            this.barHappiness.BackColor = System.Drawing.Color.HotPink;
            this.barHappiness.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.barHappiness.Location = new System.Drawing.Point(150, 102);
            this.barHappiness.Name = "barHappiness";
            this.barHappiness.Size = new System.Drawing.Size(136, 29);
            this.barHappiness.TabIndex = 1;
            // 
            // lblPetName
            // 
            this.lblPetName.AutoSize = true;
            this.lblPetName.BackColor = System.Drawing.Color.Transparent;
            this.lblPetName.Font = new System.Drawing.Font("Poppins SemiBold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPetName.Location = new System.Drawing.Point(376, 9);
            this.lblPetName.Name = "lblPetName";
            this.lblPetName.Size = new System.Drawing.Size(0, 42);
            this.lblPetName.TabIndex = 2;
            // 
            // barSadness
            // 
            this.barSadness.BackColor = System.Drawing.Color.LightBlue;
            this.barSadness.Location = new System.Drawing.Point(150, 150);
            this.barSadness.Name = "barSadness";
            this.barSadness.Size = new System.Drawing.Size(136, 29);
            this.barSadness.TabIndex = 3;
            // 
            // barHunger
            // 
            this.barHunger.BackColor = System.Drawing.Color.Orange;
            this.barHunger.Location = new System.Drawing.Point(150, 193);
            this.barHunger.Name = "barHunger";
            this.barHunger.Size = new System.Drawing.Size(136, 29);
            this.barHunger.TabIndex = 4;
            // 
            // lblHappiness
            // 
            this.lblHappiness.AutoSize = true;
            this.lblHappiness.BackColor = System.Drawing.Color.Transparent;
            this.lblHappiness.Font = new System.Drawing.Font("Script MT Bold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHappiness.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblHappiness.Location = new System.Drawing.Point(2, 102);
            this.lblHappiness.Name = "lblHappiness";
            this.lblHappiness.Size = new System.Drawing.Size(148, 29);
            this.lblHappiness.TabIndex = 5;
            this.lblHappiness.Text = "😊Happiness";
            // 
            // lblSadness
            // 
            this.lblSadness.AutoSize = true;
            this.lblSadness.BackColor = System.Drawing.Color.Transparent;
            this.lblSadness.Font = new System.Drawing.Font("Script MT Bold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSadness.ForeColor = System.Drawing.Color.Black;
            this.lblSadness.Location = new System.Drawing.Point(12, 150);
            this.lblSadness.Name = "lblSadness";
            this.lblSadness.Size = new System.Drawing.Size(120, 29);
            this.lblSadness.TabIndex = 6;
            this.lblSadness.Text = "😔Sadness";
            // 
            // lblHunger
            // 
            this.lblHunger.AutoSize = true;
            this.lblHunger.BackColor = System.Drawing.Color.Transparent;
            this.lblHunger.Font = new System.Drawing.Font("Script MT Bold", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHunger.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblHunger.Location = new System.Drawing.Point(18, 193);
            this.lblHunger.Name = "lblHunger";
            this.lblHunger.Size = new System.Drawing.Size(109, 29);
            this.lblHunger.TabIndex = 7;
            this.lblHunger.Text = "🍕Hunger";
            // 
            // timeStats
            // 
            this.timeStats.Enabled = true;
            this.timeStats.Interval = 5000;
            this.timeStats.Tick += new System.EventHandler(this.timerStats_Tick);
            // 
            // btnFeed
            // 
            this.btnFeed.BackColor = System.Drawing.Color.Transparent;
            this.btnFeed.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnFeed.BackgroundImage")));
            this.btnFeed.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFeed.Location = new System.Drawing.Point(164, 312);
            this.btnFeed.Name = "btnFeed";
            this.btnFeed.Size = new System.Drawing.Size(102, 105);
            this.btnFeed.TabIndex = 11;
            this.btnFeed.TabStop = false;
            this.btnFeed.Click += new System.EventHandler(this.btnFeed_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.BackColor = System.Drawing.Color.Transparent;
            this.btnPlay.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPlay.BackgroundImage")));
            this.btnPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPlay.Location = new System.Drawing.Point(317, 312);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(100, 105);
            this.btnPlay.TabIndex = 12;
            this.btnPlay.TabStop = false;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(456, 312);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 105);
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.btnRest_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(497, 437);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 49);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.PaleVioletRed;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExit.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Black;
            this.btnExit.Location = new System.Drawing.Point(624, 437);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(110, 49);
            this.btnExit.TabIndex = 15;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // MainGameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(785, 514);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnFeed);
            this.Controls.Add(this.lblHunger);
            this.Controls.Add(this.lblSadness);
            this.Controls.Add(this.lblHappiness);
            this.Controls.Add(this.barHunger);
            this.Controls.Add(this.barSadness);
            this.Controls.Add(this.lblPetName);
            this.Controls.Add(this.barHappiness);
            this.Controls.Add(this.picPet);
            this.Name = "MainGameForm";
            this.Text = "MainGameForm";
            ((System.ComponentModel.ISupportInitialize)(this.picPet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnFeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPlay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picPet;
        private System.Windows.Forms.ProgressBar barHappiness;
        private System.Windows.Forms.Label lblPetName;
        private System.Windows.Forms.ProgressBar barSadness;
        private System.Windows.Forms.ProgressBar barHunger;
        private System.Windows.Forms.Label lblHappiness;
        private System.Windows.Forms.Label lblSadness;
        private System.Windows.Forms.Label lblHunger;
        private System.Windows.Forms.Timer timeStats;
        private System.Windows.Forms.PictureBox btnFeed;
        private System.Windows.Forms.PictureBox btnPlay;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;
    }
}