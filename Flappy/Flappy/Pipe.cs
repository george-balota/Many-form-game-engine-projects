using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy
{
    class Pipe
    {
        Bitmap pipe = new Bitmap(Properties.Resources.FlappyPipe);
        Bitmap pipeUp, pipeDown;
        Random random = new Random();
        public int X;
        public int Y;
        public int width;
        public int height;
        public int gapUpDown;
        public int speed;
        public Pipe(int w, int h)
        {
            width = 50;
            gapUpDown = 110;
            speed = 3;
            X = w + 100;
            Y = 0;
            height = random.Next(20, h - gapUpDown - 20);
            pipeUp = new Bitmap(pipe, new Size(width, pipe.Height / 2));
            pipeDown = new Bitmap(pipe, new Size(width, pipe.Height / 2));
            pipeDown.RotateFlip(RotateFlipType.Rotate180FlipNone);
        }
        public Bitmap DrawPipe(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            if (Window.FlashyThings)
            {
                g.DrawImage(pipeUp, X, height + gapUpDown);
                g.DrawImage(pipeDown, X, -pipe.Height / 2 + height);
            }
            else
            {
                g.FillRectangle(Brushes.Green, X, Y, width, height);
                g.FillRectangle(Brushes.Green, X, height + gapUpDown, width, bitmap.Height - height - gapUpDown);
            }
            return bitmap;
        }
        public void MovePipe()
        {
            X -= speed;
        }
    }
}
