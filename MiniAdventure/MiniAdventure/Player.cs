using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniAdventure
{
    public class Player : Creature
    {
        public Player(Vector pos, Vector size) : base(pos, size)
        {
        }

        public override void Update(Map map)
        {
            if (userControl)
                vel += Controls();
            else
            {
                if (follow == null)
                    userControl = true;
            }
            base.Update(map);
        }

        private Vector Controls()
        {
            Vector vn = new Vector();
            if (Input.KeyHeld(Keys.Right))
            {
                vn.x = 1;
            }
            if (Input.KeyHeld(Keys.Left))
            {
                vn.x = -1;
            }
            if (Input.KeyHeld(Keys.Down))
            {
                vn.y = 1;
            }
            if (Input.KeyHeld(Keys.Up))
            {
                vn.y = -1;
            }
            return vn.Normalize();
        }
    }
}
