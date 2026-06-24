using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoublePend
{
    public partial class Window : Form
    {
        Bitmap bitmap;
        PointF a, b, pin;
        List<PointF> points;
        int r1, r2, l1, l2, m1, m2;
        double O1, O2, aV, aA, bV, bA, g;
        Graphics gr;
        int[,] matrix;
        public Window()
        {
            InitializeComponent();
            SetThings();
            Time.Start();
        }

        private void Update(object sender, EventArgs e)
        {
            gr.Clear(Color.Transparent);
            Physics();
            ShowStuff();
            Canvas.Image = bitmap;
        }

        private void ShowStuff()
        {
            gr.FillEllipse(Brushes.White, a.X - r1 / 2, a.Y - r1 / 2, r1, r1);
            gr.FillEllipse(Brushes.White, b.X - r2 / 2, b.Y - r2 / 2, r2, r2);
            gr.DrawLine(Pens.White, pin, a);
            gr.DrawLine(Pens.White, a, b);

            for (int i = 0; i < points.Count - 1; i++)
            {
                gr.DrawLine(Pens.Red, points[i], points[i + 1]);
            }
        }

        private void Physics()
        {
            var num1 = -g * (2 * m1 + m2) * Math.Sin(O1) - m2 * g * Math.Sin(O1 - 2 * O2) - 2 * Math.Sin(O1 - O2) * m2 * (bV * bV * l2 + aV * aV * l1 * Math.Cos(O1 - O2));
            var num2 = l1 * (2 * m1 + m2 - m2 * Math.Cos(2 * O1 - 2 * O2));

            aA = num1 / num2;

            num1 = 2 * Math.Sin(O1 - O2) * (aV * aV * l1 * (m1 + m2) + g * (m1 + m2) * Math.Cos(O1) + bV * bV * l2 * m2 * Math.Cos(O1 - O2));
            num2 = l2 * (2 * m1 + m2 - m2 * Math.Cos(2 * O1 - 2 * O2));

            bA = num1 / num2;


            aV += aA;
            bV += bA;
            O1 += aV;
            O2 += bV;

            a.X = (float)(pin.X + l1 * Math.Sin(O1));
            a.Y = (float)(pin.Y + l1 * Math.Cos(O1));

            b.X = (float)(a.X + l2 * Math.Sin(O2));
            b.Y = (float)(a.Y + l2 * Math.Cos(O2));
            
            points.Add(b);
        }

        private void SetThings()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            matrix = new int[Canvas.Width, Canvas.Height];
            gr = Graphics.FromImage(bitmap);
            points = new List<PointF>();
            r1 = 15;
            r2 = 15;

            l1 = 100;
            l2 = 100;

            O1 = Math.PI / 2;
            O2 = Math.PI / 2;

            m1 = 1;
            m2 = 1;
            g = 1;

            pin.X = Canvas.Width / 2;
            pin.Y = Canvas.Height / 2;

            a.X = pin.X + l1;
            a.Y = Canvas.Height / 3;
            b.X = a.X + l2;
            b.Y = Canvas.Height / 3;

            a.X = (int)(pin.X + l1 * Math.Sin(O1));
            a.Y = (int)(pin.Y + l1 * Math.Cos(O1));

            b.X = (int)(a.X + l2 * Math.Sin(O2));
            b.Y = (int)(a.Y + l2 * Math.Cos(O2));

        }
    }
}
