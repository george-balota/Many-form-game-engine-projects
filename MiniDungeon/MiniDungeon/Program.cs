using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniDungeon
{
    class Dungeon : FormGameEngine
    {
        World world;
        Vector tileSize;
        Sprite spriteShet;
        Sprite selected;
        Camera camera;
        Vector cursor;
        Vector tileCursor;
        float cameraAngleTarget;
        public override void OnUserCreate()
        {
            tileCursor = new Vector();
            cursor = new Vector();
            tileSize = new Vector(32, 32);
            world = new World(64, 64);
            for (int y = 0; y < world.size.y; y++)
            {
                for (int x = 0; x < world.size.x; x++)
                {
                    world.GetCell(x, y).wall = false;
                    world.GetCell(x, y).id[(int)Face.Floor] = new Vector(6, 5) * tileSize;
                    world.GetCell(x, y).id[(int)Face.Top] = new Vector(2, 0) * tileSize;
                    world.GetCell(x, y).id[(int)Face.North] = new Vector(0, 0) * tileSize;
                    world.GetCell(x, y).id[(int)Face.South] = new Vector(0, 0) * tileSize;
                    world.GetCell(x, y).id[(int)Face.West] = new Vector(0, 0) * tileSize;
                    world.GetCell(x, y).id[(int)Face.East] = new Vector(0, 0) * tileSize;
                }
            }
            spriteShet = new Sprite("../../sprite32x32.png");
            selected = new Sprite("../../selected.png", 32, 32);
            camera = new Camera();
            camera.pos = new Vector();
            camera.angle = 0f;
            camera.pitch = -1.57f;
            camera.zoom = 40f;
        }

        public override void OnUserUpdate(float fElapsedTime)
        {
            Clear(Pixel.Black);
            if (Input.KeyHeld(Keys.Tab))
            {
                Vector mouse = ScreenMousePos();
                DrawSprite(spriteShet, 0, 0);
                DrawRectangle(tileCursor * tileSize, tileSize, Pixel.Red);
                if (Input.KeyPressed(MouseButtons.Left)) tileCursor = (mouse / tileSize).IntVals();
                return;
            }

            if (Input.KeyHeld(Keys.W)) camera.pitch += 1f * fElapsedTime;
            if (Input.KeyHeld(Keys.S)) camera.pitch -= 1f * fElapsedTime;

            if (Input.KeyHeld(Keys.D)) cameraAngleTarget -= 1f * fElapsedTime;
            if (Input.KeyHeld(Keys.A)) cameraAngleTarget += 1f * fElapsedTime;

            if (Input.KeyHeld(Keys.Q)) camera.zoom += 5f * fElapsedTime;
            if (Input.KeyHeld(Keys.E)) camera.zoom -= 5f * fElapsedTime;

            if (Input.KeyPressed(Keys.NumPad2)) cameraAngleTarget = 3.14159f * 0.0f;
            if (Input.KeyPressed(Keys.NumPad1)) cameraAngleTarget = 3.14159f * 0.25f;
            if (Input.KeyPressed(Keys.NumPad4)) cameraAngleTarget = 3.14159f * 0.5f;
            if (Input.KeyPressed(Keys.NumPad7)) cameraAngleTarget = 3.14159f * 0.75f;
            if (Input.KeyPressed(Keys.NumPad8)) cameraAngleTarget = 3.14159f * 1.0f;
            if (Input.KeyPressed(Keys.NumPad9)) cameraAngleTarget = 3.14159f * 1.25f;
            if (Input.KeyPressed(Keys.NumPad6)) cameraAngleTarget = 3.14159f * 1.5f;
            if (Input.KeyPressed(Keys.NumPad3)) cameraAngleTarget = 3.14159f * 1.75f;

            if (Input.KeyPressed(Keys.D1)) world.GetCell((int)cursor.x, (int)cursor.y).id[(int)Face.North] = (tileCursor * tileSize).IntVals();
            if (Input.KeyPressed(Keys.D2)) world.GetCell((int)cursor.x, (int)cursor.y).id[(int)Face.East] = (tileCursor * tileSize).IntVals();
            if (Input.KeyPressed(Keys.D3)) world.GetCell((int)cursor.x, (int)cursor.y).id[(int)Face.South] = (tileCursor * tileSize).IntVals();
            if (Input.KeyPressed(Keys.D4)) world.GetCell((int)cursor.x, (int)cursor.y).id[(int)Face.West] = (tileCursor * tileSize).IntVals();
            if (Input.KeyPressed(Keys.D5)) world.GetCell((int)cursor.x, (int)cursor.y).id[(int)Face.Floor] = (tileCursor * tileSize).IntVals();
            if (Input.KeyPressed(Keys.D6)) world.GetCell((int)cursor.x, (int)cursor.y).id[(int)Face.Top] = (tileCursor * tileSize).IntVals();

            if (Input.KeyPressed(Keys.Left)) cursor.x--;
            if (Input.KeyPressed(Keys.Right)) cursor.x++;
            if (Input.KeyPressed(Keys.Up)) cursor.y--;
            if (Input.KeyPressed(Keys.Down)) cursor.y++;

            if (Input.KeyPressed(Keys.Space))
            {
                world.GetCell((int)cursor.x, (int)cursor.y).wall = !world.GetCell((int)cursor.x, (int)cursor.y).wall;
            }

            if (cursor.x < 0) cursor.x = 0;
            if (cursor.y < 0) cursor.y = 0;
            if (cursor.x >= world.size.x) cursor.x = world.size.x - 1;
            if (cursor.y >= world.size.y) cursor.y = world.size.y - 1;

            camera.pos = new Vector(cursor.x, 0, cursor.y);
            camera.pos *= camera.zoom;

            camera.angle += (cameraAngleTarget - camera.angle) * 10f * fElapsedTime; 

            world.CalculateVisibleQuads(world.CreateCube(0, 0, camera, ScreenSize()));
            
            List<Quad> quads = new List<Quad>();
            for (int y = 0; y < world.size.y; y++)
            {
                for (int x = 0; x < world.size.x; x++)
                {
                    foreach(Quad quad in world.GetFaceQuads(x, y, camera, ScreenSize()))
                    {
                        if (quad.Visible(ScreenSize()))
                            quads.Add(quad);
                    }
                }
            }

            quads.Sort((a, b) => a.ZValue().CompareTo(b.ZValue()));

            foreach (Quad quad in quads)
            {
                DrawPartialWarpedSprite(spriteShet, quad.points[0], quad.points[1], quad.points[2], quad.points[3], 
                    quad.tile.x, quad.tile.y, tileSize.x, tileSize.y);
            }

            SetPixelMode(PixelMode.Alpha);
            foreach (Quad quad in world.GetFaceQuads((int)cursor.x, (int)cursor.y, camera, ScreenSize()))
            {
                DrawWarpedSprite(selected, quad.points[0], quad.points[1], quad.points[2], quad.points[3]);
            }
            SetPixelMode(PixelMode.Normal);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Dungeon d = new Dungeon();
            d.Construct(600, 400, 2, 2);
        }
    }
}
