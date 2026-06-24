using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MatrixRotation
{
    class _3DShape
    {
        float lenght;
        Vector[] points, rotate, pro2d;
        float distance = 5, angle;
        public _3DShape(float lenght)
        {
            this.lenght = lenght;

            points = new Vector[8];
            pro2d = new Vector[points.Length];
            rotate = new Vector[points.Length];
            points[0] = new Vector(-1, -1, -1);
            points[1] = new Vector(1, -1, -1);
            points[2] = new Vector(1, 1, -1);
            points[3] = new Vector(-1, 1, -1);
            points[4] = new Vector(-1, -1, 1);
            points[5] = new Vector(1, -1, 1);
            points[6] = new Vector(1, 1, 1);
            points[7] = new Vector(-1, 1, 1);
            for (int i = 0; i < pro2d.Length; i++)
            {
                rotate[i] = points[i];
            }
        }
        public void Render()
        {
            for (int i = 0; i < pro2d.Length; i++)
            {
                float z = 1 / (distance - rotate[i].z);
                float[,] promatrix =
                {
                    { z, 0, 0 },
                    { 0, z, 0 },
                    { 0, 0, 0 }
                };
                pro2d[i] = MatMult(promatrix, rotate[i]);
                pro2d[i].Mult(lenght * distance);
            }
        }
        public void Rotate(float ang, string axe)
        {
            angle = ang;
            float[,] rotateZ =
            {
                { (float)Math.Cos(angle), (float)-Math.Sin(angle), 0 },
                { (float)Math.Sin(angle), (float)Math.Cos(angle), 0 },
                { 0, 0, 1 }
            };
            float[,] rotateY =
            {
                { (float)Math.Cos(angle), 0, (float)-Math.Sin(angle) },
                { 0, 1, 0},
                { (float)Math.Sin(angle), 0, (float)Math.Cos(angle) }
            };
            float[,] rotateX =
            {
                { 1, 0, 0 },
                { 0, (float)Math.Cos(angle), (float)-Math.Sin(angle) },
                { 0, (float)Math.Sin(angle), (float)Math.Cos(angle) }
            };
            for (int i = 0; i < pro2d.Length; i++)
            {
                if (axe == "Y") rotate[i] = MatMult(rotateY, points[i]);
                else if (axe == "X") rotate[i] = MatMult(rotateX, points[i]);
                else if (axe == "Z") rotate[i] = MatMult(rotateZ, points[i]);
                else if (axe == "XY")
                {
                    rotate[i] = MatMult(rotateX, points[i]);
                    rotate[i] = MatMult(rotateY, rotate[i]);
                }
                else if (axe == "XZ")
                {
                    rotate[i] = MatMult(rotateX, points[i]);
                    rotate[i] = MatMult(rotateZ, rotate[i]);
                }
                else if (axe == "YZ")
                {
                    rotate[i] = MatMult(rotateY, points[i]);
                    rotate[i] = MatMult(rotateZ, rotate[i]);
                }
                else if (axe == "XYZ")
                {
                    rotate[i] = MatMult(rotateX, points[i]);
                    rotate[i] = MatMult(rotateY, rotate[i]);
                    rotate[i] = MatMult(rotateZ, rotate[i]);
                }
            }
        }
        public Bitmap Show(Bitmap bitmap, float tx, float ty)
        {
            var gr = Graphics.FromImage(bitmap);
            for (int i = 0; i < 4; i++)
            {
                PointF tempX = new PointF(pro2d[i].x, pro2d[i].y);
                PointF tempY = new PointF(pro2d[(i + 1) % 4].x, pro2d[(i + 1) % 4].y);
                gr.DrawLine(Pens.White, Translate(tx, ty, tempX), Translate(tx, ty, tempY));
                tempX = new PointF(pro2d[i + 4].x, pro2d[i + 4].y);
                tempY = new PointF(pro2d[((i + 1) % 4) + 4].x, pro2d[((i + 1) % 4) + 4].y);
                gr.DrawLine(Pens.White, Translate(tx, ty, tempX), Translate(tx, ty, tempY));
                tempX = new PointF(pro2d[i].x, pro2d[i].y);
                tempY = new PointF(pro2d[i + 4].x, pro2d[i + 4].y);
                gr.DrawLine(Pens.White, Translate(tx, ty, tempX), Translate(tx, ty, tempY));
            }
            return bitmap;
        }

        private PointF Translate(float x, float y, PointF p)
        {
            PointF temp = new PointF(p.X + x, p.Y + y);
            return temp;
        }

        private Vector MatMult(float[,] a, Vector vec)
        {
            int m = 0;
            float[,] b =
            {
                { vec.x },
                { vec.y },
                { vec.z },
            };
            if (a.GetLength(1) == b.GetLength(0)) m = a.GetLength(1);
            float[,] temp = new float[a.GetLength(0), b.GetLength(1)];
            for (int i = 0; i < temp.GetLength(0); i++)
            {
                for (int j = 0; j < temp.GetLength(1); j++)
                {
                    float sum = 0f;
                    for (int k = 0; k < m; k++) sum += a[i, k] * b[k, j];
                    temp[i, j] = sum;
                }
            }
            return new Vector(temp[0, 0], temp[1, 0], temp[2, 0]);
        }
    }
}
