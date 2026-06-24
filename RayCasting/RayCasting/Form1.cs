using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RayCasting
{
    public partial class Form1 : Form
    {
        Bitmap bitmap;
        Graphics bm;
        List<Object> lines;
        Capsule cap;
        PointF mouse;
        float width, height;
        float moveSpeed, rotateSpeed;
        public Form1()
        {
            InitializeComponent();
            CenterToScreen();
            Start();
        }

        private void Start()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);

            moveSpeed = 5.0f;
            rotateSpeed = 0.05f;
            width = bitmap.Width * 0.5f;
            height = bitmap.Height;

            lines = new List<Object>();
            lines.Add(new Object(0, 0, 0, height - 1));
            lines.Add(new Object(0, 0, width - 1, 0));
            lines.Add(new Object(width - 1, height - 1, width - 1, 0));
            lines.Add(new Object(width - 1, height - 1, 0, height - 1));
            Object temp = new Object(0, 0, 0, 0);
            lines = temp.Rectangle(lines, 100, 100, 120, 100, 120, 400, 100, 400);
            lines = temp.Rectangle(lines, 300, 100, 300, 80, 400, 80, 400, 100);
            lines = temp.Rectangle(lines, 200, 300, 200, 280, 400, 280, 400, 300);
            lines = temp.Rectangle(lines, 600, 300, 620, 300, 620, 450, 600, 450);
            cap = new Capsule(width * 0.5f, height * 0.5f);
        }

        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Black);
            for (int i = 0; i < lines.Count; i++)
                bitmap = lines[i].Show(bitmap);
            bitmap = cap.Show(bitmap, lines);
            bitmap = cap.RenderView(bitmap, width);
            if (Input.KeyPressed(Keys.Right)) cap.SetDirectionOfView(rotateSpeed);
            if (Input.KeyPressed(Keys.Left)) cap.SetDirectionOfView(-rotateSpeed);
            if (Input.KeyPressed(Keys.Up)) cap.SetPosition(true, moveSpeed);
            if (Input.KeyPressed(Keys.Down)) cap.SetPosition(true, -moveSpeed);
            //if (Input.KeyPressed(Keys.D)) cap.SetPosition(false, moveSpeed);
            //if (Input.KeyPressed(Keys.A)) cap.SetPosition(false, -moveSpeed);
            Canvas.Image = bitmap;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }
    }
}
