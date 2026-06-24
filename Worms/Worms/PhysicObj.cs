using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worms
{
    class PhysicObj
    {
        public float posX, posY;
        public float velX, velY;
        public float accX, accY;
        public float radius;
        public bool stable;
        public PhysicObj(float posX = 0f, float posY = 0f)
        {
            this.posX = posX;
            this.posY = posY;
            radius = 15f;
        }
        public virtual Bitmap Draw(Bitmap b, float offX, float offY, int offR, bool worldView = false)
        {
            return b;
        }
        public void Update()
        {
            accY += 0.1f;
            velX += accX;
            velY += accY;
            posX += velX;
            posY += velY;
            accX = 0f;
            accY = 0f;
        }
    }
    class Dummy : PhysicObj
    {
        public Dummy(float x, float y) : base(x, y) { }
        public override Bitmap Draw(Bitmap b, float offX, float offY, int offR, bool worldView = false)
        {
            Graphics g = Graphics.FromImage(b);
            //if (worldView) radius = 15f;
            //else radius = 120f;
            //if(worldView) g.FillEllipse(Brushes.White, (posX / offX ) * offR - radius * 0.5f, (posY / offY ) * offR - radius * 0.5f, radius, radius);
            if (worldView) g.FillEllipse(Brushes.White, (posX - offX) * offR - radius * 0.5f, (posY - offY) * offR - radius * 0.5f, radius, radius);
            else g.FillEllipse(Brushes.White, (posX - offX) * offR - radius * 0.5f, (posY - offY) * offR - radius * 0.5f, radius, radius);
            return b;
        }
        //public override void Update()
        //{
        //    base.Update(); 
        //}
    }
}
