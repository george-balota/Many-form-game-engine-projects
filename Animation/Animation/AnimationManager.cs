using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animation
{
    static class AnimationManager
    {
        public static Animation[] CreateAnimations(Bitmap SpriteSheet, int NumOfAnimations, int MaxNumOfFrames, int[] NumOfFramesPer)
        {
            Animation[] Animations = new Animation[NumOfAnimations];
            for (int i = 0; i < NumOfAnimations; i++)
            {
                Rectangle r = new Rectangle(0, 
                                            SpriteSheet.Height / NumOfAnimations * i, 
                                            SpriteSheet.Width / MaxNumOfFrames * NumOfFramesPer[i],
                                            SpriteSheet.Height / NumOfAnimations);
                Animations[i] = new Animation(SpriteSheet.Clone(r, SpriteSheet.PixelFormat), NumOfFramesPer[i]);
            }
            return Animations;
        }
        public static void SetAnimationsInterval(Animation[] Animations, List<float[]> Intervals)
        {
            for (int i = 0; i < Intervals.Count; i++)
                Animations[i].SetTimeBetweenFramesIntervals(Intervals[i]);
        }
    }
}
