using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeGame
{
    public partial class Window : Form
    {
        Random random = new Random();
        int[,] grid, nextGrid;
        int size = 5;
        bool isSet;
        public Window()
        {
            WindowState = FormWindowState.Maximized;
            InitializeComponent();
            Time.Tick += Update;
            Time.Start();
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            if(isSet)
            {
                for (int i = 0; i < grid.GetLength(0); i++)
                {
                    for (int j = 0; j < grid.GetLength(1); j++)
                    {
                        if (grid[i, j] == 1) canvas.FillRectangle(Brushes.White, i * size, j * size, size, size);
                    }
                }
            }
        }

        private void Update(object sender, EventArgs e)
        {
            Canvas.Invalidate();
            SetThings();
            Live();
        }

        private void Live()
        {
            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    if (grid[i, j] == 1 && (Neighbors(i, j) < 2 || Neighbors(i, j) > 3)) nextGrid[i, j] = 0;
                    else if (grid[i, j] == 0 && Neighbors(i, j) == 3) nextGrid[i, j] = 1;
                    else nextGrid[i, j] = grid[i, j];
                }
            }
            for (int i = 0; i < grid.GetLength(0); i++) for (int j = 0; j < grid.GetLength(1); j++) grid[i, j] = nextGrid[i, j];
        }

        private int Neighbors(int x, int y)
        {
            int sum = 0;
            for (int i = -1; i < 2; i++)
            {
                for (int j = -1; j < 2; j++)
                {
                    sum += grid[(x + i + grid.GetLength(0)) % grid.GetLength(0), (y + j + grid.GetLength(1)) % grid.GetLength(1)];
                }
            }
            sum -= grid[x, y];
            return sum;
        }

        private void SetThings()
        {
            if (isSet == false)
            {
                grid = new int[Canvas.Width / size, Canvas.Height / size];
                nextGrid = new int[Canvas.Width / size, Canvas.Height / size];
                for (int i = 0; i < grid.GetLength(0); i++) 
                {
                    for (int j = 0; j < grid.GetLength(1); j++) 
                    {
                        int index = random.Next(2);
                        if (index > 0) grid[i, j] = 0;
                        else grid[i, j] = 1;
                    }
                }
                isSet = true;
            }
        }
    }
}
