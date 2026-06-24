using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Animation
{
    class Player
    {
        //enum ActionState
        //{
        //    IDLE_UP,
        //    IDLE_RIGHT,
        //    IDLE_DOWN,
        //    IDLE_LEFT,
        //    WALK_UP,
        //    WALK_RIGHT,
        //    WALK_DOWN,
        //    WALK_LEFT
        //}
        private Animation[] animations;
        private Bitmap image;
        public float posX;
        public float posY;
        private float prevPosX;
        private float prevPosY;
        private float Velocity;
        private int CurrentAnimation;
        private int Faceing;
        public Player(float posX, float posY, float Velocity, Bitmap SpriteSheet, int Faceing = 0)
        {
            this.posX = posX;
            this.posY = posY;
            this.Velocity = Velocity;
            this.Faceing = Faceing;
            image = new Bitmap(SpriteSheet);
            animations = AnimationManager.CreateAnimations(SpriteSheet, 8, 10, new int[] { 3, 3, 1, 3, 10, 10, 10, 10 });
            List<float[]> l = new List<float[]>()
            {
                new float[] { 2000f, 100f, 100f },
                new float[] { 2000f, 100f, 100f},
                new float[] { },
                new float[] { 2000f, 100f, 100f},
                new float[] { },
                new float[] { },
                new float[] { },
                new float[] { }
            };
            AnimationManager.SetAnimationsInterval(animations, l);
            CurrentAnimation = 1;
            animations[CurrentAnimation].AnimationState(true);
        }
        private void Controls()
        {
            if (Input.KeyPressed(Keys.Right))
            {
                posX += Velocity;
                Faceing = 3;
            }
            if (Input.KeyPressed(Keys.Left))
            {
                posX -= Velocity;
                Faceing = 1;
            }
            if (Input.KeyPressed(Keys.Up))
            {
                posY -= Velocity;
                Faceing = 2;
            }
            if (Input.KeyPressed(Keys.Down))
            {
                posY += Velocity;
                Faceing = 0;
            }
        }
        private void AnimationsPanel()
        {
            if (posX - prevPosX < 0) CurrentAnimation = 5;
            if (posX - prevPosX > 0) CurrentAnimation = 7;
            if (posY - prevPosY < 0) CurrentAnimation = 6;
            if (posY - prevPosY > 0) CurrentAnimation = 4;
            if (posY == prevPosY && posX == prevPosX) CurrentAnimation = Faceing;
            prevPosX = posX;
            prevPosY = posY;
            for (int i = 0; i < animations.Length; i++)
            {
                if (CurrentAnimation == i) animations[i].AnimationState(true);
                else animations[i].AnimationState(false);
            }
        }
        public Bitmap Render(Bitmap b)
        {
            Controls();
            AnimationsPanel();

            if (posX > b.Width + 50) posX = -50;
            if (posX < -50) posX = b.Width + 50;
            if (posY > b.Height + 50) posY = -50;
            if (posY < -50) posY = b.Height + 50;

            b = animations[CurrentAnimation].Animate(b, posX, posY);
            return b;
        }
    }
}
