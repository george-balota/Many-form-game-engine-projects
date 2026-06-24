namespace Isaac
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Window));
            this.Canvas = new System.Windows.Forms.PictureBox();
            this.Time = new System.Windows.Forms.Timer(this.components);
            this.Center = new System.Windows.Forms.PictureBox();
            this.Pointer = new System.Windows.Forms.PictureBox();
            this.Score = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Center)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pointer)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(500, 500);
            this.Canvas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            this.Canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.Drawing);
            // 
            // Time
            // 
            this.Time.Interval = 10;
            this.Time.Tick += new System.EventHandler(this.Update);
            // 
            // Center
            // 
            this.Center.BackColor = System.Drawing.Color.Transparent;
            this.Center.Image = ((System.Drawing.Image)(resources.GetObject("Center.Image")));
            this.Center.Location = new System.Drawing.Point(228, 254);
            this.Center.Name = "Center";
            this.Center.Size = new System.Drawing.Size(50, 50);
            this.Center.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Center.TabIndex = 1;
            this.Center.TabStop = false;
            // 
            // Pointer
            // 
            this.Pointer.Image = ((System.Drawing.Image)(resources.GetObject("Pointer.Image")));
            this.Pointer.Location = new System.Drawing.Point(243, 197);
            this.Pointer.Name = "Pointer";
            this.Pointer.Size = new System.Drawing.Size(20, 20);
            this.Pointer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pointer.TabIndex = 2;
            this.Pointer.TabStop = false;
            // 
            // Score
            // 
            this.Score.AutoSize = true;
            this.Score.BackColor = System.Drawing.Color.Black;
            this.Score.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Score.ForeColor = System.Drawing.Color.White;
            this.Score.Location = new System.Drawing.Point(742, 9);
            this.Score.Name = "Score";
            this.Score.Size = new System.Drawing.Size(16, 17);
            this.Score.TabIndex = 4;
            this.Score.Text = "0";
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Controls.Add(this.Score);
            this.Controls.Add(this.Pointer);
            this.Controls.Add(this.Center);
            this.Controls.Add(this.Canvas);
            this.Name = "Window";
            this.Text = "DG";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Window_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Window_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Center)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pointer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.PictureBox Center;
        private System.Windows.Forms.PictureBox Pointer;
        private System.Windows.Forms.Label Score;
    }
}

