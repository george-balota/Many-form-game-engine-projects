using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asteroids
{
    class Ship
    {
        PointF pos;
        PointF vel;
        PointF[] points;
        double angle;
        double speed;
        float damping;
        int size;
        public bool shooted;
        public Ship(int x, int y)
        {
            points = new PointF[4];
            damping = 0.97f;
            angle = Math.PI;
            speed = 0.3;
            size = 25;
            pos.X = x;
            pos.Y = y;
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            points[0].X = points[3].X = (float)(pos.X + size * Math.Sin(angle));
            points[0].Y = points[3].Y = (float)(pos.Y + size * Math.Cos(angle));

            points[1].X = (float)(pos.X + size * Math.Sin(angle + 2.2 * Math.PI / 3));
            points[1].Y = (float)(pos.Y + size * Math.Cos(angle + 2.2 * Math.PI / 3));

            points[2].X = (float)(pos.X + size * Math.Sin(angle - 2.2 * Math.PI / 3));
            points[2].Y = (float)(pos.Y + size * Math.Cos(angle - 2.2 * Math.PI / 3));
            g.DrawLines(Pens.White, points);
            //g.DrawEllipse(Pens.Red, pos.X - 1, pos.Y - 1, 2, 2);
            //PointF target = new PointF((float)(pos.X + 150 * speed * Math.Sin(angle)), (float)(pos.Y + 150 * speed * Math.Cos(angle)));
            //g.DrawEllipse(Pens.Red, target.X - 1, target.Y - 1, 2, 2);
            return bitmap;
        }
        public void Move(Bitmap bitmap)
        {
            if (Input.KeyPressed(Keys.Left)) angle += 0.075;
            if (Input.KeyPressed(Keys.Right)) angle -= 0.075;
            if (Input.KeyPressed(Keys.Up))
            {
                PointF force = new PointF((float)(speed * Math.Sin(angle)), (float)(speed * Math.Cos(angle)));
                vel.X += force.X;
                vel.Y += force.Y;
            }
            pos.X += vel.X;
            pos.Y += vel.Y;

            if (vel.X < 0.05 && vel.X > -0.05) vel.X = 0;
            else vel.X *= damping;
            if (vel.Y < 0.05 && vel.Y > -0.05) vel.Y = 0;
            else vel.Y *= damping;

            if (pos.X < 0) pos.X = bitmap.Width;
            if (pos.X > bitmap.Width) pos.X = 0;
            if (pos.Y < 0) pos.Y = bitmap.Height;
            if (pos.Y > bitmap.Height) pos.Y = 0;
        }
        public bool ShipDestroyed(List<Asteroid> asteroids)
        {
            foreach (Asteroid asteroid in asteroids)
            {
                double dist = Math.Sqrt(Math.Pow(pos.X - asteroid.pos.X, 2) + Math.Pow(pos.Y - asteroid.pos.Y, 2));
                if (dist < size / 2 + asteroid.size / 2) return true;
            }
            return false;
        }
        public Laser Shoot()
        {
            shooted = true;
            Laser laser = new Laser(points[0].X, points[0].Y, 2, angle, 5f);
            return laser;
        }
    }
}
