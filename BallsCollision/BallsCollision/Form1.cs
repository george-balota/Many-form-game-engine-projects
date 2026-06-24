using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BallsCollision
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Graphics bm;
        List<Edge> edges;
        List<Ball> balls;
        int numOfBalls, indexBallPicked = -1, indexBallCrossbowed = -1;
        float epocks = 5.0f;
        Point indexEdgePicked = new Point(-1, 0);
        PointF mouse, prevMouse;
        bool picked, crossbowed, newBallBowed;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            numOfBalls = 100;
            balls = new List<Ball>();
            for (int i = 0; i < numOfBalls; i++)
            {
                int x = random.Next(bitmap.Width);
                int y = random.Next(bitmap.Height);
                Ball newB = new Ball(x, y);
                newB.SetEpock(epocks);
                balls.Add(newB);
            }
            Canvas.MouseDown += Pressed;
            Canvas.MouseUp += Released;

            edges = new List<Edge>();
            edges.Add(new Edge(10, 10, 200, bitmap.Height / 2));
            edges.Add(new Edge(bitmap.Width - 10, 10, bitmap.Width - 200, bitmap.Height / 2));
            edges.Add(new Edge(bitmap.Width / 3, 2 * bitmap.Height / 3, 100, bitmap.Height - 100));
            edges.Add(new Edge(bitmap.Width / 2, bitmap.Height / 2, bitmap.Width - 150, bitmap.Height - 50));
        }

        private void Update(object sender, EventArgs e)
        {
            mouse = PointToClient(MousePosition);
            bm.Clear(Color.Transparent);
            BallStuff();
            EdgeStuff();
            Canvas.Image = bitmap;
        }

        private void EdgeStuff()
        {
            for (int i = 0; i < edges.Count; i++)
            {
                bitmap = edges[i].Show(bitmap);
                if (indexEdgePicked.X == i && 
                    mouse.X >= 0 && mouse.X < bitmap.Width &&
                    mouse.Y >= 0 && mouse.Y < bitmap.Height) edges[i].Picked(mouse, indexEdgePicked.Y);
            }
        }

        private void BallStuff()
        {
            for (int i = 0; i < balls.Count; i++)
            {
                bitmap = balls[i].Show(bitmap);
                for (int t = 0; t < epocks; t++)
                {
                    balls[i].Update(bitmap);
                    balls = balls[i].Collision(balls);
                    balls[i].Collision(edges);
                    if (indexBallPicked == i) balls[i].Picked(mouse);
                }
            }
            if (crossbowed) bm.DrawLine(Pens.Blue, prevMouse, mouse);
        }

        private void Pressed(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !picked)
            {
                picked = true;
                foreach (Ball ball in balls) if (ball.ThisBall(mouse)) indexBallPicked = balls.IndexOf(ball);
                foreach (Edge edge in edges)
                    if (edge.ThisEdge(mouse) != 0)
                    {
                        indexEdgePicked.X = edges.IndexOf(edge);
                        indexEdgePicked.Y = edge.ThisEdge(mouse);
                    }
            }
            if(e.Button == MouseButtons.Right && !crossbowed)
            {
                prevMouse = mouse;
                crossbowed = true;
                foreach (Ball ball in balls) if (ball.ThisBall(mouse)) indexBallCrossbowed = balls.IndexOf(ball);
                if (indexBallCrossbowed == -1) newBallBowed = true;
            }
        }

        private void Released(object sender, MouseEventArgs e)
        {
            if (indexBallCrossbowed != -1 && crossbowed)
            {
                balls[indexBallCrossbowed].ApplyForce(prevMouse.X - mouse.X, prevMouse.Y - mouse.Y);
                indexBallCrossbowed = -1;
            }
            if(newBallBowed)
            {
                Ball newBall = new Ball(prevMouse.X, prevMouse.Y);
                newBall.SetEpock(epocks);
                newBall.ApplyForce(prevMouse.X - mouse.X, prevMouse.Y - mouse.Y);
                balls.Add(newBall);
            }
            indexEdgePicked = new Point(-1, 0);
            indexBallPicked = -1;
            picked = false;
            crossbowed = false;
            newBallBowed = false;
        }
    }
}
