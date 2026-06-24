using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConvexCollision
{
    public partial class Window : Form
    {
        static Random random = new Random();
        Bitmap bitmap;
        Graphics bm;
        List<ConvexShape> shapes;
        int indexActiv, mode = 1;
        bool activated;
        public Window()
        {
            InitializeComponent();
            SetUp();
        }

        private void SetUp()
        {
            shapes = new List<ConvexShape>();
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            shapes.Add(new ConvexShape(3, 50.0f, 500, 300));
            shapes.Add(new ConvexShape(4, 80.0f, 400, 200));
            shapes.Add(new ConvexShape(5, 40.0f, 700, 300));
            shapes.Add(new ConvexShape(8, 100.0f, 200, 350));
            shapes[0].active = true;
            TextMode.Parent = Canvas;
        }

        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Transparent);
            foreach (ConvexShape shape in shapes)
            {
                bitmap = shape.Show(bitmap);
                shape.Update();
                if (mode == 1) shape.CollisionSAT(shapes);
                if (mode == 2) shape.CollisionDIAG(shapes);
            }

            if (Input.KeyPressed(Keys.Space) && !activated)
            {
                shapes[indexActiv % shapes.Count].active = false;
                indexActiv++;
                shapes[indexActiv % shapes.Count].active = true;
                activated = true;
            }
            else if (!Input.KeyPressed(Keys.Space)) activated = false;

            if (Input.KeyPressed(Keys.F1)) mode = 1;
            if (Input.KeyPressed(Keys.F2)) mode = 2;

            TextMode.Text = (mode == 1 ? "Separate Axis Theorem Collision" : "Diagonal Intersection Collision") + ":  F1 / F2\nSPACE to switch the shape";

            Canvas.Image = bitmap;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }
    }
}
