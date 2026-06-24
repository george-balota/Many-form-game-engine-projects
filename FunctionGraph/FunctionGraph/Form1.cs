using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FunctionGraph
{
    public partial class Window : Form
    {
        Bitmap bitmap;
        Graphics bm;
        PointF origin;
        List<PointF> graph;
        float unit, factor;
        bool grid;
        public Window()
        {
            InitializeComponent();
            SetUp();
        }

        private void SetUp()
        {
            unit = 10;
            graph = new List<PointF>();
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            origin.X = Canvas.Width / 2;
            origin.Y = Canvas.Height / 2;
        }
       
        private void DrawAxis()
        {
            Pen color = new Pen(Color.FromArgb(50, 255, 255, 255));
            factor = unit / 10;
            PointF up, down;
            bm.DrawLine(Pens.White, 0, bitmap.Height / 2, bitmap.Width - 1, bitmap.Height / 2);
            bm.DrawLine(Pens.White, bitmap.Width / 2, 0, bitmap.Width / 2, bitmap.Height - 1);
            for (float i = origin.X; i < bitmap.Width; i = i + unit) 
            {
                up = new PointF(i, origin.Y + factor);
                down = new PointF(i, origin.Y - factor);
                bm.DrawLine(Pens.White, up, down);
                if(grid)
                {
                    up = new PointF(i, 0);
                    down = new PointF(i, bitmap.Height - 1);
                    bm.DrawLine(color, up, down);
                }
            }
            for (float i = origin.Y; i < bitmap.Height; i = i + unit)
            {
                up = new PointF(origin.X + factor, i);
                down = new PointF(origin.X - factor, i);
                bm.DrawLine(Pens.White, up, down);
                if (grid)
                {
                    up = new PointF(0, i);
                    down = new PointF(bitmap.Width - 1, i);
                    bm.DrawLine(color, up, down);
                }
            }
            for (float i = origin.X; i >= 0; i = i - unit)
            {
                up = new PointF(i, origin.Y + factor);
                down = new PointF(i, origin.Y - factor);
                bm.DrawLine(Pens.White, up, down);
                if (grid)
                {
                    up = new PointF(i, 0);
                    down = new PointF(i, bitmap.Height - 1);
                    bm.DrawLine(color, up, down);
                }
            }
            for (float i = origin.Y; i >= 0; i = i - unit)
            {
                up = new PointF(origin.X + factor, i);
                down = new PointF(origin.X - factor, i);
                bm.DrawLine(Pens.White, up, down);
                if (grid)
                {
                    up = new PointF(0, i);
                    down = new PointF(bitmap.Width - 1, i);
                    bm.DrawLine(color, up, down);
                }
            }
        }
        
        private void CalculateGraph()
        {
            graph.Clear();
            for (float i = -bitmap.Width / unit; i < bitmap.Width / unit; i = i + 1 / unit) 
            {
                float xValue = i;
                float yValue = 0;
                string fun = "";
                for (int j = 0; j < FunctionText.Text.Length; j++) if (FunctionText.Text[j] != ' ') fun += FunctionText.Text[j];
                for (int j = 0; j < fun.Length; j++) 
                {
                    if (fun == "x") yValue = i;
                    if (j + 2 < fun.Length && fun[j] == 'x' && fun[j + 1] == '^') yValue = (float)Math.Pow(i, Convert.ToInt32(fun[j + 2]) - 48);
                    if (fun.Length > 3 && fun.Substring(0, 4) == "sinx") yValue = (float)Math.Sin(i);
                    if (fun.Length > 3 && fun.Substring(0, 4) == "cosx") yValue = (float)Math.Cos(i);
                    if (fun.Length > 3 && fun.Substring(0, 4) == "tanx") yValue = (float)Math.Tan(i);
                    if (fun.Length > 2 && fun.Substring(0, 3) == "lnx") yValue = (float)Math.Log(i);
                }
                PointF point = new PointF(xValue * unit + origin.X, -yValue * unit + origin.Y);
                graph.Add(point);
            }
            for (int i = 0; i < graph.Count - 1; i++) 
            {
                if (Math.Sqrt(Math.Pow(graph[i].X - graph[i + 1].X, 2) + Math.Pow(graph[i].Y - graph[i + 1].Y, 2)) < Canvas.Width / unit)
                {
                    bm.DrawLine(Pens.Red, graph[i], graph[i + 1]);
                }
                //if (graph[i + 1].X >= -bitmap.Width && graph[i + 1].X < 2 * bitmap.Width && graph[i + 1].Y >= -bitmap.Height && graph[i + 1].Y < 2 * bitmap.Height &&
                //    graph[i].X >= -bitmap.Width && graph[i].X < 2 * bitmap.Width && graph[i].Y >= -bitmap.Height && graph[i].Y < 2 * bitmap.Height)
                //    bm.DrawLine(Pens.Red, graph[i], graph[i + 1]);
                //bm.FillEllipse(Brushes.DarkRed, graph[i].X, graph[i].Y, 5, 5);
            }
        }

        private void GraphRec(string func, int index)
        {
            int number = 0;
            for (int i = 0; i < func.Length; i++) 
            {

            }
            if (func[index] >= '0' && func[index] <= '9') number = number * 10 + func[index] - 48;
        }

        private void Grid_Click(object sender, EventArgs e)
        {
            grid = !grid;
        }

        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Transparent);
            unit = UnitValue.Value;
            CalculateGraph();
            DrawAxis();
            Canvas.Image = bitmap;
        }
    }
}
