using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pong
{
    public partial class Window : Form
    {
        Random random = new Random();
        int[] balDirection = new int[] { -1, 1};
        bool isSet;
        int gapEdge = 20, timer, speedPalet = 5, speedBallX = 5, speedBallY, scoreRight, scoreLeft, sizeBall = 15, ballPosX, ballPosY;
        int hitPosX, hitPosY, tracker, hit2PosX, hit2PosY;
        int currentPosX, currentPosY;
        public Window()
        {
            InitializeComponent();
            Time.Tick += Update;
            Time.Start();
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            canvas.FillEllipse(Brushes.White, ballPosX - sizeBall / 2, ballPosY - sizeBall / 2, sizeBall, sizeBall);
            //canvas.DrawLine(Pens.Red, new Point(currentPosX, currentPosY), new Point(hitPosX, hitPosY));
            //canvas.DrawLine(Pens.Red, new Point(hitPosX, hitPosY), new Point(hit2PosX, hit2PosY));
        }

        private void Update(object sender, EventArgs e)
        {
            timer++;
            if (timer % 200 == 0) { if (speedBallX > 0) speedBallX += 1; else speedBallX -= 1; ResetTracker(); }
            Canvas.Invalidate();
            SetThings();
            Controller();
            HitEdge();
            ShowScore();
            BallInteractions();
            PlayAI();
        }

        private void CurrentPosition()
        {
            currentPosX = ballPosX;
            currentPosY = ballPosY;
        }

        private void ResetTracker()
        {
            hitPosX = currentPosX;
            hitPosY = currentPosY;
        }

        private void PlayAI()
        {
            CurrentPosition();
            tracker = 0;
            while (hitPosX <= Canvas.Width && hitPosX >= 0 && hitPosY >= 0 && hitPosY <= Canvas.Height)
            {
                tracker++;
                hitPosX = currentPosX + speedBallX * tracker;
                hitPosY = currentPosY + speedBallY * tracker;
            }
            hit2PosX = hitPosX + speedBallX;
            hit2PosY = hitPosY - speedBallY;
            tracker = 0;
            while (hit2PosX <= Canvas.Width && hit2PosX >= 0 && hit2PosY >= 0 && hit2PosY <= Canvas.Height)
            {
                tracker++;
                hit2PosX = hitPosX + speedBallX * tracker;
                hit2PosY = hitPosY - speedBallY * tracker;
            }
            if (hit2PosX > Canvas.Width) 
            {
                if (RightPalet.Location.Y + RightPalet.Height / 2 < hit2PosY) RightPalet.Location = new Point(RightPalet.Location.X, RightPalet.Location.Y + speedPalet);
                if (RightPalet.Location.Y + RightPalet.Height / 2 > hit2PosY) RightPalet.Location = new Point(RightPalet.Location.X, RightPalet.Location.Y - speedPalet);
            }
            if (hit2PosX < 0)
            {
                if (LeftPalet.Location.Y + LeftPalet.Height / 2 < hit2PosY) LeftPalet.Location = new Point(LeftPalet.Location.X, LeftPalet.Location.Y + speedPalet);
                if (LeftPalet.Location.Y + LeftPalet.Height / 2 > hit2PosY) LeftPalet.Location = new Point(LeftPalet.Location.X, LeftPalet.Location.Y - speedPalet);
            }
        }

        private void SetThings()
        {
            if (isSet == false) 
            {
                LeftPalet.Location = new Point(gapEdge, Canvas.Height / 2 - LeftPalet.Height / 2);
                RightPalet.Location = new Point(Canvas.Width - gapEdge - RightPalet.Width, Canvas.Height / 2 - RightPalet.Height / 2);
                MidText.Location = new Point(Canvas.Width / 2 - MidText.Width / 2, gapEdge);
                ScoreRight.Location = new Point(Canvas.Width / 2 - ScoreRight.Width / 2 + 2 * gapEdge, gapEdge);
                ScoreLeft.Location = new Point(Canvas.Width / 2 - ScoreLeft.Width / 2 - 2 * gapEdge, gapEdge);
                ResetBall();
                isSet = true;
            }
        }

        private void ResetBall()
        {
            ballPosX = Canvas.Width / 2;
            ballPosY = Canvas.Height / 2;
            speedBallY = random.Next(5) + 1;
            speedBallY *= balDirection[random.Next(2)];
            speedBallX /= 2;
            ResetTracker();
        }

        private void Controller()
        {
            if (Input.KeyPressed(Keys.W)) LeftPalet.Location = new Point(LeftPalet.Location.X, LeftPalet.Location.Y - speedPalet);
            if (Input.KeyPressed(Keys.S)) LeftPalet.Location = new Point(LeftPalet.Location.X, LeftPalet.Location.Y + speedPalet);
            if (Input.KeyPressed(Keys.Up)) RightPalet.Location = new Point(RightPalet.Location.X, RightPalet.Location.Y - speedPalet);
            if (Input.KeyPressed(Keys.Down)) RightPalet.Location = new Point(RightPalet.Location.X, RightPalet.Location.Y + speedPalet);
        }

        private void HitEdge()
        {
            if (RightPalet.Location.Y < 0) RightPalet.Location = new Point(RightPalet.Location.X, 0);
            if (RightPalet.Location.Y + RightPalet.Height > Canvas.Height) RightPalet.Location = new Point(RightPalet.Location.X, Canvas.Height - RightPalet.Height);
            if (LeftPalet.Location.Y < 0) LeftPalet.Location = new Point(LeftPalet.Location.X, 0);
            if (LeftPalet.Location.Y + LeftPalet.Height > Canvas.Height) LeftPalet.Location = new Point(LeftPalet.Location.X, Canvas.Height - LeftPalet.Height);
        }

        private void ShowScore()
        {
            ScoreRight.Parent = ScoreLeft.Parent = MidText.Parent = Canvas;
            ScoreRight.BackColor = ScoreLeft.BackColor = MidText.BackColor = Color.Transparent;
            ScoreRight.Text = scoreRight.ToString();
            ScoreLeft.Text = scoreLeft.ToString();
            if (scoreRight >= 10 || scoreLeft >= 10) Reset();
        }

        private void BallInteractions()
        {
            ballPosX += speedBallX;
            ballPosY += speedBallY;
            if (ballPosX + sizeBall > Canvas.Width)
            {
                scoreLeft++;
                speedBallX *= -1;
                ResetBall();
            }
            if (ballPosX < 0)
            {
                scoreRight++;
                speedBallX *= -1;
                ResetBall();
            }
            if (ballPosY <= 0) { ResetTracker(); speedBallY *= -1; }
            if (ballPosY + sizeBall >= Canvas.Height && ballPosY < Canvas.Height) { ResetTracker(); speedBallY *= -1; }
            if (ballPosX + sizeBall >= RightPalet.Location.X && ballPosY + sizeBall / 2 <= RightPalet.Location.Y + RightPalet.Height
                && ballPosY + sizeBall / 2 >= RightPalet.Location.Y && ballPosX < RightPalet.Location.X)  
            {
                if (speedBallY > 0) speedBallY = random.Next(5) + 1;
                else { speedBallY = random.Next(4) + 1; speedBallY *= -1; }
                ballPosX = RightPalet.Location.X - sizeBall - 1;
                speedBallX *= -1;
                ResetTracker();
            }
            if (ballPosX <= LeftPalet.Location.X + LeftPalet.Width + 10 && ballPosY + sizeBall / 2 <= LeftPalet.Location.Y + LeftPalet.Height
                && ballPosY + sizeBall / 2 >= LeftPalet.Location.Y && ballPosX + sizeBall > LeftPalet.Location.X + LeftPalet.Width)  
            {
                if (speedBallY > 0) speedBallY = random.Next(5) + 1;
                else { speedBallY = random.Next(4) + 1; speedBallY *= -1; }
                speedBallX *= -1;
                ballPosX = LeftPalet.Right + sizeBall + 1;
                ResetTracker();
            }
        }

        private void Reset()
        {
            isSet = false;
            scoreLeft = scoreRight = 0;
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }
    }
}
