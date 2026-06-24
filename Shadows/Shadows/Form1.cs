using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shadows
{
    public partial class Window : Form
    {
        Bitmap bitmap;
        Graphics bm;
        List<Edge> edges;
        Block[,] blocks;
        List<PointF> rays;
        bool pressed, light, wasLighted, showrays;
        int size = 20, w, h;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            label1.Parent = button1.Parent = Canvas;
            label1.BackColor = button1.BackColor =  Color.Transparent;
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            edges = new List<Edge>();
            rays = new List<PointF>();
            w = Canvas.Width / size;
            h = Canvas.Height / size;
            blocks = new Block[w, h];
            for (int i = 0; i < blocks.GetLength(0); i++)
                for (int j = 0; j < blocks.GetLength(1); j++)
                {
                    blocks[i, j] = new Block(i, j, size);
                    if (i == 0 || j == 0 || i == blocks.GetLength(0) - 1 || j == blocks.GetLength(1) - 1) blocks[i, j].exists = true;
                }
            CalculateEdges();
        }

        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Transparent);
            Canvas.MouseDown += Pressed;
            Canvas.MouseUp += Released;
            DrawStuff();
            DrawRays();
            Canvas.Image = bitmap;
        }

        private void CalculateRays()
        {
            label1.Text = "";
            rays.Clear();
            float radius = 0.5f;
            Point mouse = PointToClient(MousePosition);
            for (int i = 0; i < edges.Count; i++)
            {
                for (int j = 0; j < 3; j++) 
                {
                    PointF ray = mouse;
                    PointF inc = new PointF();
                    double baseAng = Math.Atan2(edges[i].pos.Y - ray.Y, edges[i].pos.X - ray.X);
                    double ang = 0;
                    if (j == 0) ang = baseAng - 0.005;
                    if (j == 1) ang = baseAng;
                    if (j == 2) ang = baseAng + 0.005;
                    inc.X = (float)(radius * Math.Cos(ang));
                    inc.Y = (float)(radius * Math.Sin(ang));
                    while (ray.X > 0 && ray.X < bitmap.Width && ray.Y > 0 && ray.Y < bitmap.Height)
                    {
                        float x = (ray.X - ray.X % size) / (float)size;
                        float y = (ray.Y - ray.Y % size) / (float)size;
                        if (blocks[(int)x, (int)y].exists) break;
                        ray.X += inc.X;
                        ray.Y += inc.Y;
                    }
                    rays.Add(ray);
                }
            }
            label1.Text = "Edges: " + edges.Count + "; Ray casted: " + rays.Count; 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            showrays = !showrays;
        }

        private void DrawRays()
        {
            Point mouse = PointToClient(MousePosition);
            CalculateRays();
            rays.Sort((x, y) => Math.Atan2(x.Y - mouse.Y, x.X - mouse.X).CompareTo(Math.Atan2(y.Y - mouse.Y, y.X - mouse.X)));
            for (int i = 0; i < rays.Count; i = i + 1)
            {
                if (showrays)
                {
                    bm.DrawLine(Pens.White, mouse, rays[i]);
                    bm.FillEllipse(Brushes.Red, rays[i].X - 3, rays[i].Y - 3, 6, 6);
                }
                if (i + 1 < rays.Count)
                {
                    PointF[] points = new PointF[3];
                    points[0] = mouse;
                    points[1] = rays[i];
                    points[2] = rays[i + 1];
                    if (light) bm.FillPolygon(Brushes.Yellow, points);
                }
                else
                {
                    PointF[] points = new PointF[3];
                    points[0] = mouse;
                    points[1] = rays[0];
                    points[2] = rays[rays.Count - 1];
                    if (light) bm.FillPolygon(Brushes.Yellow, points);
                }
            }
        }

        private void DrawStuff()
        {
            for (int i = 0; i < blocks.GetLength(0); i++)
                for (int j = 0; j < blocks.GetLength(1); j++) bitmap = blocks[i, j].Draw(bitmap);
            if (showrays) foreach (Edge edge in edges) bitmap = edge.Draw(bitmap);
        }

        private void Pressed(object sender, MouseEventArgs e)
        {
            if (!pressed && e.Button == MouseButtons.Left)
            {
                Point mouse = PointToClient(MousePosition);
                int x = mouse.X - mouse.X % size;
                int y = mouse.Y - mouse.Y % size;
                blocks[x / size, y / size].exists = blocks[x / size, y / size].exists ? false : true;
                pressed = true;
                CalculateEdges();
            }
            else if (e.Button == MouseButtons.Right && !wasLighted)
            {
                light = !light;
                wasLighted = true;
            }
        }

        private void Released(object sender, MouseEventArgs e)
        {
            pressed = false;
            wasLighted = false;
        }

        private void CalculateEdges()
        {
            edges.Clear();
            for (int i = 0; i < blocks.GetLength(0); i++)
            {
                for (int j = 0; j < blocks.GetLength(1); j++)
                {
                    if (blocks[i, j].exists) 
                    {
                        if (i > 0 && j > 0)
                        {
                            if (!blocks[i - 1, j].exists && !blocks[i - 1, j - 1].exists && !blocks[i, j - 1].exists)
                                edges.Add(new Edge(i * size, j * size));
                            else if (!blocks[i - 1, j].exists && blocks[i - 1, j - 1].exists && !blocks[i, j - 1].exists)
                                edges.Add(new Edge(i * size, j * size));
                            else if (blocks[i - 1, j].exists && !blocks[i - 1, j - 1].exists && blocks[i, j - 1].exists)
                                edges.Add(new Edge(i * size, j * size));
                        }

                        if (i > 0 && j < blocks.GetLength(1) - 1)
                        {
                            if (!blocks[i - 1, j].exists && !blocks[i - 1, j + 1].exists && !blocks[i, j + 1].exists)
                                edges.Add(new Edge(i * size, (j + 1) * size));
                            else if (!blocks[i - 1, j].exists && blocks[i - 1, j + 1].exists && !blocks[i, j + 1].exists)
                                edges.Add(new Edge(i * size, (j + 1) * size));
                            else if (blocks[i - 1, j].exists && !blocks[i - 1, j + 1].exists && blocks[i, j + 1].exists)
                                edges.Add(new Edge(i * size, (j + 1) * size));
                        }

                        if (i < blocks.GetLength(0) - 1 && j < blocks.GetLength(1) - 1)
                        {
                            if (!blocks[i + 1, j].exists && !blocks[i + 1, j + 1].exists && !blocks[i, j + 1].exists)
                                edges.Add(new Edge((i + 1) * size, (j + 1) * size));
                            else if (!blocks[i + 1, j].exists && blocks[i + 1, j + 1].exists && !blocks[i, j + 1].exists)
                                edges.Add(new Edge((i + 1) * size, (j + 1) * size));
                            else if (blocks[i + 1, j].exists && !blocks[i + 1, j + 1].exists && blocks[i, j + 1].exists)
                                edges.Add(new Edge((i + 1) * size, (j + 1) * size));
                        }

                        if (i < blocks.GetLength(0) - 1 && j > 0)
                        {
                            if (!blocks[i + 1, j].exists && !blocks[i + 1, j - 1].exists && !blocks[i, j - 1].exists)
                                edges.Add(new Edge((i + 1) * size, j * size));
                            else if (!blocks[i + 1, j].exists && blocks[i + 1, j - 1].exists && !blocks[i, j - 1].exists)
                                edges.Add(new Edge((i + 1) * size, j * size));
                            else if (blocks[i + 1, j].exists && !blocks[i + 1, j - 1].exists && blocks[i, j - 1].exists)
                                edges.Add(new Edge((i + 1) * size, j * size));
                        }
                    }
                }
            }
        }
    }
}
