using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boids
{
    class Vector
    {
        public float x;
        public float y;
        public float z;
        public Vector(float _x = 0f, float _y = 0f, float _z = 0f)
        {
            x = _x;
            y = _y;
            z = _z;
        }
        public Vector(PointF p)
        {
            x = p.X;
            y = p.Y;
            z = 0f;
        }
        public Vector Clone()
        {
            return new Vector(x, y, z);
        }
        public float Dot(Vector v)
        {
            return (x * v.x + y * v.y + z * v.z);
        }
        public Vector Cross(Vector v)
        {
            return new Vector(y * v.z - z * v.y, z * v.x - x * v.z, x * v.y - y * v.x);
        }
        public float Magnitude()
        {
            return (float)Math.Sqrt(x * x + y * y + z * z);
        }
        public Vector Normalize()
        {
            float d = (float)Math.Sqrt(x * x + y * y + z * z);
            x /= d;
            y /= d;
            z /= d;
            return Clone();
        }
        public Vector Limit(float value)
        {
            if (Magnitude() > value)
            {
                Vector v = Normalize() * value;
                x = v.x;
                y = v.y;
                z = v.z;
            }
            return Clone();
        }
        public Vector Rotate(float angle)
        {
            float x_ = (float)(Math.Cos(angle) * x - Math.Sin(angle) * y);
            float y_ = (float)(Math.Sin(angle) * x + Math.Sin(angle) * y);
            x = x_;
            y = y_;
            return Clone();
        }
        public Vector Lerp(Vector v)
        {
            x = (x + v.x) * 0.5f;
            y = (y + v.y) * 0.5f;
            z = (z + v.z) * 0.5f;
            return new Vector(x, y, z);
        }
        public static Vector VectorFromAngle(float angle)
        {
            return new Vector((float)Math.Cos(angle), (float)Math.Sin(angle));
        }
        public float AngleFromVector()
        {
            return (float)Math.Atan2(y, x);
        }
        public bool OutsideBounds(float x1, float y1, float x2, float y2)
        {
            if (x1 > x2)
            {
                float t = x1;
                x1 = x2;
                x2 = t;
            }
            if (y1 > y2)
            {
                float t = y1;
                y1 = y2;
                y2 = t;
            }
            if (x >= x1 && y >= y1 && x <= x2 && y <= y2) return false;
            return true;
        }
        public void KeepInBounds(float x1, float y1, float x2, float y2, bool warp = false)
        {
            if (x1 > x2)
            {
                float t = x1;
                x1 = x2;
                x2 = t;
            }
            if (y1 > y2)
            {
                float t = y1;
                y1 = y2;
                y2 = t;
            }
            if (warp)
            {
                if (x < x1) x = x2;
                if (y < y1) y = y2;
                if (x > x2) x = x1;
                if (y > y2) y = y1;
            }
            else
            {
                if (x < x1) x = x1;
                if (y < y1) y = y1;
                if (x > x2) x = x2;
                if (y > y2) y = y2;
            }
        }
        public PointF AsPoint()
        {
            return new PointF(x, y);
        }
        public override string ToString()
        {
            return $"x: {x}, y: {y}, z: {z}";
        }
        public static Vector operator *(Vector v1, float l)
        {
            return new Vector(v1.x * l, v1.y * l, v1.z * l);
        }
        public static Vector operator *(float l, Vector v1)
        {
            return new Vector(v1.x * l, v1.y * l, v1.z * l);
        }
        public static Vector operator /(Vector v1, float l)
        {
            return new Vector(v1.x / l, v1.y / l, v1.z / l);
        }
        public static Vector operator /(float l, Vector v1)
        {
            return new Vector(v1.x / l, v1.y / l, v1.z / l);
        }
        public static Vector operator +(Vector v1, Vector v2)
        {
            return new Vector(v1.x + v2.x, v1.y + v2.y, v1.z + v2.z);
        }
        public static Vector operator -(Vector v1, Vector v2)
        {
            return new Vector(v1.x - v2.x, v1.y - v2.y, v1.z - v2.z);
        }
    }
}
