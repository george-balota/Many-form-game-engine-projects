using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BallsCollision
{
    class Ball
    {
        PointF pos;
        PointF vel;
        float damping;
        float radius;
        float g;
        float t;
        public Ball(float x, float y, float r = 8.0f)
        {
            pos.X = x;
            pos.Y = y;
            radius = r;
            g = 0.1f;
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var bm = Graphics.FromImage(bitmap);
            //var angle = Math.Atan2(vel.Y, vel.X);
            //bm.DrawLine(Pens.White, pos.X, pos.Y, (float)(Math.Cos(angle) * radius + pos.X), (float)(Math.Sin(angle) * radius + pos.Y));
            bm.FillEllipse(Brushes.Red, pos.X - radius, pos.Y - radius, radius * 2, radius * 2);
            return bitmap;
        }
        public void Update(Bitmap bitmap)
        {
            if (Math.Abs(vel.X) <= 0.05f * t) vel.X = 0.0f;
            if (Math.Abs(vel.Y) <= 0.05f * t) vel.Y = 0.0f;
            pos.X += vel.X * t;
            pos.Y += vel.Y * t;
            vel.X *= damping;
            vel.Y *= damping;
            if (vel.Y <= 15.0f) vel.Y += g * t;
            if (pos.X < 0) pos.X = bitmap.Width - 1;
            if (pos.X >= bitmap.Width) pos.X = 0;
            if (pos.Y < 0) pos.Y = bitmap.Height - 1;
            if (pos.Y >= bitmap.Height) pos.Y = 0;
        }
        public void SetEpock(float epocks)
        {
            t = 1.0f / epocks;
            if (epocks != 1) damping = 0.995f;
            else damping = 0.98f;
        }
        public bool ThisBall(PointF click)
        {
            var dist = Math.Pow(pos.X - click.X, 2) + Math.Pow(pos.Y - click.Y, 2);
            if (dist < radius * radius) return true;
            return false;
        }
        public void Picked(PointF loc)
        {
            pos = loc;
            vel = new PointF();
        }
        public List<Ball> Collision(List<Ball> balls)
        {
            for (int i = 0; i < balls.Count; i++) 
            {
                if(balls[i] != this)
                {
                    float dist = (float)Math.Sqrt(Math.Pow(pos.X - balls[i].pos.X, 2) + Math.Pow(pos.Y - balls[i].pos.Y, 2));
                    if (dist <= radius + balls[i].radius)
                    {
                        float overlap = 0.5f * (dist - radius - balls[i].radius);
                        pos.X -= overlap * (pos.X - balls[i].pos.X) / dist;
                        pos.Y -= overlap * (pos.Y - balls[i].pos.Y) / dist;
                        balls[i].pos.X += overlap * (pos.X - balls[i].pos.X) / dist;
                        balls[i].pos.Y += overlap * (pos.Y - balls[i].pos.Y) / dist;

                        float m1 = radius;
                        float m2 = balls[i].radius;
                        float v1x = vel.X;
                        float v1y = vel.Y;
                        float v2x = balls[i].vel.X;
                        float v2y = balls[i].vel.Y;
                        float v1xf, v1yf, v2xf, v2yf;
                        v1xf = v1x - (((m2 + m2) / (m1 + m2)) * Dot(new PointF(v1x - v2x, v1y - v2y), new PointF(pos.X - balls[i].pos.X, pos.Y - balls[i].pos.Y)) / 
                               (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (pos.X - balls[i].pos.X);
                        v1yf = v1y - (((m2 + m2) / (m1 + m2)) * Dot(new PointF(v1x - v2x, v1y - v2y), new PointF(pos.X - balls[i].pos.X, pos.Y - balls[i].pos.Y)) / 
                               (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (pos.Y - balls[i].pos.Y);
                        v2xf = v2x - (((m1 + m1) / (m1 + m2)) * Dot(new PointF(v2x - v1x, v2y - v1y), new PointF(balls[i].pos.X - pos.X, balls[i].pos.Y - pos.Y)) /
                               (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (balls[i].pos.X - pos.X);
                        v2yf = v2y - (((m1 + m1) / (m1 + m2)) * Dot(new PointF(v2x - v1x, v2y - v1y), new PointF(balls[i].pos.X - pos.X, balls[i].pos.Y - pos.Y)) /
                               (Mag(pos, balls[i].pos) * Mag(pos, balls[i].pos))) * (balls[i].pos.Y - pos.Y);
                        vel.X = v1xf;
                        vel.Y = v1yf;
                        balls[i].vel.X = v2xf;
                        balls[i].vel.Y = v2yf;
                    }
                }
            }
            return balls;
        }
        public void Collision(List<Edge> edges)
        {
            for (int i = 0; i < edges.Count; i++) 
            {
                PointF line1 = new PointF(edges[i].end.X - edges[i].start.X, edges[i].end.Y - edges[i].start.Y);
                PointF line2 = new PointF(pos.X - edges[i].start.X, pos.Y - edges[i].start.Y);
                float length = line1.X * line1.X + line1.Y * line1.Y;
                float t = Math.Max(0, Math.Min(length, line1.X * line2.X + line1.Y * line2.Y)) / length;
                PointF closest = new PointF(edges[i].start.X + t * line1.X, edges[i].start.Y + t * line1.Y);
                float dist = (float)Math.Sqrt(Math.Pow(pos.X - closest.X, 2) + Math.Pow(pos.Y - closest.Y, 2));
                if (dist <= radius + edges[i].radius) 
                {
                    Ball fakeBall = new Ball(closest.X, closest.Y, edges[i].radius);
                    fakeBall.vel = new PointF(-vel.X, -vel.Y);

                    float overlap = 1.05f * (dist - radius - fakeBall.radius);
                    pos.X -= overlap * (pos.X - fakeBall.pos.X) / dist;
                    pos.Y -= overlap * (pos.Y - fakeBall.pos.Y) / dist;
                    
                    float m1 = radius;
                    float m2 = fakeBall.radius;
                    float v1x = vel.X;
                    float v1y = vel.Y;
                    float v2x = fakeBall.vel.X;
                    float v2y = fakeBall.vel.Y;
                    float v1xf, v1yf;
                    v1xf = v1x - (Dot(new PointF(v1x - v2x, v1y - v2y), new PointF(pos.X - fakeBall.pos.X, pos.Y - fakeBall.pos.Y)) /
                           (Mag(pos, fakeBall.pos) * Mag(pos, fakeBall.pos))) * (pos.X - fakeBall.pos.X);
                    v1yf = v1y - (Dot(new PointF(v1x - v2x, v1y - v2y), new PointF(pos.X - fakeBall.pos.X, pos.Y - fakeBall.pos.Y)) /
                           (Mag(pos, fakeBall.pos) * Mag(pos, fakeBall.pos))) * (pos.Y - fakeBall.pos.Y);
                    vel.X = v1xf;
                    vel.Y = v1yf;
                }
            }
        }
        public void ApplyForce(float vx, float vy)
        {
            vel.X = vx / 10.0f;
            vel.Y = vy / 10.0f;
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
