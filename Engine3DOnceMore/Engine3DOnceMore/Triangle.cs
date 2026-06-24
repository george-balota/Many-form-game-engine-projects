using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Triangle
{
    public Vector[] p;
    public Pixel shade;
    public Triangle()
    {
        shade = Pixel.RGB(235, 0, 90);
        p = new Vector[3];
        p[0] = new Vector();
        p[1] = new Vector();
        p[2] = new Vector();
    }
    public Triangle(Vector v1, Vector v2, Vector v3)
    {
        shade = Pixel.RGB(235, 0, 90);
        p = new Vector[3];
        p[0] = v1.Clone();
        p[1] = v2.Clone();
        p[2] = v3.Clone();
    }
    public Triangle(float x1, float y1, float z1,
                    float x2, float y2, float z2,
                    float x3, float y3, float z3)
    {
        shade = Pixel.RGB(235, 0, 90);
        p = new Vector[3];
        p[0] = new Vector(x1, y1, z1);
        p[1] = new Vector(x2, y2, z2);
        p[2] = new Vector(x3, y3, z3);
    }
    public float ZValue()
    {
        return (p[0].z + p[1].z + p[2].z) / 3f;
    }
}
