using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ElasticCollision
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Ball[] balls;
        int numOfBalls, size;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            numOfBalls = 100;
            balls = new Ball[numOfBalls];
            for (int i = 0; i < numOfBalls; i++) 
            {
                bool canPlaceThere = true;
                PointF spd = new PointF(0f, 0f);
                do
                {
                    spd.X = random.Next(-50, 51) / 10;
                    spd.Y = random.Next(-50, 51) / 10;
                } while (spd.X == 0 || spd.Y == 0 || canPlaceThere == false);
                int x = 0, y = 0;
                do
                {
                    canPlaceThere = true;
                    x = random.Next(size, Canvas.Width - size);
                    y = random.Next(size, Canvas.Height - size);
                    for (int j = 0; j < i; j++)
                    {
                        if (Math.Sqrt(Math.Pow(balls[j].pos.X - x, 2) + Math.Pow(balls[j].pos.Y - y, 2)) < size) canPlaceThere = false;
                    }
                } while (canPlaceThere == false);
                Color color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
                size = random.Next(5, 31);
                balls[i] = new Ball(x, y, spd, size, color);
            }
            Time.Start();
        }

        private void Update(object sender, EventArgs e)
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            for (int i = 0; i < numOfBalls; i++) 
            {
                bitmap = balls[i].Show(bitmap);
                balls = balls[i].Collision(balls);
                balls[i].Move(bitmap);
            }
            Canvas.Image = bitmap;
        }
    }
}
