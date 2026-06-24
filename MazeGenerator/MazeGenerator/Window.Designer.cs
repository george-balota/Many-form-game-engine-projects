namespace MazeGenerator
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
            this.SetCol = new System.Windows.Forms.TextBox();
            this.SetRow = new System.Windows.Forms.TextBox();
            this.SetCells = new System.Windows.Forms.TextBox();
            this.SetCellsText = new System.Windows.Forms.Label();
            this.SetRowText = new System.Windows.Forms.Label();
            this.SetColText = new System.Windows.Forms.Label();
            this.Time = new System.Windows.Forms.Timer(this.components);
            this.GoMaze = new System.Windows.Forms.Button();
            this.SetMaxValues = new System.Windows.Forms.Button();
            this.InstantCheck = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(200, 200);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            // 
            // SetCol
            // 
            this.SetCol.Location = new System.Drawing.Point(89, 122);
            this.SetCol.Name = "SetCol";
            this.SetCol.Size = new System.Drawing.Size(75, 20);
            this.SetCol.TabIndex = 3;
            this.SetCol.Text = "10";
            // 
            // SetRow
            // 
            this.SetRow.Location = new System.Drawing.Point(89, 77);
            this.SetRow.Name = "SetRow";
            this.SetRow.Size = new System.Drawing.Size(75, 20);
            this.SetRow.TabIndex = 2;
            this.SetRow.Text = "10";
            // 
            // SetCells
            // 
            this.SetCells.Location = new System.Drawing.Point(89, 33);
            this.SetCells.Name = "SetCells";
            this.SetCells.Size = new System.Drawing.Size(75, 20);
            this.SetCells.TabIndex = 1;
            this.SetCells.Text = "40";
            // 
            // SetCellsText
            // 
            this.SetCellsText.AutoSize = true;
            this.SetCellsText.BackColor = System.Drawing.Color.Black;
            this.SetCellsText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.SetCellsText.ForeColor = System.Drawing.Color.White;
            this.SetCellsText.Location = new System.Drawing.Point(12, 36);
            this.SetCellsText.Name = "SetCellsText";
            this.SetCellsText.Size = new System.Drawing.Size(69, 17);
            this.SetCellsText.TabIndex = 5;
            this.SetCellsText.Text = "Cells Size";
            // 
            // SetRowText
            // 
            this.SetRowText.AutoSize = true;
            this.SetRowText.BackColor = System.Drawing.Color.Black;
            this.SetRowText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.SetRowText.ForeColor = System.Drawing.Color.White;
            this.SetRowText.Location = new System.Drawing.Point(12, 80);
            this.SetRowText.Name = "SetRowText";
            this.SetRowText.Size = new System.Drawing.Size(44, 17);
            this.SetRowText.TabIndex = 6;
            this.SetRowText.Text = "Width";
            // 
            // SetColText
            // 
            this.SetColText.AutoSize = true;
            this.SetColText.BackColor = System.Drawing.Color.Black;
            this.SetColText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.SetColText.ForeColor = System.Drawing.Color.White;
            this.SetColText.Location = new System.Drawing.Point(12, 122);
            this.SetColText.Name = "SetColText";
            this.SetColText.Size = new System.Drawing.Size(49, 17);
            this.SetColText.TabIndex = 7;
            this.SetColText.Text = "Height";
            // 
            // Time
            // 
            this.Time.Interval = 10;
            // 
            // GoMaze
            // 
            this.GoMaze.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.GoMaze.BackColor = System.Drawing.Color.Transparent;
            this.GoMaze.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.GoMaze.FlatAppearance.BorderSize = 0;
            this.GoMaze.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.GoMaze.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.GoMaze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GoMaze.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.GoMaze.ForeColor = System.Drawing.Color.Black;
            this.GoMaze.Location = new System.Drawing.Point(52, 157);
            this.GoMaze.Name = "GoMaze";
            this.GoMaze.Size = new System.Drawing.Size(82, 31);
            this.GoMaze.TabIndex = 0;
            this.GoMaze.Text = "Generate";
            this.GoMaze.UseVisualStyleBackColor = true;
            this.GoMaze.Click += new System.EventHandler(this.GoMaze_Click);
            // 
            // SetMaxValues
            // 
            this.SetMaxValues.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SetMaxValues.BackColor = System.Drawing.Color.Transparent;
            this.SetMaxValues.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.SetMaxValues.FlatAppearance.BorderSize = 0;
            this.SetMaxValues.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gainsboro;
            this.SetMaxValues.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.SetMaxValues.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SetMaxValues.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.SetMaxValues.ForeColor = System.Drawing.Color.Black;
            this.SetMaxValues.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.SetMaxValues.Location = new System.Drawing.Point(127, 33);
            this.SetMaxValues.Margin = new System.Windows.Forms.Padding(0);
            this.SetMaxValues.Name = "SetMaxValues";
            this.SetMaxValues.Size = new System.Drawing.Size(37, 20);
            this.SetMaxValues.TabIndex = 8;
            this.SetMaxValues.Text = "Max";
            this.SetMaxValues.UseVisualStyleBackColor = true;
            this.SetMaxValues.Click += new System.EventHandler(this.SetMaxValues_Click);
            // 
            // InstantCheck
            // 
            this.InstantCheck.AutoSize = true;
            this.InstantCheck.BackColor = System.Drawing.Color.Black;
            this.InstantCheck.ForeColor = System.Drawing.Color.White;
            this.InstantCheck.Location = new System.Drawing.Point(142, 183);
            this.InstantCheck.Name = "InstantCheck";
            this.InstantCheck.Size = new System.Drawing.Size(58, 17);
            this.InstantCheck.TabIndex = 9;
            this.InstantCheck.Text = "Instant";
            this.InstantCheck.UseVisualStyleBackColor = false;
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(200, 200);
            this.Controls.Add(this.InstantCheck);
            this.Controls.Add(this.SetMaxValues);
            this.Controls.Add(this.SetColText);
            this.Controls.Add(this.SetRowText);
            this.Controls.Add(this.SetCellsText);
            this.Controls.Add(this.SetCells);
            this.Controls.Add(this.SetRow);
            this.Controls.Add(this.SetCol);
            this.Controls.Add(this.GoMaze);
            this.Controls.Add(this.Canvas);
            this.MaximumSize = new System.Drawing.Size(216, 238);
            this.MinimumSize = new System.Drawing.Size(216, 238);
            this.Name = "Window";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Set";
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.TextBox SetCol;
        private System.Windows.Forms.TextBox SetRow;
        private System.Windows.Forms.TextBox SetCells;
        private System.Windows.Forms.Label SetCellsText;
        private System.Windows.Forms.Label SetRowText;
        private System.Windows.Forms.Label SetColText;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.Button GoMaze;
        private System.Windows.Forms.Button SetMaxValues;
        private System.Windows.Forms.CheckBox InstantCheck;
    }
}

