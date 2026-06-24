using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LorenzAttractor
{
    class Input
    {
        private static readonly Hashtable kb_prev = new Hashtable();
        private static readonly Hashtable kb_now = new Hashtable();
        public static bool KeyPressed(Keys key)
        {
            if (kb_now[key] != null)
            {
                if (!(bool)kb_prev[key])
                {
                    kb_prev[key] = (bool)kb_now[key];
                    return (bool)kb_now[key];
                }
                else
                {
                    kb_prev[key] = (bool)kb_now[key];
                    return false;
                }
            }
            else return false;
        }
        public static bool KeyReleased(Keys key)
        {
            if (kb_now[key] != null)
            {
                if ((bool)kb_prev[key])
                {
                    kb_prev[key] = (bool)kb_now[key];
                    return !(bool)kb_now[key];
                }
                else
                {
                    kb_prev[key] = (bool)kb_now[key];
                    return false;
                }
            }
            else return false;
        }
        public static bool KeyHeld(Keys key)
        {
            if (kb_now[key] == null) return false;
            return (bool)kb_now[key];
        }
        public static void ChangeState(Keys key, bool state)
        {
            kb_now[key] = state;
            if (kb_prev[key] == null) kb_prev[key] = false;
        }
    }
}
