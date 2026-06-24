using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy
{
    public partial class Window : Form
    {
        Bitmap back, bitmap;
        Graphics bm;
        Bird bird;
        List<Pipe> pipes;
        int timer, diftimer, dificullty, score, fixedBack;
        public static bool FlashyThings = true;
        public Window()
        {
            InitializeComponent();
            SetThings();
            Time.Start();
        }
        private void SetThings()
        {
            timer = score = 0;
            Score.Parent = Canvas;
            Score.BackColor = Color.Transparent;
            dificullty = 120;
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            back = new Bitmap(Properties.Resources.FlappyBack, new Size(bitmap.Width, bitmap.Height));
            bm = Graphics.FromImage(bitmap);
            bird = new Bird();
            pipes = new List<Pipe>();
            pipes.Add(new Pipe(bitmap.Width, bitmap.Height));
        }
        private void Update(object sender, EventArgs e)
        {
            timer++;
            diftimer++;
            bm.Clear(Color.Black);
            if (FlashyThings)
            {
                if (!bird.isDead)
                {
                    bm.DrawImage(back, -timer % (back.Width - 30), 0);
                    bm.DrawImage(back, -timer % (back.Width - 30) + back.Width - 30, 0);
                    fixedBack = -timer % back.Width;
                }
                else
                {
                    bm.DrawImage(back, fixedBack, 0);
                    bm.DrawImage(back, fixedBack + back.Width - 30, 0);
                }
            }
            Pipes();
            Bird();
            CheckCollision();
            if (bird.isDead && Input.KeyPressed(Keys.R)) SetThings();
            Canvas.Image = bitmap;
        }
        private void Pipes()
        {
            bool delete = false;
            foreach (Pipe pipe in pipes)
            {
                bitmap = pipe.DrawPipe(bitmap);
                if (bird.isDead == false) pipe.MovePipe();
                if (pipe.X + pipe.width < 0) delete = true;
            }
            if (delete) pipes.RemoveAt(0);
            if (diftimer % dificullty == 0)
            {
                pipes.Add(new Pipe(bitmap.Width, bitmap.Height));
                if (dificullty > 50)
                {
                    diftimer = 0;
                    dificullty--;
                }
            }
        }
        private void Bird()
        {
            bitmap = bird.DrawBird(bitmap);
            bird.ApplyGravity();
            bird.Jump();
        }
        private void CheckCollision()
        {
            if (FlashyThings) bird.size = 30;
            foreach (Pipe pipe in pipes)
            {
                if (pipe.X + pipe.width == bird.X) score++;
                if ((bird.X < pipe.X + pipe.width && bird.X + bird.size > pipe.X + pipe.width 
                    || bird.X + bird.size > pipe.X && bird.X < pipe.X || bird.X > pipe.X && bird.X + bird.size < pipe.X + pipe.width)
                    && (bird.Y < pipe.height || bird.Y + bird.size > pipe.height + pipe.gapUpDown)) bird.Die();
            }
            bird.size = 40;
            Score.Location = new Point(Canvas.Width - Score.Width, Score.Location.Y);
            Score.Text = score + "";
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }
        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }
    }
}
