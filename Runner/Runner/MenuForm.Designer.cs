namespace Runner
{
    partial class MenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuForm));
            this.Canvas = new System.Windows.Forms.PictureBox();
            this.LevelButton = new System.Windows.Forms.Button();
            this.Level4 = new System.Windows.Forms.Button();
            this.Level3 = new System.Windows.Forms.Button();
            this.Level2 = new System.Windows.Forms.Button();
            this.Level1 = new System.Windows.Forms.Button();
            this.QuitButton = new System.Windows.Forms.Button();
            this.StartButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Image = ((System.Drawing.Image)(resources.GetObject("Canvas.Image")));
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(800, 450);
            this.Canvas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            // 
            // LevelButton
            // 
            this.LevelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LevelButton.Location = new System.Drawing.Point(353, 272);
            this.LevelButton.Name = "LevelButton";
            this.LevelButton.Size = new System.Drawing.Size(100, 50);
            this.LevelButton.TabIndex = 14;
            this.LevelButton.Text = "Select Level";
            this.LevelButton.UseVisualStyleBackColor = true;
            this.LevelButton.Click += new System.EventHandler(this.LevelButton_Click);
            // 
            // Level4
            // 
            this.Level4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Level4.Location = new System.Drawing.Point(623, 357);
            this.Level4.Name = "Level4";
            this.Level4.Size = new System.Drawing.Size(60, 25);
            this.Level4.TabIndex = 13;
            this.Level4.Text = "Level 4";
            this.Level4.UseVisualStyleBackColor = true;
            this.Level4.Visible = false;
            this.Level4.Click += new System.EventHandler(this.Level4_Click);
            // 
            // Level3
            // 
            this.Level3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Level3.Location = new System.Drawing.Point(249, 324);
            this.Level3.Name = "Level3";
            this.Level3.Size = new System.Drawing.Size(60, 25);
            this.Level3.TabIndex = 12;
            this.Level3.Text = "Level 3";
            this.Level3.UseVisualStyleBackColor = true;
            this.Level3.Visible = false;
            this.Level3.Click += new System.EventHandler(this.Level3_Click);
            // 
            // Level2
            // 
            this.Level2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Level2.Location = new System.Drawing.Point(579, 292);
            this.Level2.Name = "Level2";
            this.Level2.Size = new System.Drawing.Size(60, 25);
            this.Level2.TabIndex = 11;
            this.Level2.Text = "Level 2";
            this.Level2.UseVisualStyleBackColor = true;
            this.Level2.Visible = false;
            this.Level2.Click += new System.EventHandler(this.Level2_Click);
            // 
            // Level1
            // 
            this.Level1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Level1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Level1.Location = new System.Drawing.Point(212, 254);
            this.Level1.Name = "Level1";
            this.Level1.Size = new System.Drawing.Size(60, 25);
            this.Level1.TabIndex = 10;
            this.Level1.Text = "Level 1";
            this.Level1.UseVisualStyleBackColor = true;
            this.Level1.Visible = false;
            this.Level1.Click += new System.EventHandler(this.Level1_Click);
            // 
            // QuitButton
            // 
            this.QuitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.QuitButton.Location = new System.Drawing.Point(344, 369);
            this.QuitButton.Name = "QuitButton";
            this.QuitButton.Size = new System.Drawing.Size(100, 50);
            this.QuitButton.TabIndex = 9;
            this.QuitButton.Text = "Quit";
            this.QuitButton.UseVisualStyleBackColor = true;
            this.QuitButton.Click += new System.EventHandler(this.QuitButton_Click);
            // 
            // StartButton
            // 
            this.StartButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StartButton.Location = new System.Drawing.Point(55, 59);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(100, 50);
            this.StartButton.TabIndex = 8;
            this.StartButton.Text = "Start";
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LevelButton);
            this.Controls.Add(this.Level4);
            this.Controls.Add(this.Level3);
            this.Controls.Add(this.Level2);
            this.Controls.Add(this.Level1);
            this.Controls.Add(this.QuitButton);
            this.Controls.Add(this.StartButton);
            this.Controls.Add(this.Canvas);
            this.Name = "MenuForm";
            this.Text = "MenuForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MenuForm_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Button LevelButton;
        private System.Windows.Forms.Button Level4;
        private System.Windows.Forms.Button Level3;
        private System.Windows.Forms.Button Level2;
        private System.Windows.Forms.Button Level1;
        private System.Windows.Forms.Button QuitButton;
        private System.Windows.Forms.Button StartButton;
    }
}