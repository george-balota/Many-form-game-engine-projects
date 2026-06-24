namespace Pong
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
            this.LeftPalet = new System.Windows.Forms.PictureBox();
            this.RightPalet = new System.Windows.Forms.PictureBox();
            this.Time = new System.Windows.Forms.Timer(this.components);
            this.ScoreLeft = new System.Windows.Forms.Label();
            this.MidText = new System.Windows.Forms.Label();
            this.ScoreRight = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LeftPalet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightPalet)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(800, 450);
            this.Canvas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            this.Canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.Canvas_Paint);
            // 
            // LeftPalet
            // 
            this.LeftPalet.Location = new System.Drawing.Point(34, 153);
            this.LeftPalet.Name = "LeftPalet";
            this.LeftPalet.Size = new System.Drawing.Size(14, 112);
            this.LeftPalet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.LeftPalet.TabIndex = 1;
            this.LeftPalet.TabStop = false;
            // 
            // RightPalet
            // 
            this.RightPalet.Location = new System.Drawing.Point(763, 153);
            this.RightPalet.Name = "RightPalet";
            this.RightPalet.Size = new System.Drawing.Size(14, 112);
            this.RightPalet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.RightPalet.TabIndex = 2;
            this.RightPalet.TabStop = false;
            // 
            // Time
            // 
            this.Time.Interval = 10;
            // 
            // ScoreLeft
            // 
            this.ScoreLeft.AutoSize = true;
            this.ScoreLeft.BackColor = System.Drawing.Color.Black;
            this.ScoreLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ScoreLeft.ForeColor = System.Drawing.Color.White;
            this.ScoreLeft.Location = new System.Drawing.Point(362, 26);
            this.ScoreLeft.Name = "ScoreLeft";
            this.ScoreLeft.Size = new System.Drawing.Size(16, 17);
            this.ScoreLeft.TabIndex = 3;
            this.ScoreLeft.Text = "0";
            // 
            // MidText
            // 
            this.MidText.AutoSize = true;
            this.MidText.BackColor = System.Drawing.Color.Black;
            this.MidText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.MidText.ForeColor = System.Drawing.Color.White;
            this.MidText.Location = new System.Drawing.Point(409, 26);
            this.MidText.Name = "MidText";
            this.MidText.Size = new System.Drawing.Size(13, 17);
            this.MidText.TabIndex = 4;
            this.MidText.Text = "-";
            // 
            // ScoreRight
            // 
            this.ScoreRight.AutoSize = true;
            this.ScoreRight.BackColor = System.Drawing.Color.Black;
            this.ScoreRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ScoreRight.ForeColor = System.Drawing.Color.White;
            this.ScoreRight.Location = new System.Drawing.Point(459, 26);
            this.ScoreRight.Name = "ScoreRight";
            this.ScoreRight.Size = new System.Drawing.Size(16, 17);
            this.ScoreRight.TabIndex = 5;
            this.ScoreRight.Text = "0";
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ScoreRight);
            this.Controls.Add(this.MidText);
            this.Controls.Add(this.ScoreLeft);
            this.Controls.Add(this.RightPalet);
            this.Controls.Add(this.LeftPalet);
            this.Controls.Add(this.Canvas);
            this.Name = "Window";
            this.Text = "Pong";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Window_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Window_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LeftPalet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightPalet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.PictureBox LeftPalet;
        private System.Windows.Forms.PictureBox RightPalet;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.Label ScoreLeft;
        private System.Windows.Forms.Label MidText;
        private System.Windows.Forms.Label ScoreRight;
    }
}

