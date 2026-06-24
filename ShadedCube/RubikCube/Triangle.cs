using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubikCube
{
    class Triangle
    {
        public Vector[] points;
        public Triangle(Vector a, Vector b, Vector c)
        {
            points = new Vector[3];
            points[0] = new Vector(a.x, a.y, a.z);
            points[1] = new Vector(b.x, b.y, b.z);
            points[2] = new Vector(c.x, c.y, c.z);
        }
    }
}
