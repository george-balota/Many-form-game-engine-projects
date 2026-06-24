using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubikCube
{
    class Mesh
    {
        public List<Triangle> tris;
        public Mesh()
        {
            tris = new List<Triangle>();
        }
    }
}
