using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MineSweeper
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bomb, flag;
        int width, height, bombs, bombsFirst, cellSize, offSetMenu, timer;
        Button[,] buttons;
        int[,] matrix;
        bool isSet, firstPress, gameEnded;

        public Window()
        {
            InitializeComponent();
        }

        private void Start()
        {
            if (!isSet)
            {
                width = 30;
                height = 16;
                bombs = bombsFirst = 99;
                cellSize = 30;
                offSetMenu = 50;
                timer = 0;

                ActiveForm.Width = width * cellSize + 16;
                ActiveForm.Height = height * cellSize + offSetMenu + 38;
                Restart.Width = 75;

                Restart.Height = MenuBar.Height;
                Restart.Location = new Point(Canvas.Width / 2 - Restart.Width / 2, 0);

                MenuBar.Location = new Point(0, 0);
                MenuBar.Width = Canvas.Width;
                MenuBar.Height = offSetMenu;

                BombsLeft.Location = new Point(0, 0);
                BombsLeft.Parent = MenuBar;

                TimeRound.Location = new Point(Canvas.Width - TimeRound.Width, 0);
                TimeRound.Parent = MenuBar;

                bomb = new Bitmap(new Bitmap(Properties.Resources.Bomb), new Size(cellSize - 5, cellSize - 5));
                flag = new Bitmap(new Bitmap(Properties.Resources.Flag), new Size(cellSize - 5, cellSize - 5));

                buttons = new Button[width, height];
                for (int i = 0; i < buttons.GetLength(0); i++)
                {
                    for (int j = 0; j < buttons.GetLength(1); j++)
                    {
                        buttons[i, j] = new Button();
                        if (i > 9 && j <= 9) buttons[i, j].Name = i + "" + j + " ";
                        else if (i <= 9 && j > 9) buttons[i, j].Name = i + " " + j + "";
                        else if (i <= 9 && j <= 9) buttons[i, j].Name = i + " " + j + " ";
                        else if (i > 9 && j > 9) buttons[i, j].Name = i + "" + j + "";
                        buttons[i, j].Size = new Size(cellSize + 2, cellSize + 2);
                        buttons[i, j].Location = new Point(i * cellSize - 1, j * cellSize + offSetMenu);
                        buttons[i, j].Text = "";
                        buttons[i, j].FlatStyle = FlatStyle.Standard;
                        buttons[i, j].BackColor = Color.White;
                        buttons[i, j].Font = new Font("Sans", cellSize / 2);
                        Canvas.Controls.Add(buttons[i, j]);
                    }
                }
                
                TimerSeconds.Start();
                firstPress = false;
                isSet = true;
            }
        }

        private void PlaceTheBombs(int wrongI, int wrongJ)
        {
            matrix = new int[width, height];
            for (int b = 1; b <= bombsFirst; b++)
            {
                int i, j;
                do
                {
                    i = random.Next(0, width);
                    j = random.Next(0, height);
                } while (matrix[i, j] == -1 || (wrongI == i && wrongJ == j) 
                                            || (wrongI == i - 1 && wrongJ == j - 1)
                                            || (wrongI == i - 1 && wrongJ == j)
                                            || (wrongI == i - 1 && wrongJ == j + 1)
                                            || (wrongI == i && wrongJ == j - 1)
                                            || (wrongI == i && wrongJ == j + 1)
                                            || (wrongI == i + 1 && wrongJ == j - 1)
                                            || (wrongI == i + 1 && wrongJ == j)
                                            || (wrongI == i + 1 && wrongJ == j + 1));
                matrix[i, j] = -1;
            }
            for (int i = 0; i < buttons.GetLength(0); i++)
            {
                for (int j = 0; j < buttons.GetLength(1); j++)
                {
                    if (matrix[i, j] != -1)
                    {
                        int bombsNear = 0;
                        if (j - 1 >= 0) if (matrix[i, j - 1] == -1) bombsNear++;
                        if (j + 1 <= height - 1) if (matrix[i, j + 1] == -1) bombsNear++;
                        if (i - 1 >= 0) if (matrix[i - 1, j] == -1) bombsNear++;
                        if (i - 1 >= 0 && j - 1 >= 0) if (matrix[i - 1, j - 1] == -1) bombsNear++;
                        if (i - 1 >= 0 && j + 1 <= height - 1) if (matrix[i - 1, j + 1] == -1) bombsNear++;
                        if (i + 1 <= width - 1) if (matrix[i + 1, j] == -1) bombsNear++;
                        if (i + 1 <= width - 1 && j - 1 >= 0) if (matrix[i + 1, j - 1] == -1) bombsNear++;
                        if (i + 1 <= width - 1 && j + 1 <= height - 1) if (matrix[i + 1, j + 1] == -1) bombsNear++;
                        matrix[i, j] = bombsNear;
                    }
                }
            }
        }

        private void Pressed()
        {
            int bombsFound = 0;
            for (int i = 0; i < buttons.GetLength(0); i++)
            {
                for (int j = 0; j < buttons.GetLength(1); j++)
                {
                    buttons[i, j].Click += ClickedLeft;
                    
                    if (buttons[i, j].Image == null) buttons[i, j].MouseDown += ClickedRight;
                    if (buttons[i, j].Image == flag) buttons[i, j].MouseDown += ClickedRightAgain;

                    if (buttons[i, j].Image == flag) bombsFound++;
                }
            }
            bombs = bombsFirst - bombsFound;
        }

        private void Restart_Click(object sender, EventArgs e)
        {
            timer = 0;
            for (int i = 0; i < buttons.GetLength(0); i++)
            {
                for (int j = 0; j < buttons.GetLength(1); j++)
                {
                    buttons[i, j].Image = null;
                    buttons[i, j].Text = "";
                    buttons[i, j].FlatStyle = FlatStyle.Standard;
                    buttons[i, j].BackColor = Color.White;
                }
            }
            gameEnded = false;
            firstPress = false;
        }

        private void ChangeButton(int i, int j)
        {
            if (buttons[i, j].FlatStyle != FlatStyle.Flat)
            {
                buttons[i, j].FlatStyle = FlatStyle.Flat;
                buttons[i, j].FlatAppearance.BorderColor = Color.Black;
                buttons[i, j].FlatAppearance.MouseOverBackColor = Color.White;
                buttons[i, j].FlatAppearance.MouseDownBackColor = Color.White;
                buttons[i, j].FlatAppearance.BorderSize = 1;
                if (matrix[i, j] == -1)
                {
                    Lose();
                    buttons[i, j].Image = bomb;
                }
                if (matrix[i, j] != 0)
                {
                    buttons[i, j].Text = matrix[i, j].ToString();
                    if (matrix[i, j] == 1) buttons[i, j].ForeColor = Color.Blue;
                    if (matrix[i, j] == 2) buttons[i, j].ForeColor = Color.Green;
                    if (matrix[i, j] == 3) buttons[i, j].ForeColor = Color.Red;
                    if (matrix[i, j] == 4) buttons[i, j].ForeColor = Color.Purple;
                    if (matrix[i, j] == 5) buttons[i, j].ForeColor = Color.Maroon;
                    if (matrix[i, j] == 6) buttons[i, j].ForeColor = Color.Turquoise;
                    if (matrix[i, j] == 7) buttons[i, j].ForeColor = Color.Black;
                    if (matrix[i, j] == 8) buttons[i, j].ForeColor = Color.Gray;
                    buttons[i, j].Font = new Font(buttons[i, j].Font, FontStyle.Bold);
                }
                else
                {
                    if (i - 1 >= 0 && j - 1 >= 0) ChangeButton(i - 1, j - 1);
                    if (i - 1 >= 0) ChangeButton(i - 1, j);
                    if (i - 1 >= 0 && j + 1 <= height - 1) ChangeButton(i - 1, j + 1);
                    if (j - 1 >= 0) ChangeButton(i, j - 1);
                    if (j + 1 <= height - 1) ChangeButton(i, j + 1);
                    if (i + 1 <= width - 1 && j - 1 >= 0) ChangeButton(i + 1, j - 1);
                    if (i + 1 <= width - 1) ChangeButton(i + 1, j);
                    if (i + 1 <= width - 1 && j + 1 <= height - 1) ChangeButton(i + 1, j + 1);
                }
            }
        }

        private void Lose()
        {
            for (int i = 0; i < buttons.GetLength(0); i++)
            {
                for (int j = 0; j < buttons.GetLength(1); j++)
                {
                    if (matrix[i, j] == -1) ChangeButton(i, j);
                }
            }
            gameEnded = true;
        }

        private void GameWon()
        {
            if (firstPress)
            {
                int sum = 0;
                for (int i = 0; i < buttons.GetLength(0); i++)
                {
                    for (int j = 0; j < buttons.GetLength(1); j++)
                    {
                        if (matrix[i, j] != -1 && buttons[i, j].FlatStyle == FlatStyle.Flat) sum++;
                    }
                }
                if (sum == width * height - bombsFirst)
                {
                    gameEnded = true;
                }
            }
        }

        private void ShowStuff()
        {
            if (timer > 99) TimeRound.Text = "" + timer;
            else if (timer > 9) TimeRound.Text = "0" + timer;
            else TimeRound.Text = "00" + timer;

            if (bombs > 9) BombsLeft.Text = "0" + bombs;
            else BombsLeft.Text = "00" + bombs;
        }

        private void ClickedLeft(object sender, EventArgs e)
        {
            if (gameEnded == false)
            {
                Button thisButton = (Button)sender;
                int i = Convert.ToInt32(thisButton.Name.Substring(0, 2));
                int j = Convert.ToInt32(thisButton.Name.Substring(2, 2));
                if (firstPress == false)
                {
                    PlaceTheBombs(i, j);
                    firstPress = true;
                }
                if (buttons[i, j].Image == null) ChangeButton(i, j);
            }
        }

        private void ClickedRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && gameEnded == false)
            {
                Button thisButton = (Button)sender;
                int i = Convert.ToInt32(thisButton.Name.Substring(0, 2));
                int j = Convert.ToInt32(thisButton.Name.Substring(2, 2));
                if (buttons[i, j].FlatStyle == FlatStyle.Standard)
                {
                    buttons[i, j].Image = flag;
                }
            }
        }

        private void ClickedRightAgain(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && gameEnded == false)
            {
                Button thisButton = (Button)sender;
                int i = Convert.ToInt32(thisButton.Name.Substring(0, 2));
                int j = Convert.ToInt32(thisButton.Name.Substring(2, 2));
                buttons[i, j].Image = null;
            }
        }

        private void Update(object sender, EventArgs e)
        {
            Start();
            Pressed();
            ShowStuff();
            GameWon();
        }

        private void Seconds(object sender, EventArgs e)
        {
            if (firstPress == true && gameEnded == false) timer++;
        }
    }
}
