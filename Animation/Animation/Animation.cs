using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Animation
{
    class Animation
    {
        private Bitmap[] ImageFrames;
        private int FrameCount;
        private int CurrentFrame;
        private float[] TimeBetweenFrames;
        private bool Animating;
        private Stopwatch Time;
        public Animation(Bitmap Image, int FrameCount)
        {
            this.FrameCount = FrameCount;
            TimeBetweenFrames = new float[FrameCount];
            ImageFrames = new Bitmap[FrameCount];
            for (int i = 0; i < FrameCount; i++)
            {
                TimeBetweenFrames[i] = 84f;
                Rectangle area = new Rectangle(i * Image.Width / FrameCount, 0, Image.Width / FrameCount, Image.Height);
                ImageFrames[i] = Image.Clone(area, Image.PixelFormat);
            }
            Time = new Stopwatch();
        }
        public void SetTimeBetweenFramesIntervals(float[] Intervals)
        {
            if (Intervals.Length == 1 && FrameCount > 1)
            {
                for (int i = 0; i < FrameCount; i++)
                    TimeBetweenFrames[i] = Intervals[0];
            }
            else if (Intervals.Length == FrameCount)
            {
                for (int i = 0; i < FrameCount; i++)
                    TimeBetweenFrames[i] = Intervals[i];
            }
        }
        public void AnimationState(bool ChangeState)
        {
            if (ChangeState)
            {
                if (!Animating)
                {
                    Animating = true;
                    Time.Start();
                }
            }
            else
            {
                if (Animating)
                {
                    Animating = false;
                    Time.Reset();
                }
            }
        }

        public Bitmap Animate(Bitmap b, float posX, float posY)
        {
            if(Animating)
            {
                Graphics g = Graphics.FromImage(b);
                TimeSpan ts = Time.Elapsed;
                if (ts.TotalMilliseconds >= TimeBetweenFrames[CurrentFrame])
                {
                    Time.Restart();
                    CurrentFrame++;
                    if (CurrentFrame >= FrameCount) CurrentFrame = 0;
                }
                g.DrawImage(ImageFrames[CurrentFrame], posX - ImageFrames[CurrentFrame].Width * 0.5f, 
                                                       posY - ImageFrames[CurrentFrame].Height * 0.5f);
            }
            return b;
        }
    }
}
