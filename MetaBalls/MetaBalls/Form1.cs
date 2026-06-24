using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetaBalls
{
    public partial class Window : Form
    {
        Bitmap directBitmap;
        Random random = new Random();
        int[,] matrix;
        Point[] velocity, location;
        int numberOfBalls = 5, radius, divider = 1;
        public Window()
        {
            InitializeComponent();
            SetThings();
            Time.Start();
        }

        private void SetThings()
        {
            directBitmap = new Bitmap(Canvas.Width / divider, Canvas.Height / divider);
            radius = 60 / divider;

            matrix = new int[Canvas.Width, Canvas.Height];
            velocity = new Point[numberOfBalls];
            location = new Point[numberOfBalls];
            for (int i = 0; i < numberOfBalls; i++)
            {
                do
                {
                    velocity[i].X = random.Next(-6, 6);
                    velocity[i].Y = random.Next(-6, 6);
                } while (velocity[i].X == 0 || velocity[i].Y == 0);
            }
            for (int i = 0; i < numberOfBalls; i++)
            {
                location[i].X = random.Next(Canvas.Width - radius * 2);
                location[i].Y = random.Next(Canvas.Height - radius * 2);
            }
      }

        private void UpdateBalls()
        {
            for (int i = 0; i < numberOfBalls; i++)
            {
                location[i].X += velocity[i].X;
                location[i].Y += velocity[i].Y;
                if (location[i].X < 0 || location[i].X + radius * 2 > Canvas.Width) velocity[i].X *= -1;
                if (location[i].Y < 0 || location[i].Y + radius * 2 > Canvas.Height) velocity[i].Y *= -1;
            }
        }

        private void Drawing(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
        }
        
        private void ChangeDirectBitmap()
        {
            for (int i = 0; i < directBitmap.Width; i++)
            {
                for (int j = 0; j < directBitmap.Height; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < numberOfBalls; k++)
                    {
                        int d = Dist(i, j, location[k].X / divider + radius / 2, location[k].Y / divider + radius / 2);
                        int col;
                        if (d != 0) col = 100 * radius / d;
                        else col = 360;
                        sum += col;
                    }
                    Color c = HSVtoRGB(sum % 360, 100, 100);
                    directBitmap.SetPixel(i, j, c);
                }
            }
            Canvas.Image = directBitmap;
        }
        private Bitmap Process2(Bitmap processedBitmap)
        {
            unsafe
            {
                BitmapData bitmapData = processedBitmap.LockBits(new Rectangle(0, 0, processedBitmap.Width, processedBitmap.Height), ImageLockMode.ReadWrite, processedBitmap.PixelFormat);
                int bytesPerPixel = Bitmap.GetPixelFormatSize(processedBitmap.PixelFormat) / 8;
                int heightInPixels = bitmapData.Height;
                int widthInBytes = bitmapData.Width * bytesPerPixel;
                byte* ptrFirstPixel = (byte*)bitmapData.Scan0;

                for (int y = 0; y < heightInPixels; y++)
                {
                    byte* currentLine = ptrFirstPixel + (y * bitmapData.Stride);
                    for (int x = 0; x < widthInBytes; x = x + bytesPerPixel)
                    {
                        int sum = 0;
                        for (int k = 0; k < numberOfBalls; k++)
                        {
                            int d = Dist(y, x / 4, location[k].X / divider + radius / 2, location[k].Y / divider + radius / 2);
                            int col;
                            if (d != 0) col = 100 * radius / d;
                            else col = 360;
                            sum += col;
                        }
                        Color c = HSVtoRGB(sum % 360, 100, 100);
                        byte r = c.R;
                        byte g = c.G;
                        byte b = c.B;

                        currentLine[x + 0] = b;
                        currentLine[x + 1] = g;
                        currentLine[x + 2] = r;
                        currentLine[x + 3] = 255;
                    }
                }
                processedBitmap.UnlockBits(bitmapData);
                return processedBitmap;
            }
        }

        private Color HSVtoRGB(int H, int S, int V)
        {
            float C, X, m, R, G, B;
            C = V / 100 * S / 100;
            float num = H / 60f % 2 - 1;
            if (num < 0) num *= -1;
            X = C * (1 - num);
            m = V / 100 - C;
            if (H >= 0 && H < 60)
            {
                R = (C + m) * 255;
                G = (X + m) * 255;
                B = (0 + m) * 255;
            }
            else if (H >= 60 && H < 120)
            {
                R = (X + m) * 255;
                G = (C + m) * 255;
                B = (0 + m) * 255;
            }
            else if (H >= 120 && H < 180)
            {
                R = (0 + m) * 255;
                G = (C + m) * 255;
                B = (X + m) * 255;
            }
            else if (H >= 180 && H < 240)
            {
                R = (0 + m) * 255;
                G = (X + m) * 255;
                B = (C + m) * 255;
            }
            else if (H >= 240 && H < 300)
            {
                R = (X + m) * 255;
                G = (0 + m) * 255;
                B = (C + m) * 255;
            }
            else if (H >= 300 && H < 360)
            {
                R = (C + m) * 255;
                G = (0 + m) * 255;
                B = (X + m) * 255;
            }
            else return Color.White;
            return Color.FromArgb((int)R, (int)G, (int)B);
        }

        private int Dist(int xx, int xy, int yx, int yy)
        {
            return (int)Math.Sqrt(Math.Pow(xx - yx, 2) + Math.Pow(xy - yy, 2));
        }

        private void Update(object sender, EventArgs e)
        {
            //Canvas.Invalidate();
            UpdateBalls();
            directBitmap = Process2(directBitmap);
            Canvas.Image = directBitmap;
            //directBitmap = Process2(directBitmap);
        }
    }
}
