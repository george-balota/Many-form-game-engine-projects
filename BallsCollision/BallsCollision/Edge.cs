using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BallsCollision
{
    class Edge
    {
        public PointF start;
        public PointF end;
        public float radius;
        public Edge(float sx, float sy, float ex, float ey, float r = 5.0f)
        {
            start.X = sx;
            start.Y = sy;
            end.X = ex;
            end.Y = ey;
            radius = r;
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var bm = Graphics.FromImage(bitmap);
            bm.FillEllipse(Brushes.White, start.X - radius, start.Y - radius, radius * 2, radius * 2);
            bm.FillEllipse(Brushes.White, end.X - radius, end.Y - radius, radius * 2, radius * 2);
            PointF normal = new PointF(-(end.Y - start.Y), end.X - start.X);
            float length = (float)Math.Sqrt(normal.X * normal.X + normal.Y * normal.Y);
            normal.X /= length;
            normal.Y /= length;
            bm.DrawLine(Pens.White, start.X + normal.X * radius, start.Y + normal.Y * radius, end.X + normal.X * radius, end.Y + normal.Y * radius);
            bm.DrawLine(Pens.White, start.X - normal.X * radius, start.Y - normal.Y * radius, end.X - normal.X * radius, end.Y - normal.Y * radius);
            return bitmap;
        }
        public int ThisEdge(PointF click)
        {
            var sdist = Math.Pow(start.X - click.X, 2) + Math.Pow(start.Y - click.Y, 2);
            var edist = Math.Pow(end.X - click.X, 2) + Math.Pow(end.Y - click.Y, 2);
            if (sdist < radius * radius) return 1;
            if (edist < radius * radius) return 2;
            return 0;
        }
        public void Picked(PointF loc, int way)
        {
            if (way == 1) start = loc;
            if (way == 2) end = loc;
        }
    }
}
