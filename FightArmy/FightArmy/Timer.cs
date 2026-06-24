using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FightArmy
{
    static class Timer
    {
        static Stopwatch s;
        static TimeSpan t;
        static double t1;
        static double t2;
        public static float fElapsedTime;
        public static void Start()
        {
            s = new Stopwatch();
            s.Start();
            Reset();
        }
        public static void Reset()
        {
            t = s.Elapsed;
            t1 = t.TotalSeconds;
            fElapsedTime = (float)(t1 - t2);
            t2 = t1;
        }
    }
}
