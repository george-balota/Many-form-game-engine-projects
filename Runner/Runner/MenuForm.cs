using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Runner
{
    public partial class MenuForm : Form
    {
        public static bool level1, level2, level3, level4;
        public static string levelDesign;
        public MenuForm()
        {
            InitializeComponent();

            //centre the application (form) on the screen
            CenterToScreen();

            SetThings();
        }

        private void SetThings()
        {
            //Place the buttons on the menu in the right spot
            LevelButton.Location = new Point(Canvas.Width / 2 - LevelButton.Width / 2, 2 * Canvas.Height / 3 - LevelButton.Height / 2);
            StartButton.Location = new Point(Canvas.Width / 2 - StartButton.Width / 2, 2 * Canvas.Height / 3 - StartButton.Height / 2 - 80);
            QuitButton.Location = new Point(Canvas.Width / 2 - QuitButton.Width / 2, 2 * Canvas.Height / 3 - QuitButton.Height / 2 + 80);

            Level1.Location = new Point(LevelButton.Location.X - 10, LevelButton.Location.Y);
            Level2.Location = new Point(LevelButton.Location.X + Level2.Width - 10, LevelButton.Location.Y);
            Level3.Location = new Point(LevelButton.Location.X - 10, LevelButton.Location.Y + LevelButton.Height - Level3.Height);
            Level4.Location = new Point(LevelButton.Location.X + Level4.Width - 10, LevelButton.Location.Y + LevelButton.Height - Level4.Height);

            level1 = true;
        }

        //when button Start is pressed load the game form
        private void StartButton_Click(object sender, EventArgs e)
        {
            PrepareLevel();
            this.Hide();
            new GameForm().Show();
        }
        
        private void LevelButton_Click(object sender, EventArgs e)
        {
            LevelButton.Visible = false;
            Level1.Visible = Level2.Visible = Level3.Visible = Level4.Visible = true;
        }

        //when quit is pressed exit the app
        private void QuitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //when the form is closed exit the app
        private void MenuForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Level1_Click(object sender, EventArgs e)
        {
            level1 = true;
            level2 = level3 = level4 = false;
            LevelButton.Visible = true;
            Level1.Visible = Level2.Visible = Level3.Visible = Level4.Visible = false;
        }

        private void Level2_Click(object sender, EventArgs e)
        {
            level2 = true;
            level1 = level3 = level4 = false;
            LevelButton.Visible = true;
            Level1.Visible = Level2.Visible = Level3.Visible = Level4.Visible = false;
        }

        private void Level3_Click(object sender, EventArgs e)
        {
            level3 = true;
            level2 = level1 = level4 = false;
            LevelButton.Visible = true;
            Level1.Visible = Level2.Visible = Level3.Visible = Level4.Visible = false;
        }

        private void Level4_Click(object sender, EventArgs e)
        {
            level4 = true;
            level2 = level3 = level1 = false;
            LevelButton.Visible = true;
            Level1.Visible = Level2.Visible = Level3.Visible = Level4.Visible = false;
        }

        //level editor
        private void PrepareLevel()
        {
            if (level1)
            {
                levelDesign += ".......b....................xxbxx.......";
                levelDesign += ".......x....................x...x.......";
                levelDesign += "......xxx...x....s......................";
                levelDesign += ".......x....x...........x...............";
                levelDesign += "x...........x........xx.x........s......";
                levelDesign += "x...s.......r...........x.....x.b.......";
                levelDesign += "b...........x.................x.x.....b.";
                levelDesign += "x.......s...xbx..xx.xbx...............x.";
                levelDesign += "x.................x.....x.............b.";
                levelDesign += "x.................b.....r.xxxxxrbxxxxxx.";
                levelDesign += "r.................x.....x.............r.";
                levelDesign += "x.....x.....xx......xrx...............x.";
                levelDesign += ".....xxx....xx.............x..x.......x.";
                levelDesign += "......r....................xbrx.......r.";
                levelDesign += "...........................x..x.......x.";
                levelDesign += "............s....xxxbxxx.......s......b.";
                levelDesign += "......s.........x...b...x.......x.....x.";
                levelDesign += "................rr.....rr.......r.....x.";
                levelDesign += "....xxrxx.......................x.......";
                levelDesign += "....x...x...........x..xx...............";
                levelDesign += "...................b..r...s....s........";
                levelDesign += "xbxxx...x....s....x..x..................";
                levelDesign += "....xxrxx......................xxx......";
                levelDesign += "...........x.x.......x...x......r.....xx";
                levelDesign += "...........b.b.......xxrxx............xs";
            }
            if (level2)
            {
                levelDesign += "........................................";
                levelDesign += ".xrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxbxx.";
                levelDesign += ".x......................................";
                levelDesign += ".x.xrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxx.";
                levelDesign += ".x.x..................................x.";
                levelDesign += ".x.x.xrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxx.x.";
                levelDesign += ".x.x.x..............................x.x.";
                levelDesign += ".x.x.x.xrxbxrxbxrxbxrxbxrxbxrxbxrxx.x.x.";
                levelDesign += ".x.x.x.x..........................x.x.x.";
                levelDesign += ".x...x.x.xrxbxrxbxrxbxrxbxrxbxrxx.x...x.";
                levelDesign += ".x.x.x...x........................x.x.x.";
                levelDesign += ".x.x.x.x.x.xrxbxrxbxrxbxrxbxrxx.x.x.x.x.";
                levelDesign += "...x...x...x.s...s...s...s...s..x...x...";
                levelDesign += ".x.x.x.x.x.xs.s.s.s.s.s.s.s.s.x.x.x.x.x.";
                levelDesign += ".x.x.x...x.s...s...s...s...s..x...x.x.x.";
                levelDesign += ".x...x.x.xrxbxrxbxrxbxrxbxrxbxx.x.x...x.";
                levelDesign += ".x.x.x.x........................x.x.x.x.";
                levelDesign += ".x.x.x.xrxbxrxbxrxbxrxbxrxbxrxbxx.x.x.x.";
                levelDesign += ".x.x.x............................x.x.x.";
                levelDesign += ".x.x.xrxbxrxbxrxbxrxbxrxbxrxbxrxbxx.x.x.";
                levelDesign += ".x.x................................x.x.";
                levelDesign += ".x.xrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxbxx.x.";
                levelDesign += ".x....................................x.";
                levelDesign += ".xrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxbxrxbxx.";
                levelDesign += "........................................";
            }
            if (level3)
            {
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += ".........x........x.xx........x......s..";
                levelDesign += "..xx.....x........x.x.........xxx....x..";
                levelDesign += "..x......xxxx.sxxxx...........x......x..";
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += "..x......x.........s..........xx.....x..";
                levelDesign += "..x...xxxx........x.xxx.......x......x..";
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += "..x......x........x.x......xxxx......x..";
                levelDesign += "..x......x.....xxxx...........x......x..";
                levelDesign += "..x......xs.......x.x.........x......x..";
                levelDesign += "..................x.x...................";
                levelDesign += "..x......xs.......x.x.........x......x..";
                levelDesign += "..x......x..........x.........x......x..";
                levelDesign += "..x......x........x.xxxxs.....x......x..";
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += "..xxxxs.sx........x.x.........xxxs...x..";
                levelDesign += "..x......x.........s..........x......x..";
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += "..x......xx.........xxxxx.xxxxx......x..";
                levelDesign += "..x......x........x.x.........x......x..";
                levelDesign += "..s......x........x.x.........xx........";
                levelDesign += "..x......x........x.x.........x......x..";
            }
            if (level4)
            {
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
                levelDesign += "........................................";
            }
        }
    }
}
