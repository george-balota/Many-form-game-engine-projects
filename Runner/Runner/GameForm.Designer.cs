namespace Runner
{
    partial class GameForm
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
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.SecondsTimer = new System.Windows.Forms.Timer(this.components);
            this.TimePlay = new System.Windows.Forms.Label();
            this.EndText = new System.Windows.Forms.Label();
            this.BlueText = new System.Windows.Forms.Label();
            this.RedText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(1200, 750);
            this.Canvas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            this.Canvas.Click += new System.EventHandler(this.Canvas_Click);
            // 
            // GameTimer
            // 
            this.GameTimer.Enabled = true;
            this.GameTimer.Interval = 70;
            this.GameTimer.Tick += new System.EventHandler(this.Update);
            // 
            // SecondsTimer
            // 
            this.SecondsTimer.Interval = 1000;
            this.SecondsTimer.Tick += new System.EventHandler(this.IncrementTimeLeft);
            // 
            // TimePlay
            // 
            this.TimePlay.AutoSize = true;
            this.TimePlay.BackColor = System.Drawing.Color.Black;
            this.TimePlay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimePlay.ForeColor = System.Drawing.Color.White;
            this.TimePlay.Location = new System.Drawing.Point(12, 9);
            this.TimePlay.Name = "TimePlay";
            this.TimePlay.Size = new System.Drawing.Size(52, 20);
            this.TimePlay.TabIndex = 8;
            this.TimePlay.Text = "Time ";
            // 
            // EndText
            // 
            this.EndText.AutoSize = true;
            this.EndText.BackColor = System.Drawing.Color.Black;
            this.EndText.Font = new System.Drawing.Font("Microsoft Sans Serif", 50.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.EndText.ForeColor = System.Drawing.Color.White;
            this.EndText.Location = new System.Drawing.Point(12, 123);
            this.EndText.Name = "EndText";
            this.EndText.Size = new System.Drawing.Size(290, 76);
            this.EndText.TabIndex = 7;
            this.EndText.Text = "EndText";
            this.EndText.Visible = false;
            // 
            // BlueText
            // 
            this.BlueText.AutoSize = true;
            this.BlueText.BackColor = System.Drawing.Color.Black;
            this.BlueText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.BlueText.ForeColor = System.Drawing.Color.White;
            this.BlueText.Location = new System.Drawing.Point(13, 42);
            this.BlueText.Name = "BlueText";
            this.BlueText.Size = new System.Drawing.Size(71, 17);
            this.BlueText.TabIndex = 10;
            this.BlueText.Text = "BlueText";
            // 
            // RedText
            // 
            this.RedText.AutoSize = true;
            this.RedText.BackColor = System.Drawing.Color.Black;
            this.RedText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.RedText.ForeColor = System.Drawing.Color.White;
            this.RedText.Location = new System.Drawing.Point(16, 80);
            this.RedText.Name = "RedText";
            this.RedText.Size = new System.Drawing.Size(68, 17);
            this.RedText.TabIndex = 11;
            this.RedText.Text = "RedText";
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.RedText);
            this.Controls.Add(this.BlueText);
            this.Controls.Add(this.TimePlay);
            this.Controls.Add(this.EndText);
            this.Controls.Add(this.Canvas);
            this.KeyPreview = true;
            this.Name = "GameForm";
            this.Text = "Running in the 90\'s";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GameForm_FormClosed);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Timer SecondsTimer;
        private System.Windows.Forms.Label TimePlay;
        private System.Windows.Forms.Label EndText;
        private System.Windows.Forms.Label BlueText;
        private System.Windows.Forms.Label RedText;
    }
}

