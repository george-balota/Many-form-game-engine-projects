using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mandelbrot
{
    public partial class Window : Form
    {
        Bitmap bitmap;
        int maxiterations;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            label1.Visible = false;
            maxiterations = 250;
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            Iterations();
            Canvas.Image = bitmap;
        }

        private void Update(object sender, EventArgs e)
        {
            //bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            //Iterations();
            //maxiterations++;
            //label1.Text = maxiterations.ToString();
            //Canvas.Image = bitmap;
        }

        private void Iterations()
        {
            for (int i = 0; i < bitmap.Width; i++) 
            {
                for (int j = 0; j < bitmap.Height; j++) 
                {
                    double a = map(i, 0, bitmap.Width, -2, 1);
                    double b = map(j, 0, bitmap.Height, -1, 1);
                    var ca = a;
                    var cb = b;
                    int iterations = 0;
                    while (iterations < maxiterations) 
                    {
                        double aa = a * a - b * b;
                        double bb = 2 * a * b;

                        a = aa + ca;
                        b = bb + cb;
                        if (a + b > 20) break;
                        iterations++;
                    }
                    var bright = map(iterations, 0, maxiterations, 0, 1);
                    bright = map(Math.Pow(Math.Sqrt(bright), 2), 0, 1, 0, 255);
                    if (iterations == maxiterations) bright = 0;
                    bitmap.SetPixel(i, j, Color.FromArgb((int)bright, (int)bright, (int)bright));
                }
            }
        }

        private double map(double number, double min, double max, double mapmin, double mapmax)
        {
            double len = Math.Sqrt(Math.Pow(min - max, 2));
            double lenmap = Math.Sqrt(Math.Pow(mapmin - mapmax, 2));
            double scaler = lenmap / len;
            return (mapmin + number * scaler);
        }
    }
}
