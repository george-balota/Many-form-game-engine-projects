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

namespace OneBigIdea
{
    public partial class Some : Form
    {
        public Some()
        {
            InitializeComponent();
            Idea game = new Idea();
            game.Construct(this, 1600, 800);
        }
        class Idea : FormGameEngine
        {
            Vector vFirstBounds;
            Matrix mGrid;
            Vector vPos;
            Vector vWorldSize;
            float nCellSize;
            Vector vScreenCells;
            Vector vCamera;
            Line[] lView;
            float fAnglePointView;
            float fAngleView;
            int nRaysCasted;
            float fRangeView;
            float fBlockHeight;
            float fProjectionPlane;
            const float PI = (float)Math.PI;
            Bitmap walltexture;
            int wtWidth;
            int wtHeight;
            byte[] pixels;
            public Idea()
            {
                AppName = "Big";
            }
            public override void OnUserCreate()
            {
                walltexture = new Bitmap("../../wall32x32.jpg");
                wtWidth = walltexture.Width;
                wtHeight = walltexture.Height;
                pixels = new byte[walltexture.Width * walltexture.Height * 3];
                for (int x = 0; x < walltexture.Width; x++)
                {
                    for (int y = 0; y < walltexture.Height; y++)
                    {
                        Color c = walltexture.GetPixel(x, y);
                        pixels[y * walltexture.Width * 3 + x * 3 + 0] = c.R;
                        pixels[y * walltexture.Width * 3 + x * 3 + 1] = c.G;
                        pixels[y * walltexture.Width * 3 + x * 3 + 2] = c.B;
                    }
                }
                fRangeView = 400f;
                nRaysCasted = 100;
                lView = new Line[nRaysCasted];
                fAnglePointView = -PI / 2f;
                fAngleView = PI / 3f;
                fProjectionPlane = 350;// (nRaysCasted / 2) / (float)Math.Tan(fAngleView / 2f);
                vFirstBounds = new Vector(ScreenWidth() / 2, ScreenHeight());
                fBlockHeight = 20f;
                nCellSize = 20;
                vWorldSize = new Vector(100, 100);
                vScreenCells = vFirstBounds / nCellSize;
                mGrid = Matrix.RandomMatrix((int)vWorldSize.x, (int)vWorldSize.y, 0, 20);
                vPos = new Vector(1000, 1000);
                vCamera = vPos - vFirstBounds / 2f;
            }
            public override void OnUserUpdate(float fElapsedTime)
            {
                gCanvas.Clear(Color.Black);
                vPos += Input.PlaneMovement().Rotate(fAnglePointView + PI / 2f) * 200f * fElapsedTime;
                if (Input.KeyHeld(Keys.Q)) fAnglePointView -= 1.5f * fElapsedTime;
                if (Input.KeyHeld(Keys.E)) fAnglePointView += 1.5f * fElapsedTime;
                vCamera += (vPos - vCamera - vFirstBounds / 2f) * 5f * fElapsedTime;
                if ((vPos - vCamera - vFirstBounds / 2f).Magnitude() < 0.1f) 
                    vCamera = vPos - vFirstBounds / 2f;
                Vector vScreenPos = vPos - vCamera;
                for (int x = -1; x < vScreenCells.x + 1; x++)
                {
                    for (int y = -1; y < vScreenCells.y + 1; y++)
                    {
                        float xoff = (x + vCamera.x / nCellSize) - (int)(x + vCamera.x / nCellSize);
                        float yoff = (y + vCamera.y / nCellSize) - (int)(y + vCamera.y / nCellSize);
                        //if ((int)(x + vCamera.x / nCellSize) >= 0 && (int)(x + vCamera.x / nCellSize) < vWorldSize.x &&
                        //   (int)(y + vCamera.y / nCellSize) >= 0 && (int)(y + vCamera.y / nCellSize) < vWorldSize.y)
                        {
                            float value = mGrid.matrix[(int)((x + vCamera.x / nCellSize + vWorldSize.x * vWorldSize.x) % vWorldSize.x),
                                                       (int)((y + vCamera.y / nCellSize + vWorldSize.x * vWorldSize.x) % vWorldSize.x)];
                            if (value == 0)
                            {
                                gCanvas.FillRectangle(Brushes.White, (x - xoff) * nCellSize, (y - yoff) * nCellSize, nCellSize, nCellSize);
                                //gCanvas.DrawString(value + "", new Font("Times", 12f), Brushes.White, (x - xoff) * nCellSize, (y - yoff) * nCellSize);
                            }
                            //else
                            //    gCanvas.DrawRectangle(new Pen(Color.FromArgb(20, 255, 255, 255)), (x - xoff) * nCellSize, (y - yoff) * nCellSize, nCellSize, nCellSize);
                        }
                    }
                }
                float[] offsets = new float[nRaysCasted];
                for (int i = 0; i < nRaysCasted; i++)
                {
                    float rangereached = fRangeView;
                    float a = fAnglePointView - fAngleView / 2f + fAngleView / (nRaysCasted - 1) * i;
                    Vector dir = Vector.VectorFromAngle(a);
                    float cad = a % (2f * PI);
                    if (cad > 0)
                    {
                        if (cad < PI / 2f) cad = 4;
                        else if (cad < PI) cad = 3;
                        else if (cad < 3f * PI / 2f) cad = 2;
                        else cad = 1;
                    }
                    else
                    {
                        cad *= -1f;
                        if (cad < PI / 2f) cad = 1;
                        else if (cad < PI) cad = 2;
                        else if (cad < 3f * PI / 2f) cad = 3;
                        else cad = 4;
                    }
                    Vector horizontalCheck = new Vector();
                    Vector horizontalStep = new Vector();
                    if (cad == 1 || cad == 2)
                    {
                        horizontalCheck.y = (int)(vPos.y / nCellSize) * nCellSize - 0.0001f;
                        horizontalCheck.x = vPos.x + (vPos.y - horizontalCheck.y) / (float)Math.Tan(-a);
                        horizontalStep.x = -nCellSize / (float)Math.Tan(a);
                        horizontalStep.y = -nCellSize;
                    }
                    else
                    {
                        horizontalCheck.y = (int)(vPos.y / nCellSize) * nCellSize + nCellSize;
                        horizontalCheck.x = vPos.x + (vPos.y - horizontalCheck.y) / (float)Math.Tan(-a);
                        horizontalStep.x = nCellSize / (float)Math.Tan(a);
                        horizontalStep.y = nCellSize;
                    }
                    while ((vPos - horizontalCheck).Magnitude() < fRangeView)
                    {
                        //gCanvas.FillEllipse(Brushes.Green, (fa.x - vCamera.x) - 2f, (fa.y - vCamera.y) - 2f, 4f, 4f);
                        if (mGrid.matrix[(int)((horizontalCheck.x / nCellSize + vWorldSize.x * vWorldSize.x) % vWorldSize.x),
                                         (int)((horizontalCheck.y / nCellSize + vWorldSize.y * vWorldSize.y) % vWorldSize.y)] == 0)
                            break;
                        horizontalCheck += horizontalStep;
                    }
                    Vector verticalCheck = new Vector();
                    Vector verticalStep = new Vector();
                    if (cad == 1 || cad == 4)
                    {
                        verticalCheck.x = (int)(vPos.x / nCellSize) * nCellSize + nCellSize;
                        verticalCheck.y = vPos.y + (vPos.x - verticalCheck.x) * (float)Math.Tan(-a);
                        verticalStep.x = nCellSize;
                        verticalStep.y = nCellSize * (float)Math.Tan(a);
                    }
                    else
                    {
                        verticalCheck.x = (int)(vPos.x / nCellSize) * nCellSize - 0.0001f;
                        verticalCheck.y = vPos.y + (vPos.x - verticalCheck.x) * (float)Math.Tan(-a);
                        verticalStep.x = -nCellSize;
                        verticalStep.y = -nCellSize * (float)Math.Tan(a);
                    }
                    while ((vPos - verticalCheck).Magnitude() < fRangeView)
                    {
                        //gCanvas.FillEllipse(Brushes.Blue, (la.x - vCamera.x) - 2f, (la.y - vCamera.y) - 2f, 4f, 4f);
                        if (mGrid.matrix[(int)((verticalCheck.x / nCellSize + vWorldSize.x * vWorldSize.x) % vWorldSize.x),
                                         (int)((verticalCheck.y / nCellSize + vWorldSize.y * vWorldSize.y) % vWorldSize.y)] == 0)
                            break;
                        verticalCheck += verticalStep;
                    }
                    if ((vPos - horizontalCheck).Magnitude() < rangereached)
                    {
                        rangereached = (vPos - horizontalCheck).Magnitude();
                        offsets[i] = horizontalCheck.x % fBlockHeight;
                    }
                    if ((vPos - verticalCheck).Magnitude() < rangereached)
                    {
                        rangereached = (vPos - verticalCheck).Magnitude();
                        offsets[i] = verticalCheck.y % fBlockHeight;
                    }
                    lView[i] = new Line(vScreenPos, vScreenPos + rangereached * dir);
                    gCanvas.DrawLine(Pens.Red, lView[i].sp.AsPoint(), lView[i].ep.AsPoint());
                }
                gCanvas.FillRectangle(Brushes.Black, vFirstBounds.x, 0, ScreenWidth(), vFirstBounds.y);
                for (int i = 0; i < nRaysCasted / 2; i++)
                {
                    float h = (vFirstBounds.y / 2f) / (nRaysCasted / 2f);
                    int r = (int)Utility.Map(h * i, 0, vFirstBounds.y / 2, 0, 255);
                    SolidBrush sb = new SolidBrush(Color.FromArgb(0, r, 0));
                    SolidBrush sb2 = new SolidBrush(Color.FromArgb(0, 0, r));
                    gCanvas.FillRectangle(sb, vFirstBounds.x, vFirstBounds.y / 2 + h * i, ScreenWidth() - vFirstBounds.x, h);
                    gCanvas.FillRectangle(sb2, vFirstBounds.x, vFirstBounds.y / 2 - (h * (i + 1)), ScreenWidth() - vFirstBounds.x, h);
                    sb.Dispose();
                    sb2.Dispose();
                }
                Stopwatch sw = new Stopwatch();
                sw.Start();
                for (int i = 0; i < nRaysCasted; i++)
                {
                    float angle = (lView[i].ep.Rotate(-fAnglePointView, lView[i].sp) - lView[i].sp).AngleFromVector();
                    float cosangle = (float)Math.Cos(angle);
                    float distance = cosangle * lView[i].Length();
                    float maxdistance = cosangle * fRangeView;
                    int g = (int)Utility.Map(distance, 0, maxdistance, 255, 0);
                    float d = fBlockHeight / distance * fProjectionPlane;
                    float step = (ScreenWidth() - vFirstBounds.x) / nRaysCasted;
                    offsets[i] = Math.Abs(offsets[i]);
                    float offset = offsets[i] / fBlockHeight;
                    if (g > 0)
                    {
                        for (int y = (int)((vFirstBounds.y - d) / 2f); y < (int)((vFirstBounds.y + d) / 2f); y++)
                        {
                            float offsety = Utility.Map(y, (vFirstBounds.y - d) / 2f, (vFirstBounds.y + d) / 2f, 0, 1);
                            //SolidBrush color = new SolidBrush(walltexture.GetPixel((int)(offset * wtWidth), (int)(offsety * wtHeight)));
                            int red = pixels[(int)(offsety * wtHeight) * wtWidth * 3 + (int)(offset * wtWidth) * 3 + 0];
                            int gre = pixels[(int)(offsety * wtHeight) * wtWidth * 3 + (int)(offset * wtWidth) * 3 + 1];
                            int blu = pixels[(int)(offsety * wtHeight) * wtWidth * 3 + (int)(offset * wtWidth) * 3 + 2];
                            SolidBrush color = new SolidBrush(Color.FromArgb(red, gre, blu));
                            gCanvas.FillRectangle(color, vFirstBounds.x + i * step, y, step, 1);
                            color.Dispose();
                        }
                    }
                    //gCanvas.DrawLine(Pens.White, vFirstBounds.x + i * step, 0, vFirstBounds.x + i * step, vFirstBounds.y);
                }
                sw.Stop();
                TimeSpan ts = sw.Elapsed;
                Debug.WriteLine(ts.TotalMilliseconds);
                gCanvas.DrawLine(Pens.White, vFirstBounds.x, 0, vFirstBounds.x, vFirstBounds.y);
                gCanvas.FillEllipse(Brushes.Red, (vPos.x - vCamera.x) - 5f, (vPos.y - vCamera.y) - 5f, 10f, 10f);
            }
        }
    }
}
