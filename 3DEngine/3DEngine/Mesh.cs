using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3DEngine
{
    class Mesh
    {
        public List<Triangle> tris;
        public Mesh()
        {
            tris = new List<Triangle>();
        }
		public void LoadFromObjectFile(string pathfile)
		{
			FileRead.ProcessFile(pathfile);
			List<Vector> verts = new List<Vector>();
			while (!FileRead.EndOfFile())
			{
				char first = FileRead.GetNextAsValue();
				if (first == 'v')
				{
					Vector v = new Vector();
					v.x = FileRead.GetNextAsValue();
					v.y = FileRead.GetNextAsValue();
					v.z = FileRead.GetNextAsValue();
					verts.Add(v);
				}
				if (first == 'f')
				{
					int[] f = new int[3];
					f[0] = FileRead.GetNextAsValue();
					f[1] = FileRead.GetNextAsValue();
					f[2] = FileRead.GetNextAsValue();
					tris.Add(new Triangle(verts[f[0] - 1], verts[f[1] - 1], verts[f[2] - 1]));
				}
			}
		}
	}
}
