using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubikCube
{
    class Matrix
    {
        public float[,] m;
        public Matrix()
        {
            m = new float[4,4];
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++) m[i, j] = 0;
        }
        public Matrix(char axe, float angle)
        {
            m = new float[4, 4];
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++) m[i, j] = 0;
            if (axe == 'X')
            {
                m[0, 0] = 1.0f;
                m[1, 1] = (float)Math.Cos(angle);
                m[1, 2] = (float)Math.Sin(angle);
                m[2, 1] = -(float)Math.Sin(angle);
                m[2, 2] = (float)Math.Cos(angle);
                m[3, 3] = 1.0f;
            }
            else if (axe == 'Y')
            {
                m[0, 0] = (float)Math.Cos(angle);
                m[0, 2] = (float)Math.Sin(angle);
                m[2, 0] = -(float)Math.Sin(angle);
                m[2, 2] = (float)Math.Cos(angle);
                m[1, 1] = 1.0f;
                m[3, 3] = 1.0f;
            }
            else if (axe == 'Z')
            {
                m[0, 0] = (float)Math.Cos(angle);
                m[0, 1] = (float)Math.Sin(angle);
                m[1, 0] = -(float)Math.Sin(angle);
                m[1, 1] = (float)Math.Cos(angle);
                m[2, 2] = 1.0f;
                m[3, 3] = 1.0f;
            }
        }
        public Vector MatrixMult(Vector ve)
        {
            float x, y, z;
            x = ve.x * m[0, 0] + ve.y * m[1, 0] + ve.z * m[2, 0] + m[3, 0];
            y = ve.x * m[0, 1] + ve.y * m[1, 1] + ve.z * m[2, 1] + m[3, 1];
            z = ve.x * m[0, 2] + ve.y * m[1, 2] + ve.z * m[2, 2] + m[3, 2];
            float w = ve.x * m[0, 3] + ve.y * m[1, 3] + ve.z * m[2, 3] + m[3, 3];
            if (w != 0.0f)
            {
                x /= w;
                y /= w;
                z /= w;
            }
            Vector ret = new Vector(x, y, z);
            return ret;
        }
        public Triangle MatrixMult(Triangle t)
        {
            Vector v1 = MatrixMult(t.points[0]);
            Vector v2 = MatrixMult(t.points[1]);
            Vector v3 = MatrixMult(t.points[2]);
            return new Triangle(v1, v2, v3);
        }
    }
}
