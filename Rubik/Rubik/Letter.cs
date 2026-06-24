using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rubik
{
    class Letter
    {
        Quad[] quads;
        float length;
        float width;
        float height;
        float offset = 1.75f;
        float size = 300f;
        SolidBrush color;
        public List<Quad> visible;
        public Letter(char code)
        {
            color = new SolidBrush(Color.FromArgb(20, 20, 20));
            visible = new List<Quad>();
            if (code == 'f' || code == 'F')
            {
                quads = new Quad[3];
                quads[0] = new Quad(0, 0, 0, 0, 5, 0, 1, 5, 0, 1, 0, 0);
                quads[1] = new Quad(1, 0, 0, 1, 1, 0, 3, 1, 0, 3, 0, 0);
                quads[2] = new Quad(1, 2, 0, 1, 3, 0, 2, 3, 0, 2, 2, 0);
                length = 5;
                width = 3;
                height = 5;
                for (int q = 0; q < quads.Length; q++)
                {
                    for (int p = 0; p < quads[q].points.Length; p++)
                    {
                        quads[q].points[p].x -= width * 0.5f;
                        quads[q].points[p].y -= height * 0.5f;
                        quads[q].points[p].x /= length * 0.5f;
                        quads[q].points[p].y /= length * 0.5f;
                        quads[q].points[p].z -= offset;
                    }
                }
            }
            if (code == 'b' || code == 'B')
            {
                quads = new Quad[6];
                quads[0] = new Quad(5, 0, 0, 5, 5, 0, 4, 5, 0, 4, 0, 0);
                quads[1] = new Quad(4, 4, 0, 4, 5, 0, 2, 5, 0, 2, 4, 0);
                quads[2] = new Quad(4, 0, 0, 4, 1, 0, 2, 1, 0, 2, 0, 0);
                quads[3] = new Quad(4, 2, 0, 4, 3, 0, 2, 3, 0, 2, 2, 0);
                quads[4] = new Quad(2, 1, 0, 2, 2, 0, 1, 2, 0, 1, 1, 0);
                quads[5] = new Quad(2, 3, 0, 2, 4, 0, 1, 4, 0, 1, 3, 0);
                length = 5;
                width = 6;
                height = 5;
                for (int q = 0; q < quads.Length; q++)
                {
                    for (int p = 0; p < quads[q].points.Length; p++)
                    {
                        quads[q].points[p].x -= width * 0.5f;
                        quads[q].points[p].y -= height * 0.5f;
                        quads[q].points[p].x /= length * 0.5f;
                        quads[q].points[p].y /= length * 0.5f;
                        quads[q].points[p].z += offset;
                    }
                }
            }
            if (code == 'l' || code == 'L')
            {
                quads = new Quad[2];
                quads[0] = new Quad(0, 0, 5, 0, 5, 5, 0, 5, 4, 0, 0, 4);
                quads[1] = new Quad(0, 4, 4, 0, 5, 4, 0, 5, 2, 0, 4, 2);
                length = 5;
                width = 7;
                height = 5;
                for (int q = 0; q < quads.Length; q++)
                {
                    for (int p = 0; p < quads[q].points.Length; p++)
                    {
                        quads[q].points[p].z -= width * 0.5f;
                        quads[q].points[p].y -= height * 0.5f;
                        quads[q].points[p].z /= length * 0.5f;
                        quads[q].points[p].y /= length * 0.5f;
                        quads[q].points[p].x -= offset;
                    }
                }
            }
            if (code == 'u' || code == 'U')
            {
                quads = new Quad[3];
                quads[0] = new Quad(0, 0, 5, 0, 0, 0, 1, 0, 0, 1, 0, 5);
                quads[1] = new Quad(3, 0, 5, 3, 0, 0, 4, 0, 0, 4, 0, 5);
                quads[2] = new Quad(1, 0, 1, 1, 0, 0, 3, 0, 0, 3, 0, 1);
                length = 5;
                width = 4;
                height = 5;
                for (int q = 0; q < quads.Length; q++)
                {
                    for (int p = 0; p < quads[q].points.Length; p++)
                    {
                        quads[q].points[p].x -= width * 0.5f;
                        quads[q].points[p].z -= height * 0.5f;
                        quads[q].points[p].x /= length * 0.5f;
                        quads[q].points[p].z /= length * 0.5f;
                        quads[q].points[p].y -= offset;
                    }
                }
            }
            if (code == 'd' || code == 'D')
            {
                quads = new Quad[4];
                quads[0] = new Quad(0, 0, 0, 0, 0, 5, 1, 0, 5, 1, 0, 0);
                quads[1] = new Quad(3, 0, 1, 3, 0, 4, 4, 0, 4, 4, 0, 1);
                quads[2] = new Quad(1, 0, 4, 1, 0, 5, 3, 0, 5, 3, 0, 4);
                quads[3] = new Quad(1, 0, 0, 1, 0, 1, 3, 0, 1, 3, 0, 0);
                length = 5;
                width = 4;
                height = 5;
                for (int q = 0; q < quads.Length; q++)
                {
                    for (int p = 0; p < quads[q].points.Length; p++)
                    {
                        quads[q].points[p].x -= width * 0.5f;
                        quads[q].points[p].z -= height * 0.5f;
                        quads[q].points[p].x /= length * 0.5f;
                        quads[q].points[p].z /= length * 0.5f;
                        quads[q].points[p].y += offset;
                    }
                }
            }
            if (code == 'r' || code == 'R')
            {
                quads = new Quad[6];
                quads[0] = new Quad(0, 0, 0, 0, 5, 0, 0, 5, 1, 0, 0, 1);
                quads[1] = new Quad(0, 0, 1, 0, 1, 1, 0, 1, 4, 0, 0, 4);
                quads[2] = new Quad(0, 2, 1, 0, 3, 1, 0, 3, 3, 0, 2, 3);
                quads[3] = new Quad(0, 1, 3, 0, 3, 3, 0, 3, 4, 0, 1, 4);
                quads[4] = new Quad(0, 3, 2, 0, 4, 2, 0, 4, 3, 0, 3, 3);
                quads[5] = new Quad(0, 4, 3, 0, 5, 3, 0, 5, 4, 0, 4, 4);
                length = 5;
                width = 4;
                height = 5;
                for (int q = 0; q < quads.Length; q++)
                {
                    for (int p = 0; p < quads[q].points.Length; p++)
                    {
                        quads[q].points[p].z -= width * 0.5f;
                        quads[q].points[p].y -= height * 0.5f;
                        quads[q].points[p].z /= length * 0.5f;
                        quads[q].points[p].y /= length * 0.5f;
                        quads[q].points[p].x += offset;
                    }
                }
            }
        }
        public void Render(float[,] matView, Vector camera)
        {
            visible.Clear();
            foreach (Quad q in quads)
            {
                Vector l1 = new Vector(q.points[1].x - q.points[0].x, q.points[1].y - q.points[0].y, q.points[1].z - q.points[0].z);
                Vector l2 = new Vector(q.points[3].x - q.points[0].x, q.points[3].y - q.points[0].y, q.points[3].z - q.points[0].z);
                Vector normal = new Vector(l1.y * l2.z - l1.z * l2.y, l1.z * l2.x - l1.x * l2.z, l1.x * l2.y - l1.y * l2.x);
                Vector origin = new Vector(q.points[0].x - camera.x, q.points[0].y - camera.y, q.points[0].z - camera.z);
                origin.Normalize();
                normal.Normalize();
                float dotprod = normal.x * origin.x + normal.y * origin.y + normal.z * origin.z;
                if (dotprod < 0.0f)
                {
                    Quad tempquad = new Quad(q);
                    tempquad.color = color;
                    for (int i = 0; i < tempquad.points.Length; i++)
                    {
                        tempquad.points[i] = Matrix4x4_MultiplyVector(tempquad.points[i], matView);
                        tempquad.points[i].x /= tempquad.points[i].z;
                        tempquad.points[i].y /= tempquad.points[i].z;
                        tempquad.points[i].Mult(size);
                    }
                    visible.Add(tempquad);
                }
            }
        }
        Vector Matrix4x4_MultiplyVector(Vector v, float[,] m)
        {
            float x, y, z;
            x = v.x * m[0, 0] + v.y * m[1, 0] + v.z * m[2, 0] + m[3, 0];
            y = v.x * m[0, 1] + v.y * m[1, 1] + v.z * m[2, 1] + m[3, 1];
            z = v.x * m[0, 2] + v.y * m[1, 2] + v.z * m[2, 2] + m[3, 2];
            return new Vector(x, y, z);
        }
    }
}
