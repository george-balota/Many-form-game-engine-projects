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
    public partial class Help : Form
    {
        public Help()
        {
            InitializeComponent();
            CenterToScreen();
            TextLabel.Parent = Canvas;
            TextLabel.BackColor = Color.Black;
            TextLabel.ForeColor = Color.White;
            PicLabel.Parent = Canvas;
            PicLabel.BackColor = Color.Black;
            PicLabel.ForeColor = Color.White;
            TextLabel.Text = "- Right Click and drag the mouse in order to rotate the RubikCube.\n";
            TextLabel.Text += "- The cube has 6 faces indexed as Front(F), Right(R), Up(U), Left(L), Back(B) and Down(D).\n";
            TextLabel.Text += "  Each face can be rotated by pressing the key on the keyboard corresponding to the first letter of each face.\n";
            TextLabel.Text += "  The normal rotations are clockwise, but you can also make the counterclockwise rotations (F', R', U', L', B', D')\n";
            TextLabel.Text += "  by pressing the corresponding key to the face and Shift\n";
            PicLabel.Text = "See the rotations below:\nClockWise                                                      CounterClockWise";
        }
    }
}
