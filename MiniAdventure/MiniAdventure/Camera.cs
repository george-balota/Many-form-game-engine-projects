using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniAdventure
{
    public class Camera
    {
        public Vector pos;
        public Vector size;
        public Vector targetPos;
        public float followSpeed;
        public float zoom;
        public float zoomSpeed;

        public Camera(Vector pos, Vector size)
        {
            this.pos = pos.Clone();
            targetPos = pos.Clone();
            this.size = size.Clone();
            followSpeed = 50f;
            zoom = 1f;
            zoomSpeed = 20f;
        }

        public void Follow(Vector v)
        {
            targetPos = v.Clone() - (size / 2) / zoom;
            //pos += (targetPos - pos) * followSpeed * Time.fElapsedTime;
            pos = targetPos.Clone();
        }
    }
}
