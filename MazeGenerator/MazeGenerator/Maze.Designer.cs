namespace MazeGenerator
{
    partial class Maze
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
            this.enterLabel = new System.Windows.Forms.Label();
            this.exitLabel = new System.Windows.Forms.Label();
            this.FinalText = new System.Windows.Forms.Label();
            this.TimeSeconds = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(454, 261);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            // 
            // Time
            // 
            this.Time.Interval = 10;
            // 
            // enterLabel
            // 
            this.enterLabel.AutoSize = true;
            this.enterLabel.BackColor = System.Drawing.Color.Black;
            this.enterLabel.ForeColor = System.Drawing.Color.White;
            this.enterLabel.Location = new System.Drawing.Point(12, 9);
            this.enterLabel.Name = "enterLabel";
            this.enterLabel.Size = new System.Drawing.Size(44, 13);
            this.enterLabel.TabIndex = 1;
            this.enterLabel.Text = "ENTER";
            this.enterLabel.Visible = false;
            // 
            // exitLabel
            // 
            this.exitLabel.AutoSize = true;
            this.exitLabel.BackColor = System.Drawing.Color.Black;
            this.exitLabel.ForeColor = System.Drawing.Color.White;
            this.exitLabel.Location = new System.Drawing.Point(12, 36);
            this.exitLabel.Name = "exitLabel";
            this.exitLabel.Size = new System.Drawing.Size(31, 13);
            this.exitLabel.TabIndex = 2;
            this.exitLabel.Text = "EXIT";
            this.exitLabel.Visible = false;
            // 
            // FinalText
            // 
            this.FinalText.AutoSize = true;
            this.FinalText.BackColor = System.Drawing.Color.Black;
            this.FinalText.ForeColor = System.Drawing.Color.White;
            this.FinalText.Location = new System.Drawing.Point(175, 108);
            this.FinalText.Name = "FinalText";
            this.FinalText.Size = new System.Drawing.Size(78, 13);
            this.FinalText.TabIndex = 3;
            this.FinalText.Text = "Congratulation!";
            this.FinalText.Visible = false;
            // 
            // TimeSeconds
            // 
            this.TimeSeconds.Interval = 1000;
            this.TimeSeconds.Tick += new System.EventHandler(this.SecoundsCount);
            // 
            // Maze
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 261);
            this.Controls.Add(this.FinalText);
            this.Controls.Add(this.exitLabel);
            this.Controls.Add(this.enterLabel);
            this.Controls.Add(this.Canvas);
            this.Name = "Maze";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Maze";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Maze_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Maze_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.Label enterLabel;
        private System.Windows.Forms.Label exitLabel;
        private System.Windows.Forms.Label FinalText;
        private System.Windows.Forms.Timer TimeSeconds;
    }
}