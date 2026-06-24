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

namespace RetroTemplate
{
    public partial class DemoForm : Form
    {
        public DemoForm()
        {
            InitializeComponent();
            Demo demo = new Demo();
            demo.Construct(this, 200, 200, 4, 4);
        }
    }
    class Demo : RetroGameEngine
    {
        Bitmap image;

        float px = 10f;
        float py = 10f;
        float vx = 0f;
        float vy = 0f;
        float friction = 0.9f;
        int radius = 15;
        int jumps = 3;

        public override void OnUserCreate()
        {
            AppName = "Demo";
            image = new Bitmap(new Bitmap("../../bluerose.jpeg"), 200, 200);
            IconImage = image;
        }
        public override void OnUserUpdate(float fElapsedTime)
        {
            ClearScreen(Color.Black);

            // -- DEMO 1 --
            for (int x = 0; x < ScreenWidth(); x++)
            {
                for (int y = 0; y < ScreenHeight(); y++)
                {
                    int r = rnd.Next(256);
                    int g = rnd.Next(256);
                    int b = rnd.Next(256);
                    DrawPixel(Color.FromArgb(r, g, b), x, y);
                }
            }

            // -- DEMO 2 --
            //if (Input.WheelScrollUp()) image = new Bitmap(image, (int)Math.Round(image.Width * 1.1f), (int)Math.Round(image.Height * 1.1f));
            //if (Input.WheelScrollDown()) image = new Bitmap(image, (int)Math.Round(image.Width * 0.9f), (int)Math.Round(image.Height * 0.9f));
            //if (Input.KeyHeld(MouseButtons.Left)) DrawSprite(image, 0, 0);
            //if (Input.KeyHeld(MouseButtons.Right)) DrawPartialSprite(image, 50, 50, 50, 50, 100, 100);

            // -- DEMO 3 --
            //if (Input.KeyHeld(Keys.Right)) vx += 40f;
            //if (Input.KeyHeld(Keys.Left)) vx -= 40f;
            //if (Input.KeyHeld(Keys.Down)) vy += 40f * (60f * fElapsedTime);
            //if (Input.KeyPressed(Keys.Up) && jumps != 0) { vy = -500f; jumps--; }
            //vy += 20f * (60f * fElapsedTime);
            //py += vy * fElapsedTime;
            //px += vx * fElapsedTime;
            //vx *= friction;
            //if (Math.Abs(vx) < 0.1f) vx = 0.0f;
            //if (px < radius) { px = radius; vx = 0f; }
            //if (py < radius) { py = radius; vy = 0f; }
            //if (px > ScreenWidth() - radius - 1) { px = ScreenWidth() - radius - 1; vx = 0f; }
            //if (py > ScreenHeight() - radius - 1) { py = ScreenHeight() - radius - 1; vy = 0f; jumps = 3; }
            //DrawCircle(Color.Red, px, py, radius);
        }
    }
}
