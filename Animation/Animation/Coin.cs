using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animation
{
    class Coin
    {
        private Animation spin;
        private float posX;
        private float posY;
        public Coin(Bitmap SpriteSheet, float posX, float posY)
        {
            this.posX = posX;
            this.posY = posY;
            spin = new Animation(SpriteSheet, 10);
            spin.AnimationState(true);
            spin.SetTimeBetweenFramesIntervals(new float[] { 70f });
        }
        public void NewLocation(float px, float py)
        {
            posX = px;
            posY = py;
        }
        public bool Collision(Player p)
        {
            if ((p.posX - posX) * (p.posX - posX) + (p.posY - posY) * (p.posY - posY) < 60 * 60) return true;
            else return false;
        }
        public Bitmap Render(Bitmap b)
        {
            b = spin.Animate(b, posX, posY);
            return b;
        }
    }
}
