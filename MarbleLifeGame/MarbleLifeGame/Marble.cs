using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarbleLifeGame
{
    class Marble
    {
        SolidBrush[] colors =
        {
            new SolidBrush(Color.Red),
            new SolidBrush(Color.Blue),
            new SolidBrush(Color.Yellow),
            new SolidBrush(Color.Green) 
        };
        SolidBrush color;
        PointF pos;
        PointF vel;
        PointF force;
        double speed = 5;
        int size;
        public Marble(float x, float y, int size, int colorIndex, int velx, int vely)
        {
            pos.X = x;
            pos.Y = y;
            this.size = size;
            color = colors[colorIndex];
            vel.X = velx;
            vel.Y = vely;
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            g.FillEllipse(color, pos.X - size / 2, pos.Y - size / 2, size, size);
            return bitmap;
        }
        public void Move(Bitmap bitmap)
        {
            pos.X += force.X;
            pos.Y += force.Y;

            if (pos.X + size / 2 > bitmap.Width) pos.X = bitmap.Width - size / 2;
            if (pos.X - size / 2 < 0) pos.X = size / 2;
            if (pos.Y + size / 2 > bitmap.Height) pos.Y = bitmap.Height - size / 2;
            if (pos.Y - size / 2 < 0) pos.Y = size / 2;
        }
        public void Resort(List<Marble> marbles)
        {
            force.X = 0;
            force.Y = 0;
            foreach (Marble marble in marbles)
            {
                float dist = (float)Math.Sqrt(Math.Pow(pos.X - marble.pos.X, 2) + Math.Pow(pos.Y - marble.pos.Y, 2));
                if (dist < size && marble != this) 
                {
                    //float overlap = 0.5f * (dist - size - marble.size);
                    //marble.pos.X -= overlap * (marble.pos.X - pos.X) / dist;
                    //marble.pos.Y -= overlap * (marble.pos.Y - pos.Y) / dist;
                    //pos.X += overlap * (pos.X - marble.pos.X) / dist;
                    //pos.Y += overlap * (pos.Y - marble.pos.Y) / dist;
                    PointF dir = new PointF(pos.X - marble.pos.X, pos.Y - marble.pos.Y);
                    double norm = Math.Sqrt(Math.Pow(dir.X, 2) + Math.Pow(dir.Y, 2));
                    pos.X += (float)(dir.X / norm);
                    pos.Y += (float)(dir.Y / norm);
                }
                if (marble.color.Color == Color.Blue && color.Color == Color.Red && dist <= 100)
                {
                    double angle = Math.Atan2(pos.Y - marble.pos.Y, pos.X - marble.pos.X);
                    force.X += (float)(-speed * Math.Cos(angle));
                    force.Y += (float)(-speed * Math.Sin(angle));
                }
                if (marble.color.Color == Color.Red && color.Color == Color.Blue && dist <= 100)
                {
                    double angle = Math.Atan2(pos.Y - marble.pos.Y, pos.X - marble.pos.X);
                    force.X += (float)(speed * Math.Cos(angle));
                    force.Y += (float)(speed * Math.Sin(angle));
                }
                if (marble.color.Color == Color.Green && color.Color == Color.Yellow && dist <= 100)
                {
                    double angle = Math.Atan2(pos.Y - marble.pos.Y, pos.X - marble.pos.X);
                    force.X += (float)(-speed * Math.Cos(angle));
                    force.Y += (float)(-speed * Math.Sin(angle));
                }
                if (marble.color.Color == Color.Red && color.Color == Color.Green && dist <= 100)
                {
                    double angle = Math.Atan2(pos.Y - marble.pos.Y, pos.X - marble.pos.X);
                    force.X += (float)(speed * Math.Cos(angle));
                    force.Y += (float)(speed * Math.Sin(angle));
                }
                if (marble.color.Color == Color.Blue && color.Color == Color.Yellow && dist <= 100)
                {
                    double angle = Math.Atan2(pos.Y - marble.pos.Y, pos.X - marble.pos.X);
                    force.X += (float)(speed * Math.Cos(angle));
                    force.Y += (float)(speed * Math.Sin(angle));
                }
            }
        }
    }
}
