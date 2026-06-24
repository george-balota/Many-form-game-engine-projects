using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rubik
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Bitmap background;
        Graphics bm;
        RubikCube rubikcube;
        bool mouseDown, sequence;
        PointF prevmouse, mouse;
        public Window()
        {
            InitializeComponent();
            CenterToScreen();
            Setup();
        }
        private void Setup()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            background = new Bitmap(Properties.Resources.BackGround);
            bm = Graphics.FromImage(bitmap);
            rubikcube = new RubikCube();
            rubikcube.Translate(bitmap.Width * 0.5f, bitmap.Height * 0.5f);
            Canvas.MouseDown += MouseDownEvent;
            Canvas.MouseUp += MouseUpEvent;
        }
        private void MouseUpEvent(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }
        private void MouseDownEvent(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                mouseDown = true;
                prevmouse = PointToClient(MousePosition);
            }
        }
        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.FromArgb(51, 51, 51));
            bm.DrawImage(background, 0, 0);
            rubikcube.Scale();
            rubikcube.Animations();
            bitmap = rubikcube.Render(bitmap);

            if (mouseDown)
            {
                mouse = PointToClient(MousePosition);
                float factor = 2 / (float)bitmap.Height;
                PointF anglem = new PointF((mouse.X - prevmouse.X) * factor, (mouse.Y - prevmouse.Y) * factor);
                rubikcube.RotateMouse(anglem);
                prevmouse = mouse;
            }

            if (!rubikcube.startSequence) sequence = false;
            Canvas.Image = bitmap;
        }
        private void ShowLetters_Click(object sender, EventArgs e)
        {
            rubikcube.showLetters = !rubikcube.showLetters;
        }
        private void ShuffleCube_Click(object sender, EventArgs e)
        {
            if (!sequence)
            {
                sequence = true;
                int[] randmoves = new int[10];
                for (int i = 0; i < randmoves.Length; i++)
                {
                    int dir = random.Next(2);
                    randmoves[i] = random.Next(9) + 1;
                    if (dir == 0) randmoves[i] *= -1;
                }
                rubikcube.CreateMoves(randmoves);
            }
        }
        private void SpeedTrack_Scroll(object sender, EventArgs e)
        {
            rubikcube.speed = SpeedTrack.Value * 0.01f;
        }
        private void HelpButton_Click(object sender, EventArgs e)
        {
            new Help().Show();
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
