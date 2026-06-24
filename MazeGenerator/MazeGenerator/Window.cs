using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeGenerator
{
    public partial class Window : Form
    {
        public static int cellsRowValue, cellsColValue, cellSizeValue, imgIndex;
        public static bool instant;
        int maxWidth = Screen.PrimaryScreen.Bounds.Width, maxHeight = Screen.PrimaryScreen.Bounds.Height;

        private void SetMaxValues_Click(object sender, EventArgs e)
        {
            SetRow.Text = ((maxWidth - 20) / cellSizeValue).ToString();
            SetCol.Text = ((maxHeight - 80) / cellSizeValue).ToString();
        }

        private void Update(object sender, EventArgs e)
        {
            if (SetRow.Text != "") cellsRowValue = Convert.ToInt32(SetRow.Text);
            if (SetCol.Text != "") cellsColValue = Convert.ToInt32(SetCol.Text);
            if (SetCells.Text != "") cellSizeValue = Convert.ToInt32(SetCells.Text);

            if (cellsRowValue * cellSizeValue > maxWidth) SetRow.Text = ((maxWidth - 20) / cellSizeValue).ToString();
            if (cellsColValue * cellSizeValue > maxHeight) SetCol.Text = ((maxHeight - 80) / cellSizeValue).ToString();
        }

        public Window()
        {
            InitializeComponent();
            SetThings();
            Time.Tick += Update;
            Time.Start();
        }

        private void SetThings()
        {
            GoMaze.Location = new Point(Canvas.Width / 2 - GoMaze.Width / 2, Canvas.Height - GoMaze.Height - 5);
            SetCells.Location = new Point(Canvas.Width - SetCells.Width - 10, Canvas.Height / 2 - SetRow.Height / 2 - 40 - GoMaze.Height / 2);
            SetMaxValues.Location = new Point(SetCells.Location.X + SetCells.Width - SetMaxValues.Width, Canvas.Height / 2 - SetRow.Height / 2 - 40 - GoMaze.Height / 2);
            SetRow.Location = new Point(Canvas.Width - SetRow.Width - 10, Canvas.Height / 2 - SetRow.Height / 2 - GoMaze.Height / 2);
            SetCol.Location = new Point(Canvas.Width - SetCol.Width - 10, Canvas.Height / 2 - SetRow.Height / 2 + 40 - GoMaze.Height / 2);
            SetCellsText.Location = new Point(10, SetCells.Location.Y);
            SetRowText.Location = new Point(10, SetRow.Location.Y);
            SetColText.Location = new Point(10, SetCol.Location.Y);
            InstantCheck.Location = new Point(Canvas.Width / 2 - InstantCheck.Width / 2, Canvas.Height - InstantCheck.Height - GoMaze.Height - 5);
        }

        private void GoMaze_Click(object sender, EventArgs e)
        {
            instant = InstantCheck.Checked;
            imgIndex++;
            new Maze().Show();
        }
    }
}
