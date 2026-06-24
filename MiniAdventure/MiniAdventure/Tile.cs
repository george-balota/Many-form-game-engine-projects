using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniAdventure
{
    public class Tile
    {
        public Vector size;
        public Vector spriteId;
        public bool solid;
        public Tile(Vector size, Vector spriteId, bool solid)
        {
            this.size = size;
            this.spriteId = spriteId;
            this.solid = solid;
        }
        public void Render(FormGameEngine fge, Vector wpos, Camera camera, Sprite sprite)
        {
            Vector spos = (wpos.IntVals() - camera.pos) * camera.zoom;
            if (spriteId == null)
            {
                fge.FillRectangle(spos, (size * camera.zoom).CeilVals(), Pixel.Red);
                fge.DrawRectangle(spos, (size * camera.zoom).CeilVals(), Pixel.Magenta);
            }
            else
            {
                spos.FloorVals();
                Vector ssize = (size * camera.zoom).CeilVals();
                Vector sspos = spriteId * size;
                fge.DrawPartialResizedSprite(sprite, spos, ssize, sspos.ix, sspos.iy, size.ix, size.iy);
                //fge.DrawString(0, 0, spos + "", Pixel.White, 1);
            }
        }
    }
}
