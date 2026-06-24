using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LorenzAttractor
{
    public partial class Form1 : Form
    {
        struct Vector
        {
            public float x, y, z;
            public Vector(float _x,float _y,float _z) { x = _x; y = _y; z = _z; }
        }
        Bitmap bCanvas;
        Graphics gCanvas;
        float x = 0.001f;
        float y;
        float z;
        float a = 10f;
        float b = 28f;
        float c = 8f / 3f;
        float dt = 0.01f;
        float scale = 120f;
        float angleX, angleY;
        float far = 70f;
        int iterations = 2;
        List<Vector> list;
        public Form1()
        {
            InitializeComponent();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            gCanvas = Graphics.FromImage(bCanvas);
            list = new List<Vector>();
        }
        private void Update(object sender, EventArgs e)
        {
            gCanvas.Clear(Color.Black);
            for (int i = 0; i < iterations; i++)
            {
                float dx = (a * (y - x)) * dt;
                float dy = (x * (b - z) - y) * dt;
                float dz = (x * y - c * z) * dt;
                x += dx;
                y += dy;
                z += dz;
                list.Add(new Vector(x, y, z));
            }
            float global = 3f - (2f * (a + c + 1)) / (a + 1f + (float)Math.Sqrt((a - 1) * (a - 1) + 4 * a * b));
            Debug.WriteLine(global + " " + x + " " + y + " " + z);
            if (Input.KeyHeld(Keys.Up)) angleX += 0.1f;
            if (Input.KeyHeld(Keys.Down)) angleX -= 0.1f;
            if (Input.KeyHeld(Keys.Right)) angleY += 0.1f;
            if (Input.KeyHeld(Keys.Left)) angleY -= 0.1f;
            float[,] rotateX =
            {
                { 1, 0, 0 },
                { 0, (float)Math.Cos(angleX), (float)-Math.Sin(angleX) },
                { 0, (float)Math.Sin(angleX), (float)Math.Cos(angleX) }
            };
            float[,] rotateY =
            {
                { (float)Math.Cos(angleY), 0, (float)-Math.Sin(angleY) },
                { 0, 1, 0},
                { (float)Math.Sin(angleY), 0, (float)Math.Cos(angleY) }
            };

            for (int i = 0; i < list.Count - 1; i++)
            {
                PointF p1 = new PointF(list[i].x * 10f + bCanvas.Width / 2f, list[i].y * 10f + bCanvas.Height / 2f);
                PointF p2 = new PointF(list[i + 1].x * 10f + bCanvas.Width / 2f, list[i + 1].y * 10f + bCanvas.Height / 2f);
                //Vector nv1 = new Vector(list[i].x - global / 2f, list[i].y - global / 2f, list[i].z - global / 2f);
                //Vector nv2 = new Vector(list[i + 1].x - global / 2f, list[i + 1].y - global / 2f, list[i + 1].z - global / 2f);
                //Vector v1 = MatMult(rotateY, MatMult(rotateX, nv1));
                //Vector v2 = MatMult(rotateY, MatMult(rotateX, nv2));
                //PointF p1 = new PointF((v1.x / (v1.z + far)) * scale + bCanvas.Width / 2f, (v1.y / (v1.z + far)) * scale + bCanvas.Height / 2f);
                //PointF p2 = new PointF((v2.x / (v2.z + far)) * scale + bCanvas.Width / 2f, (v2.y / (v2.z + far)) * scale + bCanvas.Height / 2f);
                try { gCanvas.DrawLine(Pens.White, p1, p2); } catch { }
            }
            Canvas.Image = bCanvas;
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
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }
    }
}
