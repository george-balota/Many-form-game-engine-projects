using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fill
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Graphics bm;
        List<Point> points;
        Point lastPoint;
        bool drawing, painting;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            points = new List<Point>();
            Canvas.Image = bitmap;
        }

        private void Update(object sender, EventArgs e)
        {
            Point mouse = PointToClient(MousePosition);
            Canvas.MouseDown += Pressed;
            Canvas.MouseUp += Released;
            Canvas.Image = bitmap;
            if (drawing) Draw();
        }

        private void Released(object sender, MouseEventArgs e)
        {
            drawing = false;
            painting = false;
            lastPoint = new Point();
        }

        private void Pressed(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && !painting)
            {
                Point mouse = PointToClient(MousePosition);
                Color target = bitmap.GetPixel(mouse.X, mouse.Y);
                FloodFill_Iterative(mouse.X, mouse.Y, target, Color.FromArgb(random.Next(255), random.Next(255), random.Next(255)));
                painting = true;
            }
            if (e.Button == MouseButtons.Left)
            {
                drawing = true;
            }
        }

        private void Draw()
        {
            Point mouse = PointToClient(MousePosition);
            if (lastPoint.X != 0 && lastPoint.Y != 0) bm.DrawLine(Pens.White, mouse, lastPoint);
            lastPoint = mouse;
        }
        
        private void FloodFill_Recursive(int x, int y, Color target, Color replace)
        {
            if (!(x < bitmap.Width && y < bitmap.Height && x >= 0 && y >= 0)) return;
            if (target == replace) return;
            if (bitmap.GetPixel(x, y) != target) return;
            bitmap.SetPixel(x, y, replace);
            FloodFill_Recursive(x, y - 1, target, replace);
            FloodFill_Recursive(x, y + 1, target, replace);
            FloodFill_Recursive(x - 1, y, target, replace);
            FloodFill_Recursive(x + 1, y, target, replace);
        }

        private void FloodFill_Iterative(int x, int y, Color target, Color replace)
        {
            if (target == replace) return;
            if (bitmap.GetPixel(x, y) != target) return;
            bitmap.SetPixel(x, y, replace);
            List<Point> q = new List<Point>();
            q.Add(new Point(x, y));
            while (q.Count > 0) 
            {
                Point n = q[0];
                q.RemoveAt(0);
                if (n.X > 0 && bitmap.GetPixel(n.X - 1, n.Y) == target) 
                {
                    bitmap.SetPixel(n.X - 1, n.Y, replace);
                    q.Add(new Point(n.X - 1, n.Y));
                }
                if (n.X + 1 < bitmap.Width && bitmap.GetPixel(n.X + 1, n.Y) == target) 
                {
                    bitmap.SetPixel(n.X + 1, n.Y, replace);
                    q.Add(new Point(n.X + 1, n.Y));
                }
                if (n.Y > 0 && bitmap.GetPixel(n.X, n.Y - 1) == target) 
                {
                    bitmap.SetPixel(n.X, n.Y - 1, replace);
                    q.Add(new Point(n.X, n.Y - 1));
                }
                if (n.Y + 1 < bitmap.Height && bitmap.GetPixel(n.X, n.Y + 1) == target) 
                {
                    bitmap.SetPixel(n.X, n.Y + 1, replace);
                    q.Add(new Point(n.X, n.Y + 1));
                }
            }
        }
    }
}
