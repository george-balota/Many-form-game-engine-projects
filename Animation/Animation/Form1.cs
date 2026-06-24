using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace Animation
{
    public partial class InitialForm : Form
    {
        Random r = new Random();
        Bitmap bCanvas, bg;
        Graphics g;
        Player link;
        Coin[] coin;
        public InitialForm()
        {
            InitializeComponent();
            CenterToScreen();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            g = Graphics.FromImage(bCanvas);
            Bitmap img = new Bitmap(Properties.Resources.linksprite);
            link = new Player(bCanvas.Width / 2, bCanvas.Height / 2, 4f, img);
            bg = new Bitmap(Properties.Resources.Grass, new Size(bCanvas.Width, bCanvas.Height));
            coin = new Coin[10];
            Bitmap imgc = new Bitmap(Properties.Resources.coin_sprite_animation, new Size(700, 70));
            for (int i = 0; i < coin.Length; i++)
            {
                coin[i] = new Coin(imgc, r.Next(100, bCanvas.Width - 100), r.Next(100, bCanvas.Height - 100));
            }
        }
        
        public void Update(object sender, EventArgs e)
        {
            g.Clear(Color.Black);
            g.DrawImage(bg, 0, 0);
            for (int i = 0; i < coin.Length; i++)
            {
                bCanvas = coin[i].Render(bCanvas);
                if (coin[i].Collision(link)) coin[i].NewLocation(r.Next(100, bCanvas.Width - 100), r.Next(100, bCanvas.Height - 100));
            }
            bCanvas = link.Render(bCanvas);
            Canvas.Image = bCanvas;
        }
        private void InitialForm_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }
        private void InitialForm_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }
    }
}
