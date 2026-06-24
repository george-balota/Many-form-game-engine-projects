namespace MineSweeper
{
    partial class Window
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
            this.Canvas = new System.Windows.Forms.PictureBox();
            this.Time = new System.Windows.Forms.Timer(this.components);
            this.MenuBar = new System.Windows.Forms.PictureBox();
            this.Restart = new System.Windows.Forms.Button();
            this.BombsLeft = new System.Windows.Forms.Label();
            this.TimeRound = new System.Windows.Forms.Label();
            this.TimerSeconds = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenuBar)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(900, 490);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            // 
            // Time
            // 
            this.Time.Enabled = true;
            this.Time.Interval = 10;
            this.Time.Tick += new System.EventHandler(this.Update);
            // 
            // MenuBar
            // 
            this.MenuBar.Location = new System.Drawing.Point(0, 0);
            this.MenuBar.Name = "MenuBar";
            this.MenuBar.Size = new System.Drawing.Size(900, 50);
            this.MenuBar.TabIndex = 1;
            this.MenuBar.TabStop = false;
            // 
            // Restart
            // 
            this.Restart.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.Restart.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.Restart.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.Restart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Restart.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Restart.Location = new System.Drawing.Point(414, 0);
            this.Restart.Name = "Restart";
            this.Restart.Size = new System.Drawing.Size(75, 50);
            this.Restart.TabIndex = 2;
            this.Restart.Text = "Restart";
            this.Restart.UseVisualStyleBackColor = true;
            this.Restart.Click += new System.EventHandler(this.Restart_Click);
            // 
            // BombsLeft
            // 
            this.BombsLeft.AutoSize = true;
            this.BombsLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.BombsLeft.Location = new System.Drawing.Point(814, 4);
            this.BombsLeft.Name = "BombsLeft";
            this.BombsLeft.Size = new System.Drawing.Size(86, 46);
            this.BombsLeft.TabIndex = 3;
            this.BombsLeft.Text = "000";
            // 
            // TimeRound
            // 
            this.TimeRound.AutoSize = true;
            this.TimeRound.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.TimeRound.Location = new System.Drawing.Point(3, 4);
            this.TimeRound.Name = "TimeRound";
            this.TimeRound.Size = new System.Drawing.Size(86, 46);
            this.TimeRound.TabIndex = 4;
            this.TimeRound.Text = "000";
            // 
            // TimerSeconds
            // 
            this.TimerSeconds.Interval = 1000;
            this.TimerSeconds.Tick += new System.EventHandler(this.Seconds);
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 490);
            this.Controls.Add(this.TimeRound);
            this.Controls.Add(this.BombsLeft);
            this.Controls.Add(this.Restart);
            this.Controls.Add(this.MenuBar);
            this.Controls.Add(this.Canvas);
            this.Name = "Window";
            this.Text = "Oof";
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenuBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.PictureBox MenuBar;
        private System.Windows.Forms.Button Restart;
        private System.Windows.Forms.Label BombsLeft;
        private System.Windows.Forms.Label TimeRound;
        private System.Windows.Forms.Timer TimerSeconds;
    }
}

