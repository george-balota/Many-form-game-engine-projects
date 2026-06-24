using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDungeon
{
    public class World
    {
        public Vector size;
        readonly List<Cell> cells;
        bool[] visible;
        public World(int w, int h)
        {
            size = new Vector(w, h);
            cells = new List<Cell>();
            visible = new bool[6];
            for (int i = 0; i < w * h; i++)
            {
                cells.Add(new Cell());
            }
        }
        public Cell GetCell(int x, int y)
        {
            if (x >= 0 && x < size.x && y >= 0 && y < size.y) 
                return cells[y * (int)size.x + x];
            return null;
        }
        public List<Vector> CreateCube(int cx, int cy, Camera camera, Vector screen)
        {
            List<Vector> cube = new List<Vector>();
            cube.Add(new Vector(0, 0, 0));
            cube.Add(new Vector(camera.zoom, 0, 0));
            cube.Add(new Vector(camera.zoom, -camera.zoom, 0));
            cube.Add(new Vector(0, -camera.zoom, 0));
            cube.Add(new Vector(0, 0, camera.zoom));
            cube.Add(new Vector(camera.zoom, 0, camera.zoom));
            cube.Add(new Vector(camera.zoom, -camera.zoom, camera.zoom));
            cube.Add(new Vector(0, -camera.zoom, camera.zoom));

            for (int i = 0; i < 8; i++)
            {
                cube[i].x += (cx * camera.zoom - camera.pos.x);
                cube[i].y += -camera.pos.y;
                cube[i].z += (cy * camera.zoom - camera.pos.z);
            }

            float s = (float)Math.Sin(camera.angle);
            float c = (float)Math.Cos(camera.angle);
            for (int i = 0; i < 8; i++)
            {
                float nx = cube[i].x * c + cube[i].z * s;
                float ny = cube[i].y;
                float nz = cube[i].x * -s + cube[i].z * c;
                cube[i].x = nx;
                cube[i].y = ny;
                cube[i].z = nz;
            }

            s = (float)Math.Sin(camera.pitch);
            c = (float)Math.Cos(camera.pitch);
            for (int i = 0; i < 8; i++)
            {
                float nx = cube[i].x;
                float ny = cube[i].y * c - cube[i].z * s;
                float nz = cube[i].y * s + cube[i].z * c;
                cube[i].x = nx;
                cube[i].y = ny;
                cube[i].z = nz;
            }

            for (int i = 0; i < 8; i++)
            {
                cube[i].x = cube[i].x + screen.x * 0.5f;
                cube[i].y = cube[i].y + screen.y * 0.5f;
                cube[i].z = cube[i].z;
            }

            return cube;
        }

        public List<Quad> GetFaceQuads(int cx, int cy, Camera camera, Vector screen)
        {
            List<Quad> render = new List<Quad>();
            List<Vector> projCubes = CreateCube(cx, cy, camera, screen);
            Cell workCell = GetCell(cx, cy);

            if (!workCell.wall)
            {
                if (visible[(int)Face.Floor])
                    render.Add(new Quad(projCubes[4], projCubes[5], projCubes[1], projCubes[0], workCell.id[(int)Face.Floor]));
            }
            else
            {
                if (visible[(int)Face.South]) 
                    render.Add(new Quad(projCubes[3], projCubes[2], projCubes[1], projCubes[0], workCell.id[(int)Face.South]));
                if (visible[(int)Face.North]) 
                    render.Add(new Quad(projCubes[6], projCubes[7], projCubes[4], projCubes[5], workCell.id[(int)Face.North]));
                if (visible[(int)Face.East]) 
                    render.Add(new Quad(projCubes[7], projCubes[3], projCubes[0], projCubes[4], workCell.id[(int)Face.East]));
                if (visible[(int)Face.West]) 
                    render.Add(new Quad(projCubes[2], projCubes[6], projCubes[5], projCubes[1], workCell.id[(int)Face.West]));
                if (visible[(int)Face.Top]) 
                    render.Add(new Quad(projCubes[7], projCubes[6], projCubes[2], projCubes[3], workCell.id[(int)Face.Top]));
            }

            return render;
        }

        public bool CheckNormal(Vector v1, Vector v2, Vector v3)
        {
            Vector a = v2 - v1;
            Vector b = v3 - v1;
            float val = a.x * b.y - a.y * b.x;
            return val > 0;
        }

        public void CalculateVisibleQuads(List<Vector> cube)
        {
            visible[(int)Face.Floor] = CheckNormal(cube[4], cube[0], cube[1]);
            visible[(int)Face.South] = CheckNormal(cube[3], cube[0], cube[1]);
            visible[(int)Face.North] = CheckNormal(cube[6], cube[5], cube[4]);
            visible[(int)Face.East] = CheckNormal(cube[7], cube[4], cube[0]);
            visible[(int)Face.West] = CheckNormal(cube[2], cube[1], cube[5]);
            visible[(int)Face.Top] = CheckNormal(cube[7], cube[3], cube[2]);
        }
    }
}
