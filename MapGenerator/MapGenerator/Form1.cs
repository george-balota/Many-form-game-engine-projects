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

namespace MapGenerator
{
    public partial class Form1 : Form
    {
        Bitmap bCanvas;
        Graphics gCanvas;
        Map map;
        Room current;
        int indexmap;
        public Form1()
        {
            InitializeComponent();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            gCanvas = Graphics.FromImage(bCanvas);
            map = new Map(bCanvas.Width / 2, bCanvas.Height / 2);
            //bCanvas = map.Render(bCanvas);
            Canvas.Image = bCanvas;
        }
        private void Generate_Click(object sender, EventArgs e)
        {
            gCanvas.Clear(Color.Black);
            map = new Map(bCanvas.Width / 2, bCanvas.Height / 2);
            map.Generate();
            bCanvas = map.RenderMinimap(bCanvas);
            bCanvas = map.RenderRaw(bCanvas);
            //bCanvas.Save("../../Output/map" + indexmap + ".png", System.Drawing.Imaging.ImageFormat.Png);
            indexmap++;
            current = map.rooms[0];
            //gCanvas.Clear(Color.Black);
            //map.Generate();
            //bCanvas = map.Render(bCanvas);
            Canvas.Image = bCanvas;
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            gCanvas.Clear(Color.Black);
            bCanvas = map.RenderRaw(bCanvas);
            if (e.KeyCode == Keys.W) 
            {
                if(current.vn != null)
                {
                    current = current.vn;
                }
            }
            if (e.KeyCode == Keys.S)
            {
                if (current.vs != null)
                {
                    current = current.vs;
                }
            }
            if (e.KeyCode == Keys.A)
            {
                if (current.vw != null)
                {
                    current = current.vw;
                }
            }
            if (e.KeyCode == Keys.D)
            {
                if (current.ve != null)
                {
                    current = current.ve;
                }
            }
            gCanvas.FillEllipse(Brushes.Red, current.posx - 10, current.posy - 10, 20, 20);
            Debug.WriteLine("key");
            Canvas.Image = bCanvas;
        }
    }
}
