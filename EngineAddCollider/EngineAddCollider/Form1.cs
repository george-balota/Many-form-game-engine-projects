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

namespace EngineAddCollider
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ColliderDemo cd = new ColliderDemo();
            cd.Construct(this, 800, 600);
        }
        class ColliderDemo : FormGameEngine
        {
            class Mover
            {
                public Vector pos;
                public float speed;
                public float size;
                public Vector[] points;
                public Mover(float px, float py)
                {
                    pos = new Vector(px, py);
                    size = 80f;
                    speed = 400f;
                    points = new Vector[rnd.Next(3, 10)];
                    for (int i = 0; i < points.Length; i++)
                    {
                        float a = 3.1415926f * 2f / points.Length;
                        points[i] = pos + size * Vector.VectorFromAngle(a * i);
                    }
                }
                public void Controller()
                {
                    Vector m = Input.PlaneMovement();
                    pos += m * speed * Time.fElapsedTime;
                    for (int i = 0; i < points.Length; i++) points[i] += m * speed * Time.fElapsedTime;
                }
                public void Move(Vector v)
                {
                    for (int i = 0; i < points.Length; i++) points[i] += v;
                    pos += v;
                }
                public void Rotate(float angle)
                {
                    for (int i = 0; i < points.Length; i++) points[i].Rotate(angle, pos);
                }
                public void Render(Graphics g)
                {
                    for (int i = 0; i < points.Length; i++)
                        g.DrawLine(Pens.Red, points[i].AsPoint(), points[(i + 1) % points.Length].AsPoint());
                    //PointF[] pts = new PointF[points.Length];
                    //for (int i = 0; i < points.Length; i++)
                    //    pts[i] = points[i].AsPoint();
                    //g.FillPolygon(Brushes.Red, pts);
                }
            }
            Mover mover;
            Mover staticer;
            public ColliderDemo()
            {
                AppName = "ColliderDemo";
            }
            public override void OnUserCreate()
            {
                mover = new Mover(360, 210);
                staticer = new Mover(400, 200);
            }
            public override void OnUserUpdate(float fElapsedTime)
            {
                if (Input.KeyHeld(Keys.E)) mover.Rotate(fElapsedTime);
                if (Input.KeyHeld(Keys.Q)) mover.Rotate(-fElapsedTime);
                if (Input.KeyHeld(Keys.T)) staticer.Rotate(fElapsedTime);
                if (Input.KeyHeld(Keys.R)) staticer.Rotate(-fElapsedTime);
                mover.Controller();
                mover.Move(Utility.CollisionSAT(mover.points, staticer.points));
                gCanvas.Clear(Color.Black);
                mover.Render(gCanvas);
                staticer.Render(gCanvas);
            }
        }
    }
}
