using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteroids
{
    class Asteroid
    {
        PointF[] shape;
        public PointF pos;
        PointF vel;
        public int size;
        int vertices;
        int[] offsetVer;
        public Asteroid(float x, float y, int size, int vertices, int[] offsetVer, float velx, float vely)
        {
            pos.X = x;
            pos.Y = y;
            vel.X = velx;
            vel.Y = vely;
            this.size = size;
            this.vertices = vertices;
            this.offsetVer = offsetVer;
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            MakeShape();
            g.DrawLines(Pens.White, shape);
            return bitmap;
        }
        public void Move(Bitmap bitmap)
        {
            pos.X += vel.X;
            pos.Y += vel.Y;
            
            if (pos.X < 0) pos.X = bitmap.Width;
            if (pos.X > bitmap.Width) pos.X = 0;
            if (pos.Y < 0) pos.Y = bitmap.Height;
            if (pos.Y > bitmap.Height) pos.Y = 0;
        }
        private void MakeShape()
        {
            shape = new PointF[vertices + 1];
            for (int i = 0; i < shape.Length - 1; i++) 
            {
                double angle = map(i, 0, vertices, 0, 2 * Math.PI);
                float r = size / 2 + offsetVer[i];
                PointF vertex = new PointF((float)(pos.X + r * Math.Sin(angle)), (float)(pos.Y + r * Math.Cos(angle)));
                shape[i] = vertex;
            }
            shape[shape.Length - 1] = shape[0];
        }
        private double map(double number, double min, double max, double mapmin, double mapmax)
        {
            double len = Math.Sqrt(Math.Pow(min - max, 2));
            double lenmap = Math.Sqrt(Math.Pow(mapmin - mapmax, 2));
            double scaler = lenmap / len;
            return (mapmin + number * scaler);
        }
    }
}
