using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteroids
{
    class Laser
    {
        PointF pos;
        PointF offset;
        PointF vel;
        double angle;
        float speed;
        int size;
        public Laser(float x, float y, int size, double angle, float speed)
        {
            pos.X = x;
            pos.Y = y;
            this.size = size;
            this.angle = angle;
            this.speed = speed;
            vel = new PointF((float)(speed * Math.Sin(angle)), (float)(speed * Math.Cos(angle)));
            offset = new PointF(pos.X + vel.X, pos.Y + vel.Y);
        }
        public void Move()
        {
            pos.X += vel.X;
            pos.Y += vel.Y;

            offset.X += vel.X;
            offset.Y += vel.Y;
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            g.DrawLine(Pens.White, pos, offset);
            return bitmap;
        }
        public bool DeletShot(Bitmap bitmap)
        {
            if (pos.X < 0 || pos.Y > bitmap.Width || pos.Y < 0 || pos.Y > bitmap.Height) return true;
            return false;
        }
        public int[] HitAsteroid(List<Asteroid> asteroids)
        {
            int[] props = new int[2];
            foreach (Asteroid asteroid in asteroids)
            {
                double dist = Math.Sqrt(Math.Pow(pos.X - asteroid.pos.X, 2) + Math.Pow(pos.Y - asteroid.pos.Y, 2));
                if (dist < size / 2 + asteroid.size / 2)
                {
                    props[0] = 1;
                    props[1] = asteroids.IndexOf(asteroid);
                }
            }
            return props;
        }
    }
}
