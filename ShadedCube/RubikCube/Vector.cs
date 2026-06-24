using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubikCube
{
    class Vector
    {
        public float x;
        public float y;
        public float z;
        public Vector(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        public static Vector operator *(Vector rhs, float rls)
        {
            return new Vector(rhs.x * rls, rhs.y * rls, rhs.z * rls);
        }
        public static Vector operator /(Vector rhs, float rls)
        {
            return new Vector(rhs.x / rls, rhs.y / rls, rhs.z / rls);
        }
        public static Vector operator +(Vector rhs, float rls)
        {
            return new Vector(rhs.x + rls, rhs.y + rls, rhs.z + rls);
        }
        public static Vector operator -(Vector rhs, float rls)
        {
            return new Vector(rhs.x - rls, rhs.y - rls, rhs.z - rls);
        }
        public static Vector operator +(Vector rhs, Vector rls)
        {
            return new Vector(rhs.x + rls.x, rhs.y + rls.y, rhs.z + rls.z);
        }
        public static Vector operator -(Vector rhs, Vector rls)
        {
            return new Vector(rhs.x - rls.x, rhs.y - rls.y, rhs.z - rls.z);
        }
        public Vector CrossProduct(Vector a)
        {
            return new Vector(a.y * z - a.z * y, a.z * x - a.x * z, a.x * y - a.y * x);
        }
        public float DotProduct(Vector a)
        {
            return (x * a.x + y * a.y + z * a.z);
        }
        public void Normalise()
        {
            float length = (float)Math.Sqrt(x * x + y * y + z * z);
            x /= length;
            y /= length;
            z /= length;
        }
    }
}
