using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Escape
{
    public partial class Window : Form
    {
        Bitmap bitmap;
        Graphics gr;
        PointF p, g;
        float ps, gs, r, ang, s;
        bool buttonIsDown;
        float tx, ty;
        bool endGame;
        int timer;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            End.Visible = false;
            ang = 0;
            endGame = false;
            tx = Canvas.Width / 2;
            ty = Canvas.Height / 2;
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            gr = Graphics.FromImage(bitmap);
            r = 200;
            s = 10;
            ps = 4;
            p = new PointF(0, 0);
            g = new PointF((float)(r * Math.Sin(ang)), (float)(r * Math.Cos(ang)));
            for (float i = 0; i < 1; i += 0.001f) 
            {
                PointF tempG = new PointF((float)(r * Math.Sin(ang + i)), (float)(r * Math.Cos(ang + i)));
                var dist = Math.Sqrt(Math.Pow(g.X - tempG.X, 2)+ Math.Pow(g.Y - tempG.Y, 2));
                if (dist >= ps * 4)
                {
                    gs = i;
                    break;
                }
            }
            Time.Start();
        }

        private void Update(object sender, EventArgs e)
        {
            gr.Clear(Color.Transparent);
            ShowStuff();
            if (endGame == false)
            {
                DoStuff();
                WinLose();
            }
            else
            {
                timer++;
                if (timer >= 100) 
                {
                    timer = 0;
                    Start();
                }
            }
            Canvas.Image = bitmap;
        }

        private void WinLose()
        {
            var distanceExit = Math.Sqrt(Math.Pow(p.X, 2) + Math.Pow(p.Y, 2));
            var distanceGoblin = Math.Sqrt(Math.Pow(p.X - g.X, 2) + Math.Pow(p.Y - g.Y, 2));
            End.Text = distanceGoblin + "";
            if (distanceGoblin <= s) 
            {
                endGame = true;
                End.Text = "You Lost!";
                End.ForeColor = Color.Red;
                End.Location = new Point(Canvas.Width / 2 - End.Width / 2, Canvas.Height / 2 - End.Height / 2);
                End.Visible = true;
            }
            if (distanceExit >= r) 
            {
                endGame = true;
                End.Text = "You Won!";
                End.ForeColor = Color.Green;
                End.Location = new Point(Canvas.Width / 2 - End.Width / 2, Canvas.Height / 2 - End.Height / 2);
                End.Visible = true;
            }
        }

        private void DoStuff()
        {
            var angle = Math.Atan2(p.Y, p.X);
            PointF idealG = new PointF((float)(r * Math.Cos(angle)), (float)(r * Math.Sin(angle)));

            g.X = (float)(r * Math.Cos(ang));
            g.Y = (float)(r * Math.Sin(ang));
            
            var dot = g.X * idealG.X + g.Y * idealG.Y;
            var det = g.X * idealG.Y - g.Y * idealG.X;
            var a1 = Math.Atan2(det, dot);

            if (a1 < 0)
            {
                if (Math.Abs(a1) < gs) ang -= (float)Math.Abs(a1);
                else ang -= gs;
            }
            if (a1 > 0)
            {
                if (Math.Abs(a1) < gs) ang += (float)Math.Abs(a1);
                else ang += gs;
            }

            Canvas.MouseDown += Clicked;
            Canvas.MouseUp += Released;
            if (buttonIsDown)
            {
                Point mouse = PointToClient(MousePosition);
                double distX = Math.Abs(p.X - (mouse.X - tx));
                double distY = Math.Abs(p.Y - (mouse.Y - ty));
                double dist = Math.Sqrt(Math.Pow(distX, 2) + Math.Pow(distY, 2));
                double time = dist / ps;
                if (time >= 1)
                {
                    if (p.X < mouse.X - tx) p.X += (float)(distX / time);
                    else p.X -= (float)(distX / time);
                    if (p.Y < mouse.Y - ty) p.Y += (float)(distY / time);
                    else p.Y -= (float)(distY / time);
                }
            }
        }

        private void Released(object sender, MouseEventArgs e)
        {
            buttonIsDown = false;
        }

        private void Clicked(object sender, MouseEventArgs e)
        {
            buttonIsDown = true;
        }

        private void ShowStuff()
        {
            gr.DrawEllipse(Pens.White, -r + tx, -r + ty, 2 * r, 2 * r);
            gr.FillEllipse(Brushes.White, p.X - s / 2 + tx, p.Y - s / 2 + ty, s, s);
            gr.FillEllipse(Brushes.Red, g.X - s / 2 + tx, g.Y - s / 2 + ty, s, s);
        }

        private PointF Translate(float x, float y, PointF p)
        {
            PointF temp = new PointF(p.X + x, p.Y + y);
            return temp;
        }
    }
}
