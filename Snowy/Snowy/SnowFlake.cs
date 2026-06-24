using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snowy
{
    class SnowFlake
    {
        Random random = new Random();
        Bitmap indexSnow;
        public Point pos;
        int size;
        int speed;
        int way;
        int changeWay;
        int index;
        public SnowFlake(int x, int y, int s)
        {
            pos.X = x;
            pos.Y = y;
            size = s;
            speed = s / 2;
            way = random.Next(-1, 2);
            changeWay = 0;
            string path = @"C:\AnyThingElse\PB VS C#\.LateStuff\SnowFlake\SnowFlake\bin\Debug\Output";
            int count = Directory.GetFiles(path, "*", SearchOption.AllDirectories).Length;
            index = random.Next(count);
            indexSnow = new Bitmap(new Bitmap(@"C:\AnyThingElse\PB VS C#\.LateStuff\SnowFlake\SnowFlake\bin\Debug\Output\snow" + index + ".bmp"),
                                              new Size(size, size));
        }
        public Bitmap Show(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            g.DrawImage(indexSnow, pos);
            return bitmap;
        }
        public SnowFlake Fall(SnowFlake currentPos)
        {
            changeWay++;
            if (changeWay % random.Next(1, changeWay + 100) == 0) way = random.Next(-1, 2);
            SnowFlake tempFlake = currentPos;
            tempFlake.pos.Y += speed;
            tempFlake.pos.X += way;
            return tempFlake;
        }
    }
}
