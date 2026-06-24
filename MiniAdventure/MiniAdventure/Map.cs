using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniAdventure
{
    public class Map
    {
        Random rnd = new Random();
        public Sprite sprite;
        public Vector size;
        public Tile[] tiles;
        public Vector tileSize;
        public Map(int w, int h)
        {
            sprite =  new Sprite("../../terrain.png");
            tileSize = new Vector(32, 32);
            size = new Vector(w, h);
            tiles = new Tile[w * h];
            for (int i = 0; i < tiles.Length; i++)
            {
                if (rnd.NextDouble() < 0.1) tiles[i] = new Tile(tileSize, new Vector(3, 4), true);
                else tiles[i] = new Tile(tileSize, new Vector(0, 5), false);
            }
        }

        public Tile GetTile(float px, float py)
        {
            return tiles[(int)(py / tileSize.y) * (int)size.x + (int)(px / tileSize.x)];
        }

        public Tile GetTile(Vector p) => GetTile(p.x, p.y);

        public void Render(FormGameEngine fge, Camera camera)
        {
            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    if ((tileSize.x * (x + 1) - camera.pos.x) * camera.zoom > 0 &&
                        (tileSize.y * (y + 1) - camera.pos.y) * camera.zoom > 0 &&
                        (tileSize.x * x - camera.pos.x) * camera.zoom < fge.ScreenWidth() &&
                        (tileSize.y * y - camera.pos.y) * camera.zoom < fge.ScreenHeight())
                        tiles[y * size.ix + x].Render(fge, new Vector(x * tileSize.x, y * tileSize.y), camera, sprite);
                }
            }
        }
    }
}
