using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LissajousFigures
{
    public partial class Window : Form
    {
        int size, dotsize, w, h, gap;
        Point[] xcir, ycir;
        Point[] x, y;
        Point[,] fig;
        double[] xangle, yangle;
        double speed;
        Bitmap bitmap;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            size = 50;
            dotsize = 10;
            gap = 10;
            w = (Canvas.Width - size) / (size + gap);
            h = (Canvas.Height - size) / (size + gap);
            x = new Point[w];
            xcir = new Point[w];
            y = new Point[h];
            ycir = new Point[h];
            xangle = new double[w];
            yangle = new double[h];
            fig = new Point[w, h];
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            speed = 0.0001;
            for (int i = w - 1; i >= 0; i--) 
            {
                xcir[i] = new Point((Canvas.Width - size - gap) - i * (size + gap), 5);
            }
            for (int i = h - 1; i >= 0; i--)
            {
                ycir[i] = new Point(5, (Canvas.Height - size - gap) - i * (size + gap));
            }
        }

        private void Calculate()
        {
            for (int i = 0; i < w; i++)
            {
                xangle[i] += speed * (w - i);
                x[i].X = (int)(xcir[i].X + size / 2 + size / 2 * Math.Cos(xangle[i]));
                x[i].Y = (int)(xcir[i].Y + size / 2 + size / 2 * Math.Sin(xangle[i]));
            }
            for (int i = 0; i < h; i++)
            {
                yangle[i] += speed * (h - i);
                y[i].X = (int)(ycir[i].X + size / 2 + size / 2 * Math.Cos(yangle[i]));
                y[i].Y = (int)(ycir[i].Y + size / 2 + size / 2 * Math.Sin(yangle[i]));
            }
        }

        private void DrawFigures()
        {
            for (int i = 0; i < w; i++)
            {
                for (int j = 0; j < h; j++)
                {
                    fig[i, j] = new Point(x[i].X, y[j].Y);
                    bitmap.SetPixel(fig[i, j].X, fig[i, j].Y, Color.White);
                }
            }
        }

        private void Update(object sender, EventArgs e)
        {
            Canvas.Invalidate();
            for (int t = 0; t < 100; t++)
            {
                Calculate();
                DrawFigures();
                if (xangle[w - 1] >= 2 * Math.PI) 
                {
                    bitmap = new Bitmap(Canvas.Width, Canvas.Height);
                    xangle[w - 1] = 0;
                }
            }
            Canvas.Image = bitmap;
        }

        private void Draw(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            for (int i = 0; i < w; i++)
            {
                g.DrawEllipse(Pens.White, xcir[i].X, xcir[i].Y, size, size);
                g.FillEllipse(Brushes.Red, x[i].X - dotsize / 2, x[i].Y - dotsize / 2, dotsize, dotsize);
            }
            for (int i = 0; i < h; i++)
            {
                g.DrawEllipse(Pens.White, ycir[i].X, ycir[i].Y, size, size);
                g.FillEllipse(Brushes.Red, y[i].X - dotsize / 2, y[i].Y - dotsize / 2, dotsize, dotsize);
            }
            for (int i = 0; i < w; i++)
            {
                for (int j = 0; j < h; j++)
                {
                    g.FillEllipse(Brushes.Red, fig[i, j].X - dotsize / 2, fig[i, j].Y - dotsize / 2, dotsize, dotsize);
                }
            }
        }
    }
}
