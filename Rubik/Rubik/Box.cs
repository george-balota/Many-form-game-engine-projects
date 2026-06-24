using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rubik
{
    class Box
    {
        public List<Quad> visible;
        public Quad[] quads;
        SolidBrush[] colors;
        public float angleX, angleY, angleZ, size;
        public bool midBox;
        public Box(float offX, float offY, float offZ, SolidBrush front, SolidBrush right, SolidBrush left, 
                                                       SolidBrush back, SolidBrush up, SolidBrush down)
        {
            visible = new List<Quad>();
            colors = new SolidBrush[6];
            colors[0] = front;
            colors[1] = right;
            colors[2] = left;
            colors[3] = back;
            colors[4] = up;
            colors[5] = down;

            size = 300.0f;
            quads = new Quad[6];
            quads[0] = new Quad(0, 0, 0, 0, 1, 0, 1, 1, 0, 1, 0, 0);
            quads[1] = new Quad(1, 0, 0, 1, 1, 0, 1, 1, 1, 1, 0, 1);
            quads[2] = new Quad(0, 0, 1, 0, 1, 1, 0, 1, 0, 0, 0, 0);
            quads[3] = new Quad(1, 0, 1, 1, 1, 1, 0, 1, 1, 0, 0, 1);
            quads[4] = new Quad(1, 0, 0, 1, 0, 1, 0, 0, 1, 0, 0, 0);
            quads[5] = new Quad(0, 1, 0, 0, 1, 1, 1, 1, 1, 1, 1, 0);
            for (int q = 0; q < quads.Length; q++)
            {
                for (int p = 0; p < quads[q].points.Length; p++)
                {
                    quads[q].points[p].x -= 0.5f - offX;
                    quads[q].points[p].y -= 0.5f - offY;
                    quads[q].points[p].z -= 0.5f - offZ;
                }
            }
        }
        public void Render(float[,] matView, Vector camera)
        {
            visible.Clear();
            Quad[] viewed = new Quad[6];
            for (int i = 0; i < viewed.Length; i++)
            {
                viewed[i] = new Quad();
                viewed[i].color = colors[i];
                viewed[i].midQuad = midBox;
                for (int j = 0; j < viewed[i].points.Length; j++)
                    viewed[i].points[j] = Matrix3x3_MultiplyVector(quads[i].points[j], RotateXYZ(angleX, angleY, angleZ));
            }
            foreach (Quad q in viewed)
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
                    q.dpvalue = dotprod;
                    for (int i = 0; i < q.points.Length; i++)
                    {
                        q.points[i] = Matrix4x4_MultiplyVector(q.points[i], matView);
                        q.points[i].x /= q.points[i].z;
                        q.points[i].y /= q.points[i].z;
                        q.points[i].Mult(size);
                    }
                    visible.Add(q);
                }
            }
        }
        float[,] RotateXYZ(float angleX, float angleY, float angleZ)
        {
            float[,] rotateXYZ = new float[3, 3];
            rotateXYZ[0, 0] = (float)(Math.Cos(angleY) * Math.Cos(angleZ));
            rotateXYZ[0, 1] = (float)(-Math.Cos(angleY) * Math.Sin(angleZ));
            rotateXYZ[0, 2] = (float)Math.Sin(angleY);
            rotateXYZ[1, 0] = (float)(Math.Cos(angleX) * Math.Sin(angleZ) + Math.Sin(angleX) * Math.Sin(angleY) * Math.Cos(angleZ));
            rotateXYZ[1, 1] = (float)(Math.Cos(angleX) * Math.Cos(angleZ) - Math.Sin(angleX) * Math.Sin(angleY) * Math.Sin(angleZ));
            rotateXYZ[1, 2] = (float)(-Math.Sin(angleX) * Math.Cos(angleY));
            rotateXYZ[2, 0] = (float)(Math.Sin(angleX) * Math.Sin(angleZ) - Math.Cos(angleX) * Math.Sin(angleY) * Math.Cos(angleZ));
            rotateXYZ[2, 1] = (float)(Math.Sin(angleX) * Math.Cos(angleZ) - Math.Cos(angleX) * Math.Sin(angleY) * Math.Sin(angleZ));
            rotateXYZ[2, 2] = (float)(Math.Cos(angleX) * Math.Cos(angleY));
            return rotateXYZ;
        }
        Vector Matrix3x3_MultiplyVector(Vector v, float[,] m)
        {
            float x, y, z;
            x = v.x * m[0, 0] + v.y * m[0, 1] + v.z * m[0, 2];
            y = v.x * m[1, 0] + v.y * m[1, 1] + v.z * m[1, 2];
            z = v.x * m[2, 0] + v.y * m[2, 1] + v.z * m[2, 2];
            return new Vector(x, y, z);
        }
        Vector Matrix4x4_MultiplyVector(Vector v, float[,] m)
        {
            float x, y, z;
            x = v.x * m[0,0] + v.y * m[1,0] + v.z * m[2,0] + m[3,0];
            y = v.x * m[0,1] + v.y * m[1,1] + v.z * m[2,1] + m[3,1];
            z = v.x * m[0,2] + v.y * m[1,2] + v.z * m[2,2] + m[3,2];
            return new Vector(x, y, z);
        }
    }
}
