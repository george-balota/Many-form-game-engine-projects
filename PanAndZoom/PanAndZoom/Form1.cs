using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PanAndZoom
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Graphics bm;
        bool mouseHeld;
        PointF offSet, startPan, mouse, selected;
        PointF mouseAZ;
        float scale;
        public Window()
        {
            InitializeComponent();
            SetUp();
        }

        private void SetUp()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            scale = 1.0f;
            offSet.X = -Canvas.Width / 2;
            offSet.Y = -Canvas.Height / 2;
            ZoomLevel.Parent = Canvas;
            Canvas.MouseDown += MouseEventDown;
            Canvas.MouseUp += MouseEventUp;
        }

        private PointF WorldToScreen(PointF p)
        {
            return new PointF((p.X - offSet.X) * scale, (p.Y - offSet.Y) * scale);
        }

        private PointF ScreenToWorld(PointF p)
        {
            return new PointF(p.X / scale + offSet.X, p.Y / scale + offSet.Y);
        }
        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Transparent);
            ZoomLevel.Text = "Zoom level: " + scale;
            mouse = PointToClient(MousePosition);
            if(mouseHeld)
            {
                offSet.X -= (mouse.X - startPan.X) / scale;
                offSet.Y -= (mouse.Y - startPan.Y) / scale;
                startPan = mouse;
            }
            PointF mouseBZ = ScreenToWorld(mouse);
            if(Input.KeyPressed(Keys.Q)) scale *= 1.1f;
            if (Input.KeyPressed(Keys.E)) scale *= 0.9f;

            mouseAZ = ScreenToWorld(mouse);
            offSet.X += mouseBZ.X - mouseAZ.X;
            offSet.Y += mouseBZ.Y - mouseAZ.Y;

            PointF c;
            float cr;
            c = WorldToScreen(new PointF(selected.X + 0.5f, selected.Y + 0.5f));
            cr = 0.5f * scale;
            bm.FillEllipse(Brushes.Red, c.X - cr / 2, c.Y - cr / 2, cr, cr);


            for (int y = 0; y < 11; y++) 
            {
                PointF start = new PointF(0.0f, y);
                PointF end = new PointF(10.0f, y);
                start = WorldToScreen(start);
                end = WorldToScreen(end);
                bm.DrawLine(Pens.White, start, end);
            }
            for (int x = 0; x < 11; x++)
            {
                PointF start = new PointF(x, 0.0f);
                PointF end = new PointF(x, 10.0f);
                start = WorldToScreen(start);
                end = WorldToScreen(end);
                bm.DrawLine(Pens.White, start, end);
            }
            Canvas.Image = bitmap;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            Input.State(e.KeyCode, true);
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            Input.State(e.KeyCode, false);
        }

        private void MouseEventDown(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right) selected = new Point((int)mouseAZ.X, (int)mouseAZ.Y);
            if (e.Button == MouseButtons.Left)
            {
                startPan = mouse;
                mouseHeld = true;
            }
        }

        private void MouseEventUp(object sender, MouseEventArgs e)
        {
            mouseHeld = false;
        }
    }
}
