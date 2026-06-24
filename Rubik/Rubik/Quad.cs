using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rubik
{
    class Quad
    {
        public SolidBrush color = new SolidBrush(Color.Black);
        public Vector[] points;
        public float dpvalue;
        public bool midQuad;
        public Quad()
        {
            points = new Vector[4];
            for (int i = 0; i < 4; i++) points[i] = new Vector();
        }
        public Quad(float x0, float y0, float z0, float x1, float y1, float z1, 
                    float x2, float y2, float z2, float x3, float y3, float z3)
        {
            points = new Vector[4];
            points[0] = new Vector(x0, y0, z0);
            points[1] = new Vector(x1, y1, z1);
            points[2] = new Vector(x2, y2, z2);
            points[3] = new Vector(x3, y3, z3);
        }
        public Quad(Quad q)
        {
            points = new Vector[4];
            for (int i = 0; i < 4; i++) points[i] = new Vector(q.points[i].x, q.points[i].y, q.points[i].z);
        }
        public bool IsQuadOutside()
        {
            int rgbsum = color.Color.R + color.Color.G + color.Color.B;
            if (Math.Abs(dpvalue) > 0.5f && midQuad) return true;
            if (rgbsum == 0) return false;
            return true;
        }
        public float LengthFromCamera(Vector c)
        {
            Vector v = new Vector((points[0].x + points[1].x + points[2].x + points[3].x) * 0.25f,
                                  (points[0].y + points[1].y + points[2].y + points[3].y) * 0.25f,
                                  (points[0].z + points[1].z + points[2].z + points[3].z) * 0.25f);
            float lenght = (float)Math.Sqrt(Math.Pow(v.x - c.x, 2) + Math.Pow(v.y - c.y, 2) + Math.Pow(v.z - c.z, 2));
            return lenght;
        }
    }
}
