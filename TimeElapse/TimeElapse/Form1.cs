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

namespace TimeElapse
{
    public partial class Form1 : Form
    {
        Random r = new Random();
        Bitmap bCanvas;
        Graphics g;
        Timer timer;
        BouncyBoi boi;
        int ScreenWidth;
        int ScreenHeight;
        int nCellSize = 50;
        public Form1()
        {
            InitializeComponent();
            CenterToScreen();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            ScreenWidth = bCanvas.Width;
            ScreenHeight = bCanvas.Height;
            g = Graphics.FromImage(bCanvas);
            boi = new BouncyBoi(100, 100);
            timer = new Timer();
            Task.Run(() => UpdateFrame2());
        }

        private void UpdateFrame2()
        {
            while (true)
            {
                timer.Reset();
                float fElapsedTime = timer.fElapsedTime;
                Debug.WriteLine(1f / fElapsedTime);
                if (Input.KeyHeld(Keys.Right)) boi.vx += 40f;
                if (Input.KeyHeld(Keys.Left)) boi.vx += -40f;
                if (Input.KeyPressed(Keys.Up) && boi.jumps != 0)
                {
                    boi.vy = -800f;
                    boi.jumps--;
                }
                boi.vy += 10f;
                boi.py += boi.vy * fElapsedTime;
                boi.px += boi.vx * fElapsedTime;
                boi.vx *= boi.friction;
                if (Math.Abs(boi.vx) < 0.1f) boi.vx = 0f;
                if (boi.px < boi.radius)
                {
                    boi.px = boi.radius;
                    boi.vx = 0f;
                }
                if (boi.py < boi.radius)
                {
                    boi.py = boi.radius;
                    boi.vy = 0f;
                }
                if (boi.px >= bCanvas.Width - boi.radius - 1)
                {
                    boi.px = bCanvas.Width - boi.radius - 1;
                    boi.vx = 0f;
                }
                if (boi.py >= bCanvas.Height - boi.radius - 1)
                {
                    boi.py = bCanvas.Height - boi.radius - 1;
                    boi.vy = 0f;
                    boi.jumps = 2;
                }
                g.Clear(Color.Black);
                //for (int i = 0; i < ScreenWidth / nCellSize; i++)
                //{
                //    for (int j = 0; j < ScreenHeight / nCellSize; j++)
                //    {
                //        SolidBrush c = new SolidBrush(Color.FromArgb(r.Next(256), r.Next(256), r.Next(256)));
                //        g.FillRectangle(c, i * nCellSize, j * nCellSize, nCellSize, nCellSize);
                //        c.Dispose();
                //    }
                //}
                g.FillRectangle(Brushes.White, 0, 0, 100, 100);
                //bCanvas = boi.Render(bCanvas);
                g.DrawString(1f / fElapsedTime + "\n" + boi.vx + " " + boi.vy, new Font("Times New Roman", 12f), Brushes.White, 0, 0);
                Canvas.Image = bCanvas;
            }
        }

        public void GameLoop()
        {
            while (Created)
            {
                timer.Reset();
                UpdateFrame(timer.fElapsedTime);
                Application.DoEvents();
            }
        }

        private void UpdateFrame(float fElapsedTime)
        {
            Debug.WriteLine(1f / fElapsedTime);
            if (Input.KeyHeld(Keys.Right)) boi.vx += 40f;
            if (Input.KeyHeld(Keys.Left)) boi.vx += -40f;
            if (Input.KeyPressed(Keys.Up) && boi.jumps != 0)
            {
                boi.vy = -800f;
                boi.jumps--;
            }
            boi.vy += 10f;
            boi.py += boi.vy * fElapsedTime;
            boi.px += boi.vx * fElapsedTime;
            boi.vx *= boi.friction;
            if (Math.Abs(boi.vx) < 0.1f) boi.vx = 0f;
            if (boi.px < boi.radius)
            {
                boi.px = boi.radius;
                boi.vx = 0f;
            }
            if (boi.py < boi.radius)
            {
                boi.py = boi.radius;
                boi.vy = 0f;
            }
            if (boi.px >= bCanvas.Width - boi.radius - 1)
            {
                boi.px = bCanvas.Width - boi.radius - 1;
                boi.vx = 0f;
            }
            if (boi.py >= bCanvas.Height - boi.radius - 1)
            {
                boi.py = bCanvas.Height - boi.radius - 1;
                boi.vy = 0f;
                boi.jumps = 2;
            }
            g.Clear(Color.Black);
            //for (int i = 0; i < ScreenWidth / nCellSize; i++)
            //{
            //    for (int j = 0; j < ScreenHeight / nCellSize; j++)
            //    {
            //        SolidBrush c = new SolidBrush(Color.FromArgb(r.Next(256), r.Next(256), r.Next(256)));
            //        g.FillRectangle(c, i * nCellSize, j * nCellSize, nCellSize, nCellSize);
            //        c.Dispose();
            //    }
            //}
            bCanvas = boi.Render(bCanvas);
            g.DrawString(1f / fElapsedTime + "\n" + boi.vx + " " + boi.vy, new Font("Times New Roman", 12f), Brushes.White, 0, 0);
            Canvas.Image = bCanvas;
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
