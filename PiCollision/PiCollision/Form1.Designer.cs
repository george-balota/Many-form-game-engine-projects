namespace PiCollision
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
            this.Collision = new System.Windows.Forms.Label();
            this.MassB2 = new System.Windows.Forms.Label();
            this.MassB1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).BeginInit();
            this.SuspendLayout();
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
            // Time
            // 
            this.Time.Interval = 10;
            this.Time.Tick += new System.EventHandler(this.Update);
            // 
            // Collision
            // 
            this.Collision.AutoSize = true;
            this.Collision.BackColor = System.Drawing.Color.Black;
            this.Collision.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Collision.ForeColor = System.Drawing.Color.White;
            this.Collision.Location = new System.Drawing.Point(0, 0);
            this.Collision.Name = "Collision";
            this.Collision.Size = new System.Drawing.Size(96, 25);
            this.Collision.TabIndex = 1;
            this.Collision.Text = "Collisions";
            // 
            // MassB2
            // 
            this.MassB2.AutoSize = true;
            this.MassB2.BackColor = System.Drawing.Color.Black;
            this.MassB2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.MassB2.ForeColor = System.Drawing.Color.White;
            this.MassB2.Location = new System.Drawing.Point(377, 217);
            this.MassB2.Name = "MassB2";
            this.MassB2.Size = new System.Drawing.Size(46, 17);
            this.MassB2.TabIndex = 3;
            this.MassB2.Text = "label3";
            this.MassB2.Visible = false;
            // 
            // MassB1
            // 
            this.MassB1.AutoSize = true;
            this.MassB1.BackColor = System.Drawing.Color.Black;
            this.MassB1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.MassB1.ForeColor = System.Drawing.Color.White;
            this.MassB1.Location = new System.Drawing.Point(199, 187);
            this.MassB1.Name = "MassB1";
            this.MassB1.Size = new System.Drawing.Size(46, 17);
            this.MassB1.TabIndex = 2;
            this.MassB1.Text = "label2";
            this.MassB1.Visible = false;
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.MassB2);
            this.Controls.Add(this.MassB1);
            this.Controls.Add(this.Collision);
            this.Controls.Add(this.Canvas);
            this.Name = "Window";
            this.Text = "Pi";
            ((System.ComponentModel.ISupportInitialize)(this.Canvas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Canvas;
        private System.Windows.Forms.Timer Time;
        private System.Windows.Forms.Label Collision;
        private System.Windows.Forms.Label MassB2;
        private System.Windows.Forms.Label MassB1;
    }
}

