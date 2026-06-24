using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy
{
    class Input
    {
        private static readonly Hashtable KB = new Hashtable();
        public static bool KeyPressed(Keys key)
        {
            if (KB[key] == null) return false;
            return (bool)KB[key];
        }
        public static void ChangeState(Keys key, bool state)
        {
            KB[key] = state;
        }
    }
}
