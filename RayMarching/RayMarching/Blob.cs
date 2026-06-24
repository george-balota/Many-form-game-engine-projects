using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RayMarching
{
    class Blob
    {
        public PointF pos;
        public float r;
        public Blob(float x, float y, float r)
        {
            pos = new PointF(x, y);
            this.r = r;
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            g.DrawEllipse(Pens.White, pos.X - r, pos.Y - r, r * 2, r * 2);
            return bitmap;
        }
    }
}
