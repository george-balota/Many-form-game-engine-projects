using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rubik
{
    class Vector
    {
        public float x, y, z;
        public Vector() { x = y = z = 0.0f; }
        public Vector(float _x, float _y, float _z) { x = _x; y = _y; z = _z; }
        public void Mult(float factor) { x *= factor; y *= factor; z *= factor; }
        public void Normalize()
        {
            float l = (float)Math.Sqrt(x * x + y * y + z * z);
            x /= l;
            y /= l;
            z /= l;
        }
    }
}
