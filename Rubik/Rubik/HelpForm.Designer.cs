namespace Rubik
{
    partial class Help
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Help));
            this.Canvas = new System.Windows.Forms.PictureBox();
            this.TextLabel = new System.Windows.Forms.Label();
            this.ImageRot = new System.Windows.Forms.PictureBox();
            this.ImageRot2 = new System.Windows.Forms.PictureBox();
            this.PicLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImageRot)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImageRot2)).BeginInit();
            this.SuspendLayout();
            // 
            // Canvas
            // 
            this.Canvas.BackColor = System.Drawing.Color.Black;
            this.Canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Canvas.Location = new System.Drawing.Point(0, 0);
            this.Canvas.Name = "Canvas";
            this.Canvas.Size = new System.Drawing.Size(707, 188);
            this.Canvas.TabIndex = 0;
            this.Canvas.TabStop = false;
            // 
            // TextLabel
            // 
            this.TextLabel.AutoSize = true;
            this.TextLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.TextLabel.Location = new System.Drawing.Point(0, 0);
            this.TextLabel.Name = "TextLabel";
            this.TextLabel.Size = new System.Drawing.Size(35, 17);
            this.TextLabel.TabIndex = 1;
            this.TextLabel.Text = "Text";
            // 
            // ImageRot
            // 
            this.ImageRot.Image = ((System.Drawing.Image)(resources.GetObject("ImageRot.Image")));
            this.ImageRot.Location = new System.Drawing.Point(3, 135);
            this.ImageRot.Name = "ImageRot";
            this.ImageRot.Size = new System.Drawing.Size(240, 50);
            this.ImageRot.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImageRot.TabIndex = 2;
            this.ImageRot.TabStop = false;
            // 
            // ImageRot2
            // 
            this.ImageRot2.Image = ((System.Drawing.Image)(resources.GetObject("ImageRot2.Image")));
            this.ImageRot2.Location = new System.Drawing.Point(283, 135);
            this.ImageRot2.Name = "ImageRot2";
            this.ImageRot2.Size = new System.Drawing.Size(240, 50);
            this.ImageRot2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImageRot2.TabIndex = 3;
            this.ImageRot2.TabStop = false;
            // 
            // PicLabel
            // 
            this.PicLabel.AutoSize = true;
            this.PicLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.PicLabel.Location = new System.Drawing.Point(0, 95);
            this.PicLabel.Name = "PicLabel";
            this.PicLabel.Size = new System.Drawing.Size(54, 17);
            this.PicLabel.TabIndex = 4;
            this.PicLabel.Text = "TextPic";
            // 
            // Help
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(707, 188);
            this.Controls.Add(this.PicLabel);
            this.Controls.Add(this.ImageRot2);
            this.Controls.Add(this.ImageRot);
            this.Controls.Add(this.TextLabel);
            this.Controls.Add(this.Canvas);
            this.MaximumSize = new System.Drawing.Size(723, 226);
            this.MinimumSize = new System.Drawing.Size(723, 226);
            this.Name = "Help";
            this.Text = "HelpForm";
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImageRot)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImageRot2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Label TextLabel;
        private System.Windows.Forms.PictureBox ImageRot;
        private System.Windows.Forms.PictureBox ImageRot2;
        private System.Windows.Forms.Label PicLabel;
    }
}