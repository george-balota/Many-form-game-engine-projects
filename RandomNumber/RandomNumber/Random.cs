using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomNumber
{
    class Randome
    {
        long t;
        public int Rand()
        {
            long time = t + DateTimeOffset.Now.ToUnixTimeMilliseconds();
            long mili = time % 1000;
            t = (time / 1000) * mili;
            return (int)(t % int.MaxValue);
        }
    }
}
