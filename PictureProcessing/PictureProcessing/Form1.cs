using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PictureProcessing
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        Bitmap bImg1, bImg2, bImg3, bImg4, bCanvas;
        Graphics g;
        public Form1()
        {
            InitializeComponent();
            CenterToScreen();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            g = Graphics.FromImage(bCanvas);
            bImg1 = new Bitmap(Properties.Resources.WaterImg, new Size(640, 360));
            bImg2 = new Bitmap(bImg1.Width, bImg1.Height);
            bImg3 = new Bitmap(bImg1.Width, bImg1.Height);
            bImg4 = new Bitmap(bImg1.Width, bImg1.Height);

            GrayScale();
            //InverseColor();
            JarvidEdgeDetection();
            //TreshHolding();
            Transpuse();
        }

        private void GrayScale()
        {
            for (int i = 0; i < bImg1.Width; i++)
            {
                for (int j = 0; j < bImg1.Height; j++)
                {
                    int r = bImg1.GetPixel(i, j).R;
                    int g = bImg1.GetPixel(i, j).G;
                    int b = bImg1.GetPixel(i, j).B;
                    int avg = (int)(0.30f * r + 0.59f * g + 0.11f * b);
                    bImg2.SetPixel(i, j, Color.FromArgb(avg, avg, avg));
                }
            }
        }

        private void InverseColor()
        {
            for (int i = 0; i < bImg1.Width; i++)
            {
                for (int j = 0; j < bImg1.Height; j++)
                {
                    int r = bImg1.GetPixel(i, j).R;
                    int g = bImg1.GetPixel(i, j).G;
                    int b = bImg1.GetPixel(i, j).B;
                    bImg4.SetPixel(i, j, Color.FromArgb(255 - r, 255 - g, 255 - b));
                }
            }
        }

        private void JarvidEdgeDetection()
        {
            float[,] kernal_vertical =
            {
                { 1f, 0f, -1f },
                { 2f, 0f, -2f },
                { 1f, 0f, -1f }
            };
            float[,] kernal_horizontal =
            {
                { 1f, 2f, 1f },
                { 0f, 0f, 0f },
                { -1f, -2f, -1f }
            };
            for (int i = 0; i < bImg2.Width; i++)
            {
                for (int j = 0; j < bImg2.Height; j++)
                {
                    float fSumH = 0f;
                    float fSumV = 0f;
                    for (int ii = -1; ii < 2; ii++)
                    {
                        for (int jj = -1; jj < 2; jj++)
                        {
                            if (i + ii >= 0 && i + ii < bImg2.Width && j + jj >= 0 && j + jj < bImg2.Height)
                            {
                                fSumV += bImg2.GetPixel(i + ii, j + jj).R / 255f * kernal_vertical[ii + 1, jj + 1];
                                fSumH += bImg2.GetPixel(i + ii, j + jj).R / 255f * kernal_horizontal[ii + 1, jj + 1];
                            }
                        }
                    }
                    int fin = (int)(Math.Abs((fSumH + fSumV) / 2) * 255);
                    if (fin > 255) fin = 255;
                    if (fin < 0) fin = 0;
                    bImg3.SetPixel(i, j, Color.FromArgb(fin, fin, fin));
                }
            }
        }

        private void TreshHolding()
        {
            for (int i = 0; i < bImg2.Width; i++)
            {
                for (int j = 0; j < bImg2.Height; j++)
                {
                    float fRegionSum = 0f;
                    for (int ii = -2; ii < 3; ii++)
                    {
                        for (int jj = -2; jj < 3; jj++)
                        {
                            if (i + ii >= 0 && i + ii < bImg2.Width && j + jj >= 0 && j + jj < bImg2.Height)
                            {
                                fRegionSum += bImg2.GetPixel(i + ii, j + jj).R / 255f;
                            }
                        }
                    }
                    fRegionSum /= 25f;
                    if (bImg2.GetPixel(i, j).R / 255f > fRegionSum * 0.9f) bImg4.SetPixel(i, j, Color.FromArgb(255, 255, 255));
                    else bImg4.SetPixel(i, j, Color.FromArgb(0, 0, 0));
                }
            }
        }

        private void Transpuse()
        {
            int range = 5;
            int contrast = 5;
            for (int i = 0; i < bImg1.Width; i++)
            {
                for (int j = 0; j < bImg1.Height; j++)
                {
                    int r = bImg1.GetPixel(i, j).R;
                    int g = bImg1.GetPixel(i, j).G;
                    int b = bImg1.GetPixel(i, j).B;
                    if (rnd.Next(10) == 0) 
                    {
                        for (int ii = -range; ii < range + 1; ii++)
                        {
                            for (int jj = -range; jj < range + 1; jj++)
                            {
                                float dist = (float)Math.Sqrt(ii * ii + jj * jj);
                                if (i + ii >= 0 && i + ii < bImg1.Width && j + jj >= 0 && j + jj < bImg1.Height && dist <= range) 
                                {
                                    int avg = (r + g + b) / 3;
                                    if (avg > 128)
                                    {
                                        r += contrast;
                                        g += contrast;
                                        b += contrast;
                                    }
                                    else
                                    {
                                        r -= contrast;
                                        g -= contrast;
                                        b -= contrast;
                                    }
                                    if (r > 255) r = 255;
                                    if (g > 255) g = 255;
                                    if (b > 255) b = 255;
                                    if (r < 0) r = 0;
                                    if (g < 0) g = 0;
                                    if (b < 0) b = 0;
                                    bImg4.SetPixel(i + ii, j + jj, Color.FromArgb(r, g, b));
                                }
                            }
                        }
                    }
                    else bImg4.SetPixel(i, j, Color.FromArgb(r, g, b));
                }
            }
        }
        
        private void Update(object sender, EventArgs e)
        {
            g.Clear(Color.Black);
            g.DrawImage(bImg1, 0, 0);
            g.DrawImage(bImg2, bImg1.Width, 0);
            g.DrawImage(bImg3, bImg1.Width, bImg1.Height);
            g.DrawImage(bImg4, 0, bImg1.Height);
            Canvas.Image = bCanvas;
        }
    }
}
