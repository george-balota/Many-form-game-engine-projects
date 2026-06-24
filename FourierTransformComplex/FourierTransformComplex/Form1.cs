using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FourierTransformComplex
{
    public partial class Window : Form
    {
        Random random = new Random();
        List<PointF> signal;
        List<float[]> fourier;
        Bitmap bitmap;
        double angle;
        List<PointF> path;
        List<PointF> drawing;
        Pen colorDraw;
        bool canDraw, machineDraw;
        public Window()
        {
            InitializeComponent();
            Start();
        }
        private void Start()
        {
            colorDraw = new Pen(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
            path = new List<PointF>();
            drawing = new List<PointF>();
            signal = new List<PointF>();
        }

        private void Update(object sender, EventArgs e)
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            if (machineDraw) Fourier();
            DrawOnCanvas();
            Canvas.Image = bitmap;
        }

        private void DrawOnCanvas()
        {
            if (canDraw)
            {
                PointF mouse = PointToClient(MousePosition);
                drawing.Add(mouse);
            }
            if (!machineDraw)
            {
                for (int i = 0; i < drawing.Count - 1; i++)
                {
                    var g = Graphics.FromImage(bitmap);
                    g.DrawLine(Pens.White, drawing[i], drawing[i + 1]);
                }
            }
        }

        private void Canvas_MouseDown(object sender, MouseEventArgs e)
        {
            drawing.Clear();
            path.Clear();
            canDraw = true;
            machineDraw = false;
        }

        private void Canvas_MouseUp(object sender, MouseEventArgs e)
        {
            canDraw = false;
            signal.Clear();
            for (int i = 0; i < drawing.Count; i++)
            {
                PointF c = new PointF(drawing[i].X - Canvas.Width / 2, drawing[i].Y - Canvas.Height / 2);
                signal.Add(c);
            }
            fourier = dft(signal);
            fourier.Sort((a, b) => b[3].CompareTo(a[3]));
            angle = 0;
            machineDraw = true;
        }

        private PointF ComplexMult(PointF a, PointF b)
        {
            PointF mult = new PointF
            {
                X = a.X * b.X - a.Y * b.Y,
                Y = a.X * b.Y + a.Y * b.X
            };
            return mult;
        }

        private List<float[]> dft(List<PointF> x)
        {
            List<float[]> X = new List<float[]>();
            int N = x.Count;
            for (int k = 0; k < N; k++)
            {
                PointF sum = new PointF(0f, 0f);
                for (int n = 0; n < N; n++)
                {
                    double phi = (2 * Math.PI * k * n) / N;
                    PointF c = new PointF((float)Math.Cos(phi), (float)-Math.Sin(phi));
                    sum.X += ComplexMult(x[n], c).X;
                    sum.Y += ComplexMult(x[n], c).Y;
                }
                sum.X = sum.X / N;
                sum.Y = sum.Y / N;

                float freq = k;
                float amp = (float)Math.Sqrt(sum.X * sum.X + sum.Y * sum.Y);
                float phase = (float)Math.Atan2(sum.Y, sum.X);

                float[] sth = { sum.X, sum.Y, freq, amp, phase };
                X.Add(sth);
            }
            return X;
        }

        private void Fourier()
        {
            var g = Graphics.FromImage(bitmap);
            PointF newWave = EpiCycle(Canvas.Width / 2, Canvas.Height / 2, fourier);
            path.Add(newWave);
            for (int i = 0; i < path.Count - 1; i++)
            {
                g.DrawLine(colorDraw, path[i], path[i + 1]);
            }
            angle += 2 * Math.PI / fourier.Count;
            if (angle > 2 * Math.PI)
            {
                angle = 0;
                path.Clear();
                colorDraw = new Pen(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
            }
        }

        private PointF EpiCycle(float x, float y, List<float[]> fourier)
        {
            var g = Graphics.FromImage(bitmap);
            for (int i = 0; i < fourier.Count; i++)
            {
                float prevx = x;
                float prevy = y;

                float freq = fourier[i][2];
                float radius = fourier[i][3];
                float phase = fourier[i][4];

                x += (float)(radius * Math.Cos(freq * angle + phase));
                y += (float)(radius * Math.Sin(freq * angle + phase));

                Pen color = new Pen(Color.FromArgb(50, 255, 255, 255));
                g.DrawEllipse(color, prevx - radius, prevy - radius, radius * 2, radius * 2);
                g.DrawLine(Pens.White, prevx, prevy, x, y);
            }
            return new PointF(x, y);
        }
    }
}
