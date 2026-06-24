using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TimeElapse
{
    class BouncyBoi
    {
        public float px;
        public float py;
        public float vx;
        public float vy;
        public float ax;
        public float ay;
        public float radius = 25f;
        public float friction = 0.9f;
        public int jumps = 2;
        public BouncyBoi(float px, float py)
        {
            this.px = px;
            this.py = py;
        }
        public Bitmap Render(Bitmap b)
        {
            Graphics g = Graphics.FromImage(b);
            g.FillEllipse(Brushes.DarkRed, px - radius, py - radius, radius * 2, radius * 2);
            g.Dispose();
            return b;
        }
    }
}
