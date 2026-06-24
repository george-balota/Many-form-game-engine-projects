using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PiCollision
{
    public partial class Window : Form
    {
        PointF b1, b2, w, f;
        int sb1, sb2, ww, wh, fw, fh, d;
        Bitmap bitmap;
        float v1, v2, m1, m2;
        int collisions;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            fw = 1000;
            fh = 5;
            f = new PointF(50, Canvas.Height - 50);

            ww = 10;
            wh = 200;
            w = new PointF(f.X, f.Y - wh);

            sb1 = 50;
            b1 = new PointF(w.X + 150, f.Y - sb1);

            sb2 = 75;
            b2 = new PointF(w.X + 500, f.Y - sb2);

            d = 4;
            v2 = -0.001f;
            v1 = 0f;
            m1 = 1f;
            m2 = (float)Math.Pow(100, d - 1);

            Time.Start();
        }

        private void Update(object sender, EventArgs e)
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            ShowStuff();
            for (int i = 0; i < 1000; i++)
            {
                Phy();
            }
            Canvas.Image = bitmap;
        }

        private void ShowStuff()
        {
            var g = Graphics.FromImage(bitmap);
            g.FillRectangle(Brushes.White, w.X, w.Y, ww, wh);
            g.FillRectangle(Brushes.White, f.X, f.Y, fw, fh);
            g.FillRectangle(Brushes.DarkOrange, b1.X, b1.Y, sb1, sb1);
            g.FillRectangle(Brushes.DarkRed, b2.X, b2.Y, sb2, sb2);
            MassB1.Text = m1 + " Kg";
            MassB2.Text = m2 + " Kg";
            g.DrawString(m1 + " Kg", new Font("Microsoft Sans Serif", 10), new SolidBrush(Color.White), b1.X + sb1 / 2 - MassB1.Width / 2, b1.Y - MassB1.Height);
            g.DrawString(m2 + " Kg", new Font("Microsoft Sans Serif", 10), new SolidBrush(Color.White), b2.X + sb2 / 2 - MassB2.Width / 2, b2.Y - MassB2.Height);
        }

        private void Phy()
        {
            b1.X += v1;
            b2.X += v2;
            if (b2.X < b1.X + sb1)
            {
                float u1, u2;
                u1 = (m1 - m2) / (m1 + m2) * v1 + 2 * m2 / (m1 + m2) * v2;
                u2 = 2 * m1 / (m1 + m2) * v1 + (m2 - m1) / (m1 + m2) * v2;
                v1 = u1;
                v2 = u2;
                collisions++;
            }
            if (b1.X < w.X + ww)
            {
                v1 *= -1;
                collisions++;
            }
            Collision.Text = "Collisions " + collisions;
        }
    }
}
