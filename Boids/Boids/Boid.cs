using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boids
{
    class Boid
    {
        public Vector pos;
        public Vector vel;
        public Vector ahead;
        public Vector head;
        public Vector right;
        public Vector left;
        public float factor;
        public float speed = 3f;
        public float radius = 20f;
        public float distahead = 70f;
        public bool dummy;
        public Boid(float px, float py, float ang, bool wall = false)
        {
            pos = new Vector(px, py);
            vel = Vector.VectorFromAngle(ang);
            ahead = pos + 100f * vel;
            dummy = wall;
        }
        public Bitmap Render(Bitmap b)
        {
            if (!dummy)
            {
                pos = pos + speed * vel;
                if (pos.x < 0) pos.x = b.Width - 1;
                if (pos.y < 0) pos.y = b.Height - 1;
                if (pos.x >= b.Width) pos.x = 0f;
                if (pos.y >= b.Height) pos.y = 0f;
                float angle = vel.AngleFromVector();
                head = pos + radius * vel;
                right = pos + radius * Vector.VectorFromAngle(angle + 3.14159f / 1.2f);
                left = pos + radius * Vector.VectorFromAngle(angle - 3.14159f / 1.2f);
                ahead = pos + 100f * vel;
                Graphics g = Graphics.FromImage(b);
                //g.FillEllipse(Brushes.Red, posx - 5, posy - 5, 10, 10);
                g.DrawLine(Pens.White, head.x, head.y, right.x, right.y);
                g.DrawLine(Pens.White, head.x, head.y, left.x, left.y);
                g.DrawLine(Pens.White, left.x, left.y, right.x, right.y);
                //g.DrawLine(Pens.Red, head.x, head.y, ahead.x, ahead.y);
                //g.DrawEllipse(Pens.Red, posx - radius, posy - radius, radius * 2f, radius * 2f);
            }
            return b;
        }
    }
}
