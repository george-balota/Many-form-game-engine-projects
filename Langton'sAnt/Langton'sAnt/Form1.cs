using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Langton_sAnt
{
    public partial class Window : Form
    {
        Random random = new Random();
        enum Direction { up,right,down,left }
        Direction direction;
        int[,] grid;
        int width, height, size;
        Point ant;
        public Window()
        {
            InitializeComponent();
            SetThings();
            Time.Start();
        }

        private void SetThings()
        {
            size = 5;
            width = Canvas.Width / size;
            height = Canvas.Height / size;
            grid = new int[width, height];
            ant.X = random.Next(width);
            ant.Y = random.Next(height);
            direction = Direction.left;
        }

        private void HitEdges()
        {
            if (ant.X < 0) ant.X = width - 1;
            if (ant.X > width - 1) ant.X = 0;
            if (ant.Y < 0) ant.Y = height - 1;
            if (ant.Y > height - 1) ant.Y = 0;
        }

        private void MoveAnt()
        {
            for (int i = 0; i < 100; i++)
            {
                if (grid[ant.X, ant.Y] == 0)
                {
                    grid[ant.X, ant.Y] = 1;
                    if (direction == Direction.up) { direction = Direction.right; ant.X++; }
                    else if (direction == Direction.right) { direction = Direction.down; ant.Y++; }
                    else if (direction == Direction.down) { direction = Direction.left; ant.X--; }
                    else if (direction == Direction.left) { direction = Direction.up; ant.Y--; }
                    HitEdges();
                }
                else if (grid[ant.X, ant.Y] == 1)
                {
                    grid[ant.X, ant.Y] = 0;
                    if (direction == Direction.up) { direction = Direction.left; ant.X--; }
                    else if (direction == Direction.right) { direction = Direction.up; ant.Y--; }
                    else if (direction == Direction.down) { direction = Direction.right; ant.X++; }
                    else if (direction == Direction.left) { direction = Direction.down; ant.Y++; }
                    HitEdges();
                }
            }
        }

        private void Update(object sender, EventArgs e)
        {
            Canvas.Invalidate();
            MoveAnt();
            FPS.Text = CalculateFrameRate().ToString();
        }

        private void Drawing(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            for (int i = 0; i < width; i++) 
            {
                for (int j = 0; j < height; j++) 
                {
                    if (grid[i, j] == 1) canvas.FillRectangle(Brushes.Black, i * size, j * size, size, size);
                    if (i==ant.X && j==ant.Y) canvas.FillRectangle(Brushes.Red, i * size, j * size, size, size);
                }
            }
        }

        int lastTick, lastFrameRate, frameRate;
        private int CalculateFrameRate()
        {
            if (Environment.TickCount - lastTick >= 1000) 
            {
                lastFrameRate = frameRate;
                frameRate = 0;
                lastTick = Environment.TickCount;
            }
            frameRate++;
            return lastFrameRate;
        }
    }
}
