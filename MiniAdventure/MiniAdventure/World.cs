using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniAdventure
{
    public class World
    {
        public Map map;
        public Camera camera;
        private readonly FormGameEngine fge;

        public World(FormGameEngine fge)
        {
            this.fge = fge;
            camera = new Camera(new Vector(), fge.ScreenSize());
        }

        public void GenerateMap(int w, int h)
        {
            map = new Map(w, h);
        }

        public void RenderMap()
        {
            map.Render(fge, camera);
            UpdateCamera();
        }

        public Vector WorldToScreen(Vector v)
        {
            return (v - camera.pos) * camera.zoom;
        }

        public Vector ScreenToWorld(Vector v)
        {
            return v / camera.zoom + camera.pos;
        }

        public void UpdateCamera()
        {
            if (Input.KeyHeld(MouseButtons.Left))
                camera.pos -= fge.ChangeInScreenMouse() / camera.zoom;

            Vector mbz = ScreenToWorld(fge.ScreenMousePos());
            if (Input.WheelScrollUp()) camera.zoom += camera.zoomSpeed * camera.zoom * Time.fElapsedTime;
            if (Input.WheelScrollDown()) camera.zoom -= camera.zoomSpeed * camera.zoom * Time.fElapsedTime;
            Vector maz = ScreenToWorld(fge.ScreenMousePos());
            camera.pos += mbz - maz;
        }
    }
}
