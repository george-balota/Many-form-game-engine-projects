using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arnold_sMap
{
    public partial class Form1 : Form
    {
        Bitmap bCanvas, imgorig, img;
        Graphics g;
        int IterateCount;
        bool canGo;
        public Form1()
        {
            InitializeComponent();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            g = Graphics.FromImage(bCanvas);
            imgorig = new Bitmap(Properties.Resources.bluerose, new Size(200, 200));
            img = new Bitmap(Properties.Resources.bluerose, new Size(200, 200));
        }

        private void Canvas_Click(object sender, EventArgs e)
        {
            if (IterateCount == 0) canGo = true;
        }

        private void Iterate()
        {
            Bitmap temp = new Bitmap(img.Width, img.Height);
            for (int x = 0; x < img.Width; x++)
            {
                for (int y = 0; y < img.Height; y++)
                {
                    temp.SetPixel((2 * x + y) % img.Width, (x + y) % img.Height, img.GetPixel(x, y));
                }
            }
            img = temp;
            IterateCount++;
            if(IterateCount==150)
            {
                canGo = false;
                IterateCount = 0;
            }
        }
        private void Update(object sender, EventArgs e)
        {
            g.Clear(Color.Black);
            g.DrawImage(imgorig, 0, 0);
            g.DrawImage(img, imgorig.Width, 0);
            if(canGo) Iterate();
            try { ActiveForm.Text = "IterateCount: " + IterateCount; }
            catch { }
            Canvas.Image = bCanvas;
        }
    }
}
