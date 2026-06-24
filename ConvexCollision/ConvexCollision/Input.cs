using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConvexCollision
{
    class Input
    {
        private static Hashtable kb = new Hashtable();
        public static bool KeyPressed(Keys key)
        {
            if (kb[key] == null) return false;
            return (bool)kb[key];
        }
        public static void ChangeState(Keys key, bool state)
        {
            kb[key] = state;
        }
    }
}
