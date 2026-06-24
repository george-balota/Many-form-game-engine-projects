namespace Rubik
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
            System.Windows.Forms.Button HelpButton;
            this.Time = new System.Windows.Forms.Timer(this.components);
            this.ShowLetters = new System.Windows.Forms.Button();
            this.ShuffleCube = new System.Windows.Forms.Button();
            this.SpeedTrack = new System.Windows.Forms.TrackBar();
            this.ShowSpeed = new System.Windows.Forms.Label();
            this.Canvas = new System.Windows.Forms.PictureBox();
            HelpButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.SpeedTrack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            this.SuspendLayout();
            // 
            // HelpButton
            // 
            HelpButton.BackColor = System.Drawing.Color.Bisque;
            HelpButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            HelpButton.FlatAppearance.BorderSize = 0;
            HelpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            HelpButton.Location = new System.Drawing.Point(10, 40);
            HelpButton.Name = "HelpButton";
            HelpButton.Size = new System.Drawing.Size(40, 20);
            HelpButton.TabIndex = 3;
            HelpButton.TabStop = false;
            HelpButton.Text = " Help";
            HelpButton.UseMnemonic = false;
            HelpButton.UseVisualStyleBackColor = false;
            HelpButton.Click += new System.EventHandler(this.HelpButton_Click);
            // 
            // Time
            // 
            this.Time.Enabled = true;
            this.Time.Interval = 10;
            this.Time.Tick += new System.EventHandler(this.Update);
            // 
            // ShowLetters
            // 
            this.ShowLetters.BackColor = System.Drawing.Color.Bisque;
            this.ShowLetters.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.ShowLetters.FlatAppearance.BorderSize = 0;
            this.ShowLetters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShowLetters.Location = new System.Drawing.Point(715, 10);
            this.ShowLetters.Name = "ShowLetters";
            this.ShowLetters.Size = new System.Drawing.Size(75, 20);
            this.ShowLetters.TabIndex = 0;
            this.ShowLetters.TabStop = false;
            this.ShowLetters.Text = "Show Faces";
            this.ShowLetters.UseMnemonic = false;
            this.ShowLetters.UseVisualStyleBackColor = false;
            this.ShowLetters.Click += new System.EventHandler(this.ShowLetters_Click);
            // 
            // ShuffleCube
            // 
            this.ShuffleCube.BackColor = System.Drawing.Color.Bisque;
            this.ShuffleCube.FlatAppearance.BorderColor = System.Drawing.SystemColors.Control;
            this.ShuffleCube.FlatAppearance.BorderSize = 0;
            this.ShuffleCube.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShuffleCube.Location = new System.Drawing.Point(715, 40);
            this.ShuffleCube.Name = "ShuffleCube";
            this.ShuffleCube.Size = new System.Drawing.Size(75, 20);
            this.ShuffleCube.TabIndex = 1;
            this.ShuffleCube.TabStop = false;
            this.ShuffleCube.Text = "Shuffle";
            this.ShuffleCube.UseVisualStyleBackColor = false;
            this.ShuffleCube.Click += new System.EventHandler(this.ShuffleCube_Click);
            // 
            // SpeedTrack
            // 
            this.SpeedTrack.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.SpeedTrack.AutoSize = false;
            this.SpeedTrack.BackColor = System.Drawing.Color.Bisque;
            this.SpeedTrack.Location = new System.Drawing.Point(110, 10);
            this.SpeedTrack.Maximum = 160;
            this.SpeedTrack.Minimum = 5;
            this.SpeedTrack.Name = "SpeedTrack";
            this.SpeedTrack.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.SpeedTrack.Size = new System.Drawing.Size(100, 20);
            this.SpeedTrack.TabIndex = 0;
            this.SpeedTrack.TabStop = false;
            this.SpeedTrack.TickStyle = System.Windows.Forms.TickStyle.None;
            this.SpeedTrack.Value = 5;
            this.SpeedTrack.Scroll += new System.EventHandler(this.SpeedTrack_Scroll);
            // 
            // ShowSpeed
            // 
            this.ShowSpeed.BackColor = System.Drawing.Color.Bisque;
            this.ShowSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ShowSpeed.Location = new System.Drawing.Point(10, 10);
            this.ShowSpeed.Name = "ShowSpeed";
            this.ShowSpeed.Size = new System.Drawing.Size(90, 20);
            this.ShowSpeed.TabIndex = 2;
            this.ShowSpeed.Text = "Rotation Speed";
            this.ShowSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(800, 450);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(HelpButton);
            this.Controls.Add(this.ShowSpeed);
            this.Controls.Add(this.SpeedTrack);
            this.Controls.Add(this.ShuffleCube);
            this.Controls.Add(this.ShowLetters);
            this.Controls.Add(this.Canvas);
            this.KeyPreview = true;
            this.MaximumSize = new System.Drawing.Size(816, 488);
            this.MinimumSize = new System.Drawing.Size(816, 488);
            this.Name = "Window";
            this.Text = "Rubik\'s Cube Simulation";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Window_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Window_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.SpeedTrack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.Button ShuffleCube;
        private System.Windows.Forms.TrackBar SpeedTrack;
        private System.Windows.Forms.Label ShowSpeed;
        private System.Windows.Forms.Button ShowLetters;
    }
}

