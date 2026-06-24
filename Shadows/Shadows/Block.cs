using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shadows
{
    class Block
    {
        public Point pos;
        SolidBrush color;
        int size;
        public bool exists;
        public Block(int x, int y, int size)
        {
            this.size = size;
            pos = new Point(x * size, y * size);
            color = new SolidBrush(Color.Blue);
        }
        public Bitmap Draw(Bitmap bitmap)
        {
            if (exists)
            {
                var bm = Graphics.FromImage(bitmap);
                bm.FillRectangle(color, pos.X, pos.Y, size, size);
            }
            return bitmap;
        }
    }
}
