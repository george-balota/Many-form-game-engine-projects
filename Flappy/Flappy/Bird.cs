using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy
{
    class Bird
    {
        Bitmap imgStill, imgUp, imgDown;
        public float X;
        public float Y;
        public int size;
        float velocity;
        float acceleration;
        float jumpTime;
        float jumpTimeValue;
        float lastFramePos;
        public bool isDead;
        int facing;
        SolidBrush color = new SolidBrush(Color.Yellow);
        public Bird()
        {
            facing = 1;
            size = 40;
            X = 50;
            Y = 20;
            lastFramePos = Y;
            jumpTime = 100;
            jumpTimeValue = 100;
            imgStill = new Bitmap(Properties.Resources.FlappyBirdo, new Size(size, size));
            imgUp = new Bitmap(Properties.Resources.FlappyBirdSide, new Size(size, size));
            imgDown = new Bitmap(Properties.Resources.FlappyBirdSide, new Size(size, size));
            imgDown.RotateFlip(RotateFlipType.Rotate90FlipNone);
        }
        public void Jump()
        {
            if (Input.KeyPressed(Keys.Space) && jumpTime > 0 && isDead == false)
            {
                velocity -= jumpTime / 8;
                Y += velocity;
                jumpTime -= 10;
                acceleration = 0.2f;
                velocity = 0;
            }
            else if (!Input.KeyPressed(Keys.Space)) jumpTime = jumpTimeValue;
        }
        public void ApplyGravity()
        {
            acceleration += 0.01f;
            velocity += acceleration;
            Y += velocity;
            if (lastFramePos - Y > 5) facing = 1;
            else if (lastFramePos - Y >= 0) facing = 0;
            else facing = -1;
            lastFramePos = Y;
        }
        public Bitmap DrawBird(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            if (Window.FlashyThings)
            {
                if (facing == 1) g.DrawImage(imgUp, X, Y);
                if (facing == 0) g.DrawImage(imgStill, X, Y);
                if (facing == -1) g.DrawImage(imgDown, X, Y);
            }
            else g.FillEllipse(color, X, Y, size, size);

            if (Y > bitmap.Height - size + (Window.FlashyThings ? 5 : 0)) 
            {
                acceleration = 0;
                velocity = 0;
                Y = bitmap.Height - size + (Window.FlashyThings ? 5 : 0);
            }
            return bitmap;
        }
        public void Die()
        {
            isDead = true;
            color = new SolidBrush(Color.Red);
        }
    }
}
