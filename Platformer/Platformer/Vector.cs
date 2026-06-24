using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Platformer
{
    class Vector
    {
        public float x;
        public float y;
        public Vector(float _x = 0f, float _y = 0f)
        {
            x = _x;
            y = _y;
        }
        public Vector(PointF p)
        {
            x = p.X;
            y = p.Y;
        }
        public float Dot(Vector v)
        {
            return (x * v.x + y * v.y);
        }
        public float Magnitude()
        {
            return (float)Math.Sqrt(x * x + y * y);
        }
        public Vector Normalize()
        {
            float d = (float)Math.Sqrt(x * x + y * y);
            x /= d;
            y /= d;
            return new Vector(x, y);
        }
        public Vector VectorFromAngle(float angle)
        {
            return new Vector((float)Math.Cos(angle), (float)Math.Sin(angle));
        }
        public float AngleFromVector()
        {
            return (float)Math.Atan2(y, x);
        }
        public bool OutsideBounds(int x1, int y1, int x2, int y2)
        {
            if (x >= x1 && y >= y1 && x <= x2 && y <= y2) return false;
            return true;
        }
        public PointF AsPoint()
        {
            return new PointF(x, y);
        }
        public string Info()
        {
            return $"x: {x}, y: {y}";
        }
        public static Vector operator *(Vector v1, float scalar)
        {
            return new Vector(v1.x * scalar, v1.y * scalar);
        }
        public static Vector operator *(float scalar, Vector v1)
        {
            return new Vector(v1.x * scalar, v1.y * scalar);
        }
        public static Vector operator +(Vector v1, Vector v2)
        {
            return new Vector(v1.x + v2.x, v1.y + v2.y);
        }
        public static Vector operator -(Vector v1, Vector v2)
        {
            return new Vector(v1.x - v2.x, v1.y - v2.y);
        }
    }
}
