using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Runner
{
    class Input
    {
        //Hashtable is just a data type that stores all the keys on the keyboard and
        //allocate for each on a value true or false, true if it's pressed or false if not
        private static Hashtable KB = new Hashtable();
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
