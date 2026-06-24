using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElasticCollision
{
    class Ball
    {
        public PointF pos;
        public PointF speed;
        SolidBrush color;
        int size;
        public Ball(int x, int y, PointF speed, int size, Color color)
        {
            pos.X = x;
            pos.Y = y;
            this.speed = speed;
            this.size = size;
            this.color = new SolidBrush(color);
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            g.FillEllipse(color, pos.X - size / 2, pos.Y - size / 2, size, size);
            return bitmap;
        }
        public void Move(Bitmap bitmap)
        {
            pos.X += speed.X;
            pos.Y += speed.Y;
            if (pos.X < size / 2 || pos.X > bitmap.Width - size / 2)
            {
                if (pos.X < size / 2) pos.X = size / 2;
                if (pos.X > bitmap.Width - size / 2) pos.X = bitmap.Width - size / 2;
                speed.X *= -1;
            }
            if (pos.Y < size / 2 || pos.Y > bitmap.Height - size / 2)
            {
                if (pos.Y < size / 2) pos.Y = size / 2;
                if (pos.Y > bitmap.Height - size / 2) pos.Y = bitmap.Height - size / 2;
                speed.Y *= -1;
            }
        }
        public Ball[] Collision(Ball[] balls)
        {
            for (int i = 0; i < balls.Length; i++) 
            {
                if (balls[i] != this) 
                {
                    if (Math.Sqrt(Math.Pow(pos.X - balls[i].pos.X, 2) + Math.Pow(pos.Y - balls[i].pos.Y, 2)) < size) 
                    {
                        PointF dir = new PointF(pos.X - balls[i].pos.X, pos.Y - balls[i].pos.Y);
                        double norm = Math.Sqrt(Math.Pow(dir.X, 2) + Math.Pow(dir.Y, 2));
                        pos.X += (float)(dir.X / norm);
                        pos.Y += (float)(dir.Y / norm);
                        float m1 = size;
                        float m2 = balls[i].size;
                        float v1x = speed.X;
                        float v1y = speed.Y;
                        float v2x = balls[i].speed.X;
                        float v2y = balls[i].speed.Y;
                        float v1xf, v1yf, v2xf, v2yf;
                        v1xf = v1x - (((m2 + m2) / (m1 + m2)) * Dot(new PointF(speed.X - balls[i].speed.X, speed.Y - balls[i].speed.Y), new PointF(pos.X - balls[i].pos.X, pos.Y - balls[i].pos.Y)) / (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (pos.X - balls[i].pos.X);
                        v1yf = v1y - (((m2 + m2) / (m1 + m2)) * Dot(new PointF(speed.X - balls[i].speed.X, speed.Y - balls[i].speed.Y), new PointF(pos.X - balls[i].pos.X, pos.Y - balls[i].pos.Y)) / (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (pos.Y - balls[i].pos.Y);
                        v2xf = v2x - (((m1 + m1) / (m1 + m2)) * Dot(new PointF(balls[i].speed.X - speed.X, balls[i].speed.Y - speed.Y), new PointF(balls[i].pos.X - pos.X, balls[i].pos.Y - pos.Y)) / (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (balls[i].pos.X - pos.X);
                        v2yf = v2y - (((m1 + m1) / (m1 + m2)) * Dot(new PointF(balls[i].speed.X - speed.X, balls[i].speed.Y - speed.Y), new PointF(balls[i].pos.X - pos.X, balls[i].pos.Y - pos.Y)) / (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (balls[i].pos.Y - pos.Y);
                        speed.X = v1xf;
                        speed.Y = v1yf;
                        balls[i].speed.X = v2xf;
                        balls[i].speed.Y = v2yf;
                    }
                }
            }
            return balls;
        }
        private float Dot(PointF a, PointF b)
        {
            float dot = a.X * b.X + a.Y * b.Y;
            return dot;
        }
        private float Mag(PointF a, PointF b)
        {
            float mag = (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
            return mag;
        }
    }
}
