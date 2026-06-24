using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FourierTransform
{
    public partial class Window : Form
    {
        Random random = new Random();
        float[] signalX, signalY;
        List<float[]> fourierY, fourierX;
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
        }

        private void Update(object sender, EventArgs e)
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            if(machineDraw) Fourier();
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
            signalX = new float[drawing.Count];
            signalY = new float[drawing.Count];
            for (int i = 0; i < drawing.Count; i++)
            {
                signalX[i] = drawing[i].X - Canvas.Width / 2;
                signalY[i] = drawing[i].Y - Canvas.Height / 2;
            }
            fourierY = dft(signalY);
            fourierX = dft(signalX);
            fourierX.Sort((a, b) => b[3].CompareTo(a[3]));
            fourierY.Sort((a, b) => b[3].CompareTo(a[3]));
            angle = 0;
            machineDraw = true;
        }

        private List<float[]> dft(float[] x)
        {
            List<float[]> X = new List<float[]>();
            int N = x.Length;
            for (int k = 0; k < N; k++) 
            {
                float re = 0f;
                float im = 0f;
                for (int n = 0; n < N; n++) 
                {
                    double phi = (2 * Math.PI * k * n) / N;
                    re += (float)(x[n] * Math.Cos(phi));
                    im -= (float)(x[n] * Math.Sin(phi));
                }
                re = re / N;
                im = im / N;

                float freq = k;
                float amp = (float)Math.Sqrt(re * re + im * im);
                float phase = (float)Math.Atan2(im, re);

                float[] sth = { re, im, freq, amp, phase };
                X.Add(sth);
            }
            return X;
        }

        private void Fourier()
        {
            var g = Graphics.FromImage(bitmap);
            PointF vx = EpiCycle(Canvas.Width / 2, 100, fourierX, 0);
            PointF vy = EpiCycle(100, Canvas.Height / 2, fourierY, Math.PI / 2);
            PointF newWave = new PointF(vx.X, vy.Y);
            path.Add(newWave);
            g.DrawLine(Pens.White, vx.X, vx.Y, newWave.X, newWave.Y);
            g.DrawLine(Pens.White, vy.X, vy.Y, newWave.X, newWave.Y);
            for (int i = 0; i < path.Count - 1; i++) 
            {
                g.DrawLine(colorDraw, path[i], path[i + 1]);
            }
            angle += 2 * Math.PI / fourierY.Count;
            if (angle > 2 * Math.PI)
            {
                angle = 0;
                path.Clear();
                colorDraw = new Pen(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
            }
        }

        private PointF EpiCycle(float x, float y, List<float[]> fourier, double rotation)
        {
            var g = Graphics.FromImage(bitmap);
            for (int i = 0; i < fourier.Count; i++)
            {
                float prevx = x;
                float prevy = y;

                float freq = fourier[i][2];
                float radius = fourier[i][3];
                float phase = fourier[i][4];

                x += (float)(radius * Math.Cos(freq * angle + phase + rotation));
                y += (float)(radius * Math.Sin(freq * angle + phase + rotation));

                Pen color = new Pen(Color.FromArgb(50, 255, 255, 255));
                g.DrawEllipse(color, prevx - radius, prevy - radius, radius * 2, radius * 2);
                g.DrawLine(Pens.White, prevx, prevy, x, y);
            }
            return new PointF(x, y);
        }
    }
}
