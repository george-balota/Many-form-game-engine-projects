using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Isaac
{
    public partial class Window : Form
    {
        Random random = new Random();
        int timer, radiusPointer, score;
        double anglePointer, pi = 3.14, anglePoint;
        double dangerZoneRight, dangerZoneLeft;
        Hexagon[] hexagons = new Hexagon[4];
        public Window()
        {
            InitializeComponent();
            SetThings();
            Time.Start();
        }

        private void Drawing(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            for (int i = 0; i < hexagons.Length; i++)
            {
                for (int j = 0; j < hexagons[i].hexagonPath.Length; j++)
                {
                    if (j != hexagons[i].indexHole)
                    {
                        if (j != hexagons[i].hexagonPath.Length - 1) canvas.DrawLine(Pens.White, hexagons[i].hexagonPath[j], hexagons[i].hexagonPath[j + 1]);
                        else canvas.DrawLine(Pens.White, hexagons[i].hexagonPath[j], hexagons[i].hexagonPath[0]);
                    }
                }
            }
        }

        private void Update(object sender, EventArgs e)
        {
            timer++;
            Canvas.Invalidate();
            if (!Input.KeyPressed(Keys.Enter)) 
            {
                MovePointer();
                ShowScore();
                MoveHexagons();
                HitCheck();
            }
        }

        private void MoveHexagons()
        {
            for (int i = 0; i < hexagons.Length; i++) 
            {
                hexagons[i].currentRadius--;
                hexagons[i].offSetAngle += hexagons[i].offSetAngleValue;
                if (hexagons[i].currentRadius < 18) hexagons[i].ResetRadius();
                hexagons[i].Recalculate();
            }
        }

        private void MovePointer()
        {
            if (Input.KeyPressed(Keys.Right)) anglePointer -= 0.1f;
            if (Input.KeyPressed(Keys.Left)) anglePointer += 0.1f;
            PointF pointer = new PointF(Center.Location.X + Center.Width / 2 - Pointer.Width / 2 + (radiusPointer * (float)Math.Sin(anglePointer)),
                                        Center.Location.Y + Center.Height / 2 - Pointer.Height / 2 + (radiusPointer * (float)Math.Cos(anglePointer)));
            Pointer.Location = new Point((int)pointer.X, (int)pointer.Y);
        }

        private void SetThings()
        {
            Center.Parent = Pointer.Parent = Score.Parent = Canvas;
            Center.BackColor = Pointer.BackColor = Score.BackColor = Color.Transparent;
            Center.Location = new Point(Canvas.Width / 2 - Center.Width / 2, Canvas.Height / 2 - Center.Height / 2);
            Pointer.Location = new Point(Center.Location.X + Center.Width / 2 - Pointer.Width / 2, Center.Location.Y - 25);
            radiusPointer = Center.Location.Y - Pointer.Location.Y + 20;
            Score.Location = new Point(Canvas.Width - 80, 0);
            anglePointer = pi;
            score = 0;

            for (int i = 0; i < hexagons.Length; i++) 
            {
                hexagons[i] = new Hexagon(random.Next(6), (4 + i) * 100, random.Next(1, 5) / 100d, Canvas.Width / 2);
                if (random.Next(2) == 1) hexagons[i].offSetAngleValue = -hexagons[i].offSetAngleValue;
            }
        }

        private void HitCheck()
        {
            for (int i = 0; i < hexagons.Length; i++)
            {
                if (hexagons[i].currentRadius <= 55 && hexagons[i].currentRadius >= 35)
                {
                    if (hexagons[i].indexHole != 5)
                    {
                        anglePoint = Math.Atan2(Center.Location.Y + Center.Width / 2 - Pointer.Location.Y - Pointer.Width / 2,
                                    Center.Location.X + Center.Width / 2 - Pointer.Location.X - Pointer.Width / 2) * 180 / Math.PI;
                        dangerZoneLeft = Math.Atan2(Center.Location.Y + Center.Width / 2 - hexagons[i].hexagonPath[hexagons[i].indexHole].Y,
                                      Center.Location.X + Center.Width / 2 - hexagons[i].hexagonPath[hexagons[i].indexHole].X) * 180 / Math.PI;
                        dangerZoneRight = Math.Atan2(Center.Location.Y + Center.Width / 2 - hexagons[i].hexagonPath[hexagons[i].indexHole + 1].Y,
                                      Center.Location.X + Center.Width / 2 - hexagons[i].hexagonPath[hexagons[i].indexHole + 1].X) * 180 / Math.PI;
                    }
                    else
                    {
                        anglePoint = Math.Atan2(Center.Location.Y + Center.Width / 2 - Pointer.Location.Y - Pointer.Width / 2,
                                    Center.Location.X + Center.Width / 2 - Pointer.Location.X - Pointer.Width / 2) * 180 / Math.PI;
                        dangerZoneLeft = Math.Atan2(Center.Location.Y + Center.Width / 2 - hexagons[i].hexagonPath[hexagons[i].indexHole].Y,
                                      Center.Location.X + Center.Width / 2 - hexagons[i].hexagonPath[hexagons[i].indexHole].X) * 180 / Math.PI;
                        dangerZoneRight = Math.Atan2(Center.Location.Y + Center.Width / 2 - hexagons[i].hexagonPath[0].Y,
                                      Center.Location.X + Center.Width / 2 - hexagons[i].hexagonPath[0].X) * 180 / Math.PI;
                    }
                    if ((dangerZoneLeft <= 0 && dangerZoneRight <= 0) || (dangerZoneLeft >= 0 && dangerZoneRight >= 0) && dangerZoneLeft < 120) 
                    {
                        if (!(dangerZoneLeft < anglePoint && dangerZoneRight > anglePoint))
                        {
                            SetThings();
                        }
                    }
                    else
                    {
                        if (dangerZoneLeft > 120)
                        {
                            if (anglePoint > 0)
                            {
                                if (!(dangerZoneLeft < anglePoint && dangerZoneRight < anglePoint))
                                {
                                    SetThings();
                                }
                            }
                            else
                            {
                                if (!(dangerZoneLeft > anglePoint && dangerZoneRight > anglePoint))
                                {
                                    SetThings();
                                }
                            }
                        }
                        else
                        {
                            if (dangerZoneLeft < 0 && dangerZoneRight > 0 && anglePoint > 0) 
                            {
                                if (!(dangerZoneLeft < anglePoint && dangerZoneRight > 0)) SetThings();
                            }
                            else if (dangerZoneLeft < 0 && dangerZoneRight > 0 && anglePoint < 0)
                            {
                                if (!(dangerZoneLeft < anglePoint && dangerZoneRight > 0)) SetThings();
                            }
                        }
                    }
                }
            }
        }

        private void ShowScore()
        {
            for (int i = 0; i < hexagons.Length; i++) if (hexagons[i].currentRadius == 20) score++;
            Score.Text = "Score: " + score;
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
