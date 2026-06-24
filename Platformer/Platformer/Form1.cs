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

namespace Platformer
{
    public partial class Form1 : Form
    {
        Bitmap bCanvas;
        Graphics gCanvas;
        Timer timer;
        Vector pos;
        Vector vel;
        int[,] nMap;
        int nScreenWidth;
        int nScreenHeight;
        int nCellSize;
        int nPlayerWidth;
        int nPlayerHeight;
        int nWorldWidth;
        int nWorldHeight;
        float fCamerax;
        float fCameray;
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
            CenterToScreen();
            nWorldWidth = 200;
            nWorldHeight = 100;
            nPlayerWidth = 2;
            nPlayerHeight = 4;
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            Bitmap map = new Bitmap("../../map.png");
            gCanvas = Graphics.FromImage(bCanvas);
            nCellSize = 20;
            pos = new Vector();
            vel = new Vector();
            timer = new Timer();
            nScreenWidth = bCanvas.Width / nCellSize;
            nScreenHeight = bCanvas.Height / nCellSize;
            nMap = new int[nWorldWidth + 1, nWorldHeight + 1];
            for (int x = 0; x < map.Width; x++)
            {
                for (int y = 0; y < map.Height; y++)
                {
                    if (map.GetPixel(x, y) == Color.FromArgb(255, 0, 0)) 
                    {
                        nMap[x, y] = 1;
                    }
                }
            }
            //for (int i = 0; i < nWorldWidth; i++)
            //{
            //    nMap[i, 0] = 1;
            //    nMap[i, nWorldHeight - 1] = 1;
            //}
            //for (int i = 0; i < nWorldHeight; i++)
            //{
            //    nMap[0, i] = 1;
            //    nMap[nWorldWidth - 1, i] = 1;
            //}
            //for (int i = 1; i < nWorldWidth - 1; i++)
            //{
            //    for (int j = 1; j < nWorldHeight - 1; j++)
            //    {
            //        if (rnd.Next(100) == 0) nMap[i, j] = 1;
            //    }
            //}
        }

        private void Update(object sender, EventArgs e)
        {
            timer.Reset();
            if (Input.KeyPressed(Keys.W)) vel.y = -600f;
            if (Input.KeyHeld(Keys.S)) vel.y += 60f;
            if (Input.KeyHeld(Keys.D)) vel.x += 50f;
            if (Input.KeyHeld(Keys.A)) vel.x -= 50f;

            vel.y += 20f;
            float potx = pos.x + vel.x * timer.fElapsedTime;
            float poty = pos.y + vel.y * timer.fElapsedTime;
            vel.x *= 0.9f;
            if (Math.Abs(vel.x) < 0.1f) vel.x = 0f;
            if (vel.y > 1000f) vel.y = 1000f;
            float af = 0.96f;

            if (potx < 0f)
            {
                potx = 0f;
                vel.x = 0f;
            }
            if (poty < 0f)
            {
                poty = 0f;
                vel.y = 0;
            }
            if (potx >= (nWorldWidth - nPlayerWidth) * nCellSize) 
            {
                potx = (nWorldWidth - nPlayerWidth) * nCellSize;
                vel.x = 0f;
            }
            if (poty >= (nWorldHeight - nPlayerHeight) * nCellSize)
            {
                poty = (nWorldHeight - nPlayerHeight) * nCellSize;
                vel.y = 0f;
            }

            for (int i = 1; i <= nPlayerWidth; i++)
            {
                for (int j = 1; j <= nPlayerHeight; j++)
                {
                    if (i == 1)
                    {
                        if (nMap[(int)(potx / nCellSize + i - 1), (int)(pos.y / nCellSize) + j - 1] != 0 ||
                            nMap[(int)(potx / nCellSize + i - 1), (int)(pos.y / nCellSize + af + j - 1)] != 0)
                        {
                            potx = (int)(potx / nCellSize + 1) * nCellSize;
                            vel.x = 0f;
                        }
                    }
                    if (i == nPlayerWidth)
                    {
                        if (nMap[(int)(potx / nCellSize + i), (int)(pos.y / nCellSize) + j - 1] != 0 ||
                            nMap[(int)(potx / nCellSize + i), (int)(pos.y / nCellSize + af) + j - 1] != 0)
                        {
                            potx = (int)(potx / nCellSize) * nCellSize;
                            vel.x = 0f;
                        }
                    }
                    if (j == 1)
                    {
                        if (nMap[(int)(potx / nCellSize + i - 1), (int)(poty / nCellSize) + j - 1] != 0 ||
                            nMap[(int)(potx / nCellSize + af + i - 1), (int)(poty / nCellSize) + j - 1] != 0)
                        {
                            poty = (int)(poty / nCellSize + 1) * nCellSize;
                            vel.y = 0f;
                        }
                    }
                    if (j == nPlayerHeight)
                    {
                        if (nMap[(int)(potx / nCellSize + i - 1), (int)(poty / nCellSize + j)] != 0 ||
                            nMap[(int)(potx / nCellSize + af + i - 1), (int)(poty / nCellSize + j)] != 0)
                        {
                            poty = (int)(poty / nCellSize) * nCellSize;
                            vel.y = 0f;
                        }
                    }
                }
            }
            pos.x = potx;
            pos.y = poty;

            fCamerax = pos.x - (nScreenWidth * 0.5f - nPlayerWidth * 0.5f) * nCellSize;
            fCameray = pos.y - (nScreenHeight * 0.5f - nPlayerHeight * 0.5f) * nCellSize;

            if (fCamerax < 0f) fCamerax = 0f;
            if (fCameray < 0f) fCameray = 0f;
            if (fCamerax >= (nWorldWidth - nScreenWidth) * nCellSize) fCamerax = (nWorldWidth - nScreenWidth) * nCellSize;
            if (fCameray >= (nWorldHeight - nScreenHeight) * nCellSize) fCameray = (nWorldHeight - nScreenHeight) * nCellSize;

            Vector player = (pos - new Vector(fCamerax , fCameray)) + new Vector(nPlayerWidth * 0.5f * nCellSize, nPlayerHeight * 0.5f * nCellSize);
            Vector mouse = new Vector(PointToClient(MousePosition));
            Vector pointat = (mouse - player).Normalize();
            if(Input.KeyPressed(Keys.Space))
            {
                Vector shot = pos * (1f / nCellSize) + pointat + new Vector(nPlayerWidth * 0.5f, nPlayerHeight * 0.5f);
                Debug.WriteLine(shot.Info());
                while(true)
                {
                    shot = shot + pointat * 0.001f;
                    if (!new Vector(shot.x, shot.y).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                    {
                        if (nMap[(int)(shot.x), (int)(shot.y)] != 0)
                        {
                            nMap[(int)(shot.x), (int)(shot.y)] = 0;
                            if (!new Vector(shot.x, shot.y + 1).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x), (int)(shot.y) + 1] = 0;
                            if (!new Vector(shot.x, shot.y - 1).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x), (int)(shot.y) - 1] = 0;
                            if (!new Vector(shot.x + 1, shot.y).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x) + 1, (int)(shot.y)] = 0;
                            if (!new Vector(shot.x - 1, shot.y).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x) - 1, (int)(shot.y)] = 0;

                            if(!new Vector(shot.x, shot.y + 2).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x), (int)(shot.y) + 2] = 0;
                            if (!new Vector(shot.x, shot.y - 2).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x), (int)(shot.y) - 2] = 0;
                            if (!new Vector(shot.x + 2, shot.y).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x) + 2, (int)(shot.y)] = 0;
                            if (!new Vector(shot.x - 2, shot.y).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x) - 2, (int)(shot.y)] = 0;

                            if(!new Vector(shot.x + 1, shot.y + 1).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x + 1), (int)(shot.y) + 1] = 0;
                            if (!new Vector(shot.x - 1, shot.y - 1).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x) - 1, (int)(shot.y) - 1] = 0;
                            if (!new Vector(shot.x + 1, shot.y - 1).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x) + 1, (int)(shot.y) - 1] = 0;
                            if (!new Vector(shot.x - 1, shot.y + 1).OutsideBounds(0, 0, nWorldWidth - 1, nWorldHeight - 1))
                                nMap[(int)(shot.x) - 1, (int)(shot.y) + 1] = 0;
                            break;
                        }
                    }
                    else break;
                }
            }
            gCanvas.Clear(Color.Black);
            for (int i = 0; i < nScreenWidth + 1; i++)
            {
                for (int j = 0; j < nScreenHeight + 1; j++)
                {
                    float offx = (i + fCamerax / nCellSize) - (int)(i + fCamerax / nCellSize);
                    float offy = (j + fCameray / nCellSize) - (int)(j + fCameray / nCellSize);
                    if (nMap[(int)(i + fCamerax / nCellSize), (int)(j + fCameray / nCellSize)] == 1)
                        gCanvas.FillRectangle(Brushes.Gray, (i - offx) * nCellSize, (j - offy) * nCellSize, nCellSize, nCellSize);
                }
            }
            gCanvas.FillRectangle(Brushes.Red, pos.x - fCamerax, pos.y - fCameray, nCellSize * nPlayerWidth, nCellSize * nPlayerHeight);
            gCanvas.DrawLine(Pens.Blue, player.AsPoint(), mouse.AsPoint());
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
