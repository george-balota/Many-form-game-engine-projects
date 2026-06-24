using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatrixRotation
{
    public partial class Window : Form
    {
        Graphics gr;
        Bitmap bitmap;
        _3DShape cube1, cube2;
        float a, tx, ty, size;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Start()
        {
            size = 100;
            cube1 = new _3DShape(size);
            cube2 = new _3DShape(size);
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            gr = Graphics.FromImage(bitmap);
        }

        private void Update(object sender, EventArgs e)
        {
            gr.Clear(Color.Transparent);
            cube1.Render();
            cube1.Rotate(a, "Y");
            bitmap = cube1.Show(bitmap, size * 2, bitmap.Height / 2);
            cube2.Render();
            cube2.Rotate(a, "XYZ");
            bitmap = cube2.Show(bitmap, bitmap.Width - size * 2, bitmap.Height / 2);
            a += 0.01f;
            Canvas.Image = bitmap;
        }
    }
}
