using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDungeon
{
    public class Quad
    {
        public Vector[] points;
        public Vector tile;
        public Quad(Vector v1, Vector v2, Vector v3, Vector v4, Vector id)
        {
            points = new Vector[] { v1, v2, v3, v4 };
            tile = id;
        }
        public bool Visible(Vector screen)
        {
            for (int i = 0; i < points.Length; i++)
                if (points[i].InsideBounds(0, 0, screen))
                    return true;
            return false;
        }

        public float ZValue()
        {
            float val = (points[0].z + points[1].z + points[2].z + points[3].z) / 4f;
            return val;
        }
    }
}
