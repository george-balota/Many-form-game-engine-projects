using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RayMarching
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Graphics bm;
        Blob[] blobs;
        PointF dir, current;
        float angle;
        List<PointF> points;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            blobs = new Blob[10];
            for (int i = 0; i < blobs.Length; i++) 
                blobs[i] = new Blob(random.Next(bitmap.Width), random.Next(bitmap.Height), random.Next(100));
            current.X = bitmap.Width / 2;
            current.Y = bitmap.Height / 2;
            points = new List<PointF>();
        }

        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Black);
            dir.X = (float)Math.Cos(angle);
            dir.Y = (float)Math.Sin(angle);
            current.X = bitmap.Width / 2;
            current.Y = bitmap.Height / 2;
            while (current.X < bitmap.Width && current.X >= 0 && current.Y < bitmap.Height && current.Y >= 0) 
            {
                float minDist = float.MaxValue;
                for (int i = 0; i < blobs.Length; i++)
                {
                    float tDist = SignedDistance(current, blobs[i].pos, blobs[i].r);
                    if (tDist < minDist) minDist = tDist;
                }
                if (minDist < 1)
                {
                    points.Add(current);
                    break;
                }
                bm.DrawEllipse(Pens.Blue, current.X - minDist, current.Y - minDist, minDist * 2, minDist * 2);
                current.X += dir.X * minDist;
                current.Y += dir.Y * minDist;
            }
            bm.DrawLine(Pens.White, bitmap.Width * 0.5f, bitmap.Height * 0.5f, current.X, current.Y);
            for (int i = 0; i < blobs.Length; i++) bitmap = blobs[i].Show(bitmap);
            for (int i = 0; i < points.Count; i++) bm.FillEllipse(Brushes.Red, points[i].X - 2, points[i].Y - 2, 4, 4);
            angle += 0.005f;
            if (angle >= 2 * Math.PI)
            {
                points.Clear();
                angle = 0;
            }
            Canvas.Image = bitmap;
        }

        private float SignedDistance(PointF a, PointF b, float radius)
        {
            float dist = (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
            return dist - radius;
        }
    }
}
