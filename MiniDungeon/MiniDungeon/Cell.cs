using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDungeon
{
    public class Cell
    {
        public bool wall;
        public Vector[] id;
        public Cell()
        {
            id = new Vector[6];
        }
    }

    public enum Face
    {
        Floor = 0,
        North = 1,
        East = 2,
        South = 3,
        West = 4,
        Top = 5
    }
}
