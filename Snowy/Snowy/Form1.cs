using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snowy
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Graphics g;
        List<SnowFlake> snow;
        SnowFlake snowflake;
        int size, timer;
        public Window()
        {
            InitializeComponent();
            Start();
            Time.Start();
        }

        private void Start()
        {
            size = 20;
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            g = Graphics.FromImage(bitmap);
            snow = new List<SnowFlake>();
            Canvas.Image = bitmap;
        }

        private void GenerateSnow()
        {
            for (int i = 0; i <= 1; i++) 
            {
                snowflake = new SnowFlake(random.Next(Canvas.Width), 0, random.Next(2, size));
                snow.Add(snowflake);
            }
        }

        private void SnowFall()
        {
            for (int i = 0; i < snow.Count; i++)
            {
                snow[i] = snow[i].Fall(snow[i]);
                if (snow[i].pos.Y > Canvas.Height)
                {
                    snow.Remove(snow[i]);
                }
            }
        }

        private void ShowSnow()
        {
            g.Clear(Color.Black);
            foreach(SnowFlake snowFlake in snow)
            {
                bitmap = snowFlake.Show(bitmap);
            }
            Canvas.Image = bitmap;
        }

        private void Window_Resize(object sender, EventArgs e)
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            g = Graphics.FromImage(bitmap);
        }

        private void Update(object sender, EventArgs e)
        {
            timer++;
            GenerateSnow();
            ShowSnow();
            SnowFall();
        }
    }
}
