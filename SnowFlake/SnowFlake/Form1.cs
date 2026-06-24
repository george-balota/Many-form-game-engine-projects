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

namespace SnowFlake
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Point flake;
        List<Point> snowflake;
        int size, l, index;
        double pi = 3.14159d, angle;
        public Window()
        {
            InitializeComponent();
            Start();
            Time.Start();
        }

        private void Start()
        {
            size = 10;
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            Canvas.Image = bitmap;
            flake = new Point(Canvas.Width - size / 2, Canvas.Height / 2 - size / 2);
            l = Canvas.Width / 2;
            angle = 0;
            snowflake = new List<Point>();
        }

        private void GeneratePath()
        {
            l--;
            angle += (random.Next(-3, 4)) / 100d;
            //if (angle > 2 * pi / 3) angle = 2 * pi / 3;
            //if (angle < -2 * pi / 3) angle = -2 * pi / 3;
            flake.X = (int)(Canvas.Width / 2 + l * Math.Sin(pi / 3 + angle) - size / 2);
            flake.Y = (int)(Canvas.Width / 2 + l * Math.Cos(pi / 3 + angle) - size / 2);
        }

        private void CheckCollision()
        {
            bool isColliding = false;
            foreach (Point snow in snowflake)
            {
                if (Dist(flake.X, flake.Y, snow.X, snow.Y) < size) isColliding = true;
            }
            if (l < 0 || isColliding)
            {
                for (int i = 0; i < 6; i++)
                {
                    Point flakes = new Point();
                    flakes.X = (int)(Canvas.Width / 2 + l * Math.Sin(i * pi / 3 + angle) - size / 2);
                    flakes.Y = (int)(Canvas.Width / 2 + l * Math.Cos(i * pi / 3 + angle) - size / 2);
                    var g = Graphics.FromImage(bitmap);
                    g.FillEllipse(Brushes.White, flakes.X, flakes.Y, size, size);
                    snowflake.Add(flakes);
                }
                flake = new Point(Canvas.Width - 10 - size / 2, Canvas.Height / 2 - size / 2);
                l = Canvas.Width / 2;
                angle = 0;
            }
        }

        private void Update(object sender, EventArgs e)
        {
            Canvas.Invalidate();
            for (int i = 0; i <= 50; i++)
            {
                GeneratePath();
                CheckCollision();
            }
            if (snowflake.Count() > 3000)
            {
                bitmap.Save(@"Output\snow" + index + ".bmp", ImageFormat.Bmp);
                index++;
                Start();
            }
        }

        private int Dist(int xx, int xy, int yx, int yy)
        {
            return (int)Math.Sqrt(Math.Pow(xx - yx, 2) + Math.Pow(xy - yy, 2));
        }
    }
}
