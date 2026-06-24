using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Boids
{
    public partial class Form1 : Form
    {
        Random r = new Random();
        Bitmap bCanvas;
        Graphics gCanvas;
        List<Boid> boids;
        int boidscount = 100;
        public Form1()
        {
            InitializeComponent();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            gCanvas = Graphics.FromImage(bCanvas);
            boids = new List<Boid>();
            for (int i = 0; i < boidscount; i++)
            {
                float px = r.Next(bCanvas.Width);
                float py = r.Next(bCanvas.Height);
                float ang = (float)r.NextDouble() * 2f * 3.14159f;
                boids.Add(new Boid(px, py, ang));
            }
            int edgew = (int)((bCanvas.Width * 2f) / 40f);
            int edgeh = (int)((bCanvas.Height * 2f) / 40f);
            for (int i = 0; i < edgew; i++)
            {
                if (i < edgew / 2) boids.Add(new Boid(i * 40, -20, 0f, true));
                else boids.Add(new Boid((i - edgew / 2) * 40, bCanvas.Height + 20, 0f, true));
            }
            for (int i = 0; i < edgeh + 1; i++)
            {
                if (i < edgeh / 2) boids.Add(new Boid(-20, i * 40, 0f, true));
                else boids.Add(new Boid(bCanvas.Width + 20, (i - edgeh / 2) * 40, 0f, true));
            }
        }

        private void Update(object sender, EventArgs e)
        {
            gCanvas.Clear(Color.Black);
            for (int i = 0; i < boids.Count; i++)
            {
                Vector general = new Vector();
                if (!boids[i].dummy)
                {
                    for (int j = 0; j < boids.Count; j++)
                    {
                        if (i != j)
                        {
                            if ((boids[i].pos - boids[j].pos).Magnitude() < 100f)
                            {
                                if (boids[i].vel.Dot((boids[i].pos - boids[j].pos).Normalize()) < 0f)
                                {
                                    if (!boids[j].dummy) general = general + boids[j].vel * 0.05f;
                                    general = general + (boids[i].pos - boids[j].pos).Normalize() * 0.1f;
                                    if (!boids[j].dummy) general = general - (boids[i].pos - boids[j].pos).Normalize() * 0.05f;
                                    //gCanvas.DrawLine(Pens.Red, boids[i].pos.x, boids[i].pos.y, boids[j].pos.x, boids[j].pos.y);
                                }
                            }
                        }
                    }
                }
                boids[i].vel = (boids[i].vel + general).Normalize();
                bCanvas = boids[i].Render(bCanvas);
            }
            Debug.WriteLine(boids.Count);
            Canvas.Image = bCanvas;
        }
        private void Canvas_Click(object sender, EventArgs e)
        {
            PointF m = PointToClient(MousePosition);
            boids.Add(new Boid(m.X, m.Y, 0f, true));
        }
    }
}
