using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shadows
{
    class Edge
    {
        public Point pos;
        float size = 5;
        public bool exists;
        public Edge(int x, int y)
        {
            exists = true;
            pos = new Point(x, y);
        }
        public Bitmap Draw(Bitmap bitmap)
        {
            var bm = Graphics.FromImage(bitmap);
            bm.FillEllipse(Brushes.Green, pos.X - size / 2, pos.Y - size / 2, size, size);
            return bitmap;
        }
    }
}
