namespace FunctionGraph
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
            this.UnitValue = new System.Windows.Forms.TrackBar();
            this.FunctionText = new System.Windows.Forms.TextBox();
            this.Grid = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UnitValue)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(801, 501);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            // 
            // Time
            // 
            this.Time.Enabled = true;
            this.Time.Interval = 10;
            this.Time.Tick += new System.EventHandler(this.Update);
            // 
            // UnitValue
            // 
            this.UnitValue.AutoSize = false;
            this.UnitValue.BackColor = System.Drawing.Color.White;
            this.UnitValue.LargeChange = 0;
            this.UnitValue.Location = new System.Drawing.Point(100, 0);
            this.UnitValue.Maximum = 500;
            this.UnitValue.Minimum = 10;
            this.UnitValue.Name = "UnitValue";
            this.UnitValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.UnitValue.Size = new System.Drawing.Size(190, 25);
            this.UnitValue.TabIndex = 1;
            this.UnitValue.TabStop = false;
            this.UnitValue.TickFrequency = 0;
            this.UnitValue.TickStyle = System.Windows.Forms.TickStyle.None;
            this.UnitValue.Value = 20;
            // 
            // FunctionText
            // 
            this.FunctionText.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FunctionText.Location = new System.Drawing.Point(0, 0);
            this.FunctionText.Name = "FunctionText";
            this.FunctionText.Size = new System.Drawing.Size(100, 25);
            this.FunctionText.TabIndex = 2;
            // 
            // Grid
            // 
            this.Grid.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.Grid.FlatAppearance.BorderSize = 0;
            this.Grid.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Grid.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.Grid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Grid.Location = new System.Drawing.Point(756, 0);
            this.Grid.Name = "Grid";
            this.Grid.Size = new System.Drawing.Size(45, 25);
            this.Grid.TabIndex = 3;
            this.Grid.Text = "Grid";
            this.Grid.UseVisualStyleBackColor = true;
            this.Grid.Click += new System.EventHandler(this.Grid_Click);
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(801, 501);
            this.Controls.Add(this.Grid);
            this.Controls.Add(this.FunctionText);
            this.Controls.Add(this.UnitValue);
            this.Controls.Add(this.Canvas);
            this.Name = "Window";
            this.Text = "OOF";
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UnitValue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.TrackBar UnitValue;
        private System.Windows.Forms.TextBox FunctionText;
        private System.Windows.Forms.Button Grid;
    }
}

