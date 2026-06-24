using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RayCasting
{
    class Object
    {
        public PointF st, en;
        public Object(float x1, float y1, float x2, float y2)
        {
            st = new PointF(x1, y1);
            en = new PointF(x2, y2);
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            g.DrawLine(Pens.White, st, en);
            g.Dispose();
            return bitmap;
        }
        public List<Object> Rectangle(List<Object> o, float x1, float y1, float x2, float y2, 
                                                      float x3, float y3, float x4, float y4)
        {
            o.Add(new Object(x1, y1, x2, y2));
            o.Add(new Object(x2, y2, x3, y3));
            o.Add(new Object(x3, y3, x4, y4));
            o.Add(new Object(x4, y4, x1, y1));
            return o;
        }
    }
}
