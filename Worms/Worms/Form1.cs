using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Worms
{
    public partial class Form1 : Form
    {
        Random r = new Random();
        Bitmap bCanvas;
        Graphics g;
        int nScreenWidth, nScreenHeight, nCellSize = 5;
        int nWorldWidth, nWorldHeight;
        int nScaleWidth = 4, nScaleHeight = 3;
        int nCameraX, nCameraY, nCameraSpeed;
        int nBorderHoverSize = 25;
        int[,] nMap;
        int[] nMapHeights;
        bool bFullMapView;
        Timer t = new Timer();
        List<PhysicObj> obj = new List<PhysicObj>();
        public Form1()
        {
            InitializeComponent();
            CenterToScreen();
            nCameraSpeed = 25 / nCellSize;
            nScreenWidth = Canvas.Width / nCellSize;
            nScreenHeight = Canvas.Height / nCellSize;
            nWorldWidth = nScaleWidth * nScreenWidth;
            nWorldHeight = nScaleHeight * nScreenHeight;
            nMap = new int[nWorldWidth, nWorldHeight];
            nMapHeights = new int[nWorldWidth];
            bCanvas = new Bitmap(nScreenWidth * nCellSize, nScreenHeight * nCellSize);
            g = Graphics.FromImage(bCanvas);

            float[] rnd = new float[nWorldWidth];
            for (int i = 0; i < nWorldWidth; i++)
            {
                if (i == 0) rnd[i] = 0.5f;
                else rnd[i] = (float)r.NextDouble();
            }
            rnd = Noise.GenerateNoise(rnd);
            for (int i = 0; i < nWorldWidth; i++)
            {
                nMapHeights[i] = (int)(rnd[i] * nWorldHeight);
                for (int j = nMapHeights[i]; j < nWorldHeight; j++)
                {
                    nMap[i, j] = 1;
                }
            }
        }
        private void CameraControl()
        {
            //Point mouse = PointToClient(MousePosition);
            //if (mouse.X < nBorderHoverSize && mouse.X >= 0 && mouse.Y >= 0) nCameraX -= nCameraSpeed;
            //if (mouse.X > Canvas.Width - nBorderHoverSize && mouse.X < Canvas.Width && mouse.Y >= 0) nCameraX += nCameraSpeed;
            //if (mouse.Y < nBorderHoverSize && mouse.Y >= 0) nCameraY -= nCameraSpeed;
            //if (mouse.Y > Canvas.Height - nBorderHoverSize && mouse.Y < Canvas.Height) nCameraY += nCameraSpeed;
            if (Input.KeyPressed(Keys.Right)) nCameraX += nCameraSpeed;
            if (Input.KeyPressed(Keys.Left)) nCameraX -= nCameraSpeed;
            if (Input.KeyPressed(Keys.Up)) nCameraY -= nCameraSpeed;
            if (Input.KeyPressed(Keys.Down)) nCameraY += nCameraSpeed;
            if (nCameraX < 0) nCameraX = 0;
            if (nCameraX >= nWorldWidth - nScreenWidth) nCameraX = nWorldWidth - nScreenWidth;
            if (nCameraY < 0) nCameraY = 0;
            if (nCameraY >= nWorldHeight - nScreenHeight) nCameraY = nWorldHeight - nScreenHeight;
        }
        private void DrawTerrain()
        {
            if (Input.KeyPressed(Keys.Tab))
            {
                for (int x = 0; x < nScreenWidth; x++)
                {
                    int m = nMapHeights[x * nScaleWidth] / nScaleHeight;
                    g.FillRectangle(Brushes.Green, x * nCellSize, m * nCellSize, nCellSize, (nScreenHeight - m) * nCellSize);
                }
                bFullMapView = true;
            }
            else
            {
                for (int x = 0; x < nScreenWidth; x++)
                {
                    int m = nMapHeights[x + nCameraX] - nCameraY;
                    if (m < nScreenHeight)
                        g.FillRectangle(Brushes.Green, x * nCellSize, m * nCellSize, nCellSize, (nWorldHeight - m) * nCellSize);
                }
                bFullMapView = false;
            }
        }
        private void Update(object sender, EventArgs e)
        {
            t.Reset();
            
            g.Clear(Color.Cyan);
            CameraControl();
            DrawTerrain();
            if (Input.KeyPressed(Keys.Q))
            {
                Point mouse = PointToClient(MousePosition);
                Dummy d = bFullMapView ? new Dummy((mouse.X * nScaleWidth) / nCellSize, (mouse.Y * nScaleHeight) / nCellSize) :
                                         new Dummy(mouse.X + nCameraX * nCellSize , mouse.Y + nCameraY * nCellSize);
                obj.Add(d);
            }
            foreach (var o in obj)
            {
                //p->px-(p->px / (float)nMapWidth) * (float)ScreenWidth()
                float px = o.posX - (o.posX / nWorldWidth * nScreenWidth);
                float py = o.posY - (o.posY / nWorldHeight * nScreenHeight);
                if (bFullMapView) bCanvas = o.Draw(bCanvas, px, py, nCellSize, true);
                else bCanvas = o.Draw(bCanvas, nCameraX, nCameraY, nCellSize);
                //o.Update();
                o.accY += 0.5f / nCellSize;
                o.velX += o.accX;
                o.velY += o.accY;
                o.accX = 0f;
                o.accY = 0f;
                float fPotentialX = o.posX + o.velX;
                float fPotentialY = o.posY + o.velY;
                bool bCollision = false;
                float fAngle = (float)Math.Atan2(o.velY, o.velX);
                float fResponseX = 0f;
                float fResponseY = 0f;
                for (float r = (float)(fAngle - Math.PI / 2f); r < (float)(fAngle + Math.PI / 2f); r += (float)(Math.PI / 16f)) 
                {
                    float fTestPosX = o.radius * (float)Math.Cos(r) + fPotentialX;
                    float fTestPosY = o.radius * (float)Math.Sin(r) + fPotentialY;
                    if (fTestPosX >= nWorldWidth) fTestPosX = nWorldWidth - 1;
                    if (fTestPosY >= nWorldHeight) fTestPosY = nWorldHeight - 1;
                    if (fTestPosX < 0) fTestPosX = 0;
                    if (fTestPosY < 0) fTestPosY = 0;
                
                    if (nMap[(int)fTestPosX ,(int)fTestPosY] != 0)
                    {
                        fResponseX += fPotentialX - fTestPosX;
                        fResponseY += fPotentialY - fTestPosY;
                        bCollision = true;
                    }
                }
                
                if (bCollision) 
                {
                    float fMagVelocity = (float)Math.Sqrt(o.velX * o.velX + o.velY * o.velY);
                    float fMagResponse = (float)Math.Sqrt(fResponseX * fResponseX + fResponseY * fResponseY);
                
                    float dot = o.velX * (fResponseX / fMagResponse) + o.velY * (fResponseY / fMagResponse);
                    o.velX = (-2.0f * dot * (fResponseX / fMagResponse) + o.velX);
                    o.velY = (-2.0f * dot * (fResponseY / fMagResponse) + o.velY);
                }
                else
                {
                    o.posX = fPotentialX;
                    o.posY = fPotentialY;
                }
            }

            try { ActiveForm.Text = 1/t.fElapsedTime+" "+nWorldWidth + " " + nWorldHeight + " :: " + nCameraX + " " + nCameraY + " :: " + nScreenWidth + " " + nScreenHeight + " " + nMap[0,nWorldHeight/2]; }
            catch { }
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
