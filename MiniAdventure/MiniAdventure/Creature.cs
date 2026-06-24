using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniAdventure
{
    public enum AnimationState
    {
        IdleUp,
        IdleRight,
        IdleDown,
        IdleLeft,
        RunUp,
        RunRight,
        RunDown,
        RunLeft
    }
    public class Creature
    {
        public Vector pos;
        public Vector vel;
        public Vector size;
        public float speed;
        public float friction;
        public bool moving;
        public bool solid;
        public bool userControl;
        public Vector follow;
        public Animation[] animations;
        public AnimationState currentAnimation;
        public Creature(Vector pos, Vector size)
        {
            this.pos = pos.Clone();
            this.size = size.Clone();
            vel = new Vector();
            speed = 10f;
            friction = 0.9f;
            animations = new Animation[8];
            currentAnimation = AnimationState.IdleDown;
        }

        public void AddAnimation(Animation animation, AnimationState animationState)
        {
            animations[(int)animationState] = animation.Clone();
        }

        public void MoveToLocation(Vector loc)
        {
            userControl = false;
            follow = loc;
        }

        public virtual void Update(Map map)
        {
            if (follow != null)
            {
                vel += (follow - pos).Normalize();

                if ((follow - pos).Magnitude() <= 1f)
                {
                    follow = null;
                }
            }

            SelectAnimation();

            vel *= friction;
            if (Math.Abs(vel.x) < 0.01f) vel.x = 0f;
            if (Math.Abs(vel.y) < 0.01f) vel.y = 0f;

            Vector nextPos = pos + vel * speed * Time.fElapsedTime;

            if (moving)
            {
                float af = 0.95f;
                if (nextPos.x < 0f)
                {
                    nextPos.x = 0f;
                    vel.x = 0f;
                }
                if (nextPos.y < 0f)
                {
                    nextPos.y = 0f;
                    vel.y = 0;
                }
                if (nextPos.x >= map.size.x * map.tileSize.x - size.x)
                {
                    nextPos.x = map.size.x * map.tileSize.x - size.x - 1f;
                    vel.x = 0f;
                }
                if (nextPos.y >= map.size.y * map.tileSize.y - size.y)
                {
                    nextPos.y = map.size.y * map.tileSize.y - size.y - 1f;
                    vel.y = 0f;
                }

                if (map.GetTile(nextPos.x, pos.y).solid || map.GetTile(nextPos.x, pos.y + af * size.y).solid)
                {
                    nextPos.x = (int)(nextPos.x / map.tileSize.x + 1) * map.tileSize.x;
                    vel.x = 0f;
                }
                if (map.GetTile(nextPos.x + size.x, pos.y).solid || map.GetTile(nextPos.x + size.x, pos.y + af * size.y).solid)
                {
                    nextPos.x = (int)(nextPos.x / map.tileSize.x) * map.tileSize.x + map.tileSize.x - size.x;
                    vel.x = 0f;
                }
                if (map.GetTile(nextPos.x, nextPos.y).solid || map.GetTile(nextPos.x + af * size.x, nextPos.y).solid)
                {
                    nextPos.y = (int)(nextPos.y / map.tileSize.y + 1) * map.tileSize.y;
                    vel.y = 0f;
                }
                if (map.GetTile(nextPos.x, nextPos.y + size.y).solid || map.GetTile(nextPos.x + af * size.x, nextPos.y + size.y).solid)
                {
                    nextPos.y = (int)(nextPos.y / map.tileSize.y) * map.tileSize.y + map.tileSize.y - size.y;
                    vel.y = 0f;
                }
            }

            pos = nextPos;
        }

        private void SelectAnimation()
        {
            if (Math.Abs(vel.x) > Math.Abs(vel.y))
            {
                if (vel.x > 0)
                {
                    currentAnimation = AnimationState.RunRight;
                }
                if (vel.x < 0)
                {
                    currentAnimation = AnimationState.RunLeft;
                }
            }
            else
            {
                if (vel.y > 0)
                {
                    currentAnimation = AnimationState.RunDown;
                }
                if (vel.y < 0)
                {
                    currentAnimation = AnimationState.RunUp;
                }
            }
            if (vel.Magnitude() < 1f)
            {
                moving = false;
                if ((int)currentAnimation >= 4)
                {
                    currentAnimation = (AnimationState)((int)currentAnimation - 4);
                }
            }
            else 
                moving = true;
        }
        
        public void Render(FormGameEngine fge, Vector pos, Camera camera)
        {
            Vector wpos = (pos - camera.pos) * camera.zoom;
            if (animations[(int)currentAnimation] == null)
            {
                fge.FillRectangle(wpos, size * camera.zoom, Pixel.Red);
                fge.DrawRectangle(wpos, size * camera.zoom, Pixel.Magenta);
            }
            else
            {
                wpos.CeilVals();
                Vector ssize = (size * camera.zoom).FloorVals();
                fge.SetPixelMode(PixelMode.Alpha);
                animations[(int)currentAnimation].Animate(fge, wpos, ssize.ix, ssize.iy);
                fge.SetPixelMode(PixelMode.Normal);
            }
        }
    }
}
