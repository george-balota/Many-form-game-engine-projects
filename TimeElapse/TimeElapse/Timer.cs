using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeElapse
{
    class Timer
    {
        readonly Stopwatch s;
        TimeSpan t;
        float t1;
        float t2;
        public float fElapsedTime;
        public Timer()
        {
            s = new Stopwatch();
            s.Start();
            Reset();
        }

        public void Reset()
        {
            t = s.Elapsed;
            t1 = (float)t.TotalSeconds;
            fElapsedTime = t1 - t2;
            t2 = t1;
        }
    }
}
