using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarbleLifeGame
{
    public partial class Window : Form
    {
        Random random = new Random();
        List<Marble> marbles;
        Bitmap bitmap;
        Graphics bm;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void NewMarbe()
        {
            int size = 10;
            int x = random.Next(size / 2, bitmap.Width - size / 2);
            int y = random.Next(size / 2, bitmap.Height - size / 2);
            int colorIndex = random.Next(4);
            int velx = random.Next(-7, 7);
            int vely = random.Next(-7, 7);
            Marble marble = new Marble(x, y, size, colorIndex, velx, vely);
            marbles.Add(marble);
        }

        private void Start()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            marbles = new List<Marble>();
            for (int i = 0; i < 200; i++) NewMarbe();
        }

        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Transparent);
            for (int i = 0; i < marbles.Count; i++) 
            {
                bitmap = marbles[i].Show(bitmap);
                marbles[i].Move(bitmap);
                marbles[i].Resort(marbles);
            }
            //NewMarbe();
            Canvas.Image = bitmap;
        }
    }
}
