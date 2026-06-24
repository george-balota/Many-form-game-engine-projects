using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dungeon
{
    public partial class Form1 : Form
    {
        int nScreenWidth;
        int nScreenHeight;
        int gap;
        float px;
        float py;
        Bitmap bCanvas;
        Graphics gCanvas;

        public Form1()
        {
            InitializeComponent();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            gCanvas = Graphics.FromImage(bCanvas);
            gap = 75;
            nScreenWidth = bCanvas.Width - gap * 2;
            nScreenHeight = bCanvas.Height - gap * 2;

        }
        private void Update(object sender, EventArgs e)
        {
            gCanvas.Clear(Color.Black);
            gCanvas.DrawRectangle(Pens.White, gap, gap, nScreenWidth, nScreenHeight);
            gCanvas.DrawLine(Pens.White, 0, 0, gap, gap);
            gCanvas.DrawLine(Pens.White, bCanvas.Width, 0, bCanvas.Width - gap, gap);
            gCanvas.DrawLine(Pens.White, bCanvas.Width, bCanvas.Height, bCanvas.Width - gap, bCanvas.Height - gap);
            gCanvas.DrawLine(Pens.White, 0, bCanvas.Height, gap, bCanvas.Height - gap);
            Canvas.Image = bCanvas;
        }
    }
}
