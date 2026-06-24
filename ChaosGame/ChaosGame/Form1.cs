using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChaosGame
{
    public partial class Window : Form
    {
        Random random = new Random();
        int x, y, index, timer, Timer;
        int[] points = new int[6];
        int[,] matrix;
        bool isSet;
        public Window()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            //FormBorderStyle = FormBorderStyle.None;
            Time.Tick += Update;
            Time.Start();
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            if (isSet)
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        if (matrix[i, j] == 1) canvas.FillRectangle(Brushes.White, i, j, 1, 1);
                        if (matrix[i, j] == 2) canvas.FillRectangle(Brushes.OrangeRed, i, j, 1, 1);
                        if (matrix[i, j] == 3) canvas.FillRectangle(Brushes.Yellow, i, j, 1, 1);
                        if (matrix[i, j] == 4) canvas.FillRectangle(Brushes.GreenYellow, i, j, 1, 1);
                    }
                }
            }
        }

        private void Update(object sender, EventArgs e)
        {
            timer++;
            Canvas.Invalidate();
            SetThings();
            Lerp();
            if (timer % 100 == 0) 
            {
                SetPoints();
                Timer++;
                if (Timer % 5 == 0) isSet = false;
            }
        }

        private void SetPoints()
        {
            for (int i = 0; i < points.Length; i = i + 2)
            {
                points[i] = random.Next(matrix.GetLength(0));
                points[i + 1] = random.Next(matrix.GetLength(1));
                matrix[points[i], points[i + 1]] = 1;
            }
            x = random.Next(matrix.GetLength(0));
            y = random.Next(matrix.GetLength(1));
            matrix[x, y] = 1;
        }

        private void SetThings()
        {
            if (isSet == false) 
            {
                matrix = new int[Canvas.Width, Canvas.Height];
                SetPoints();
                isSet = true;
            }
        }

        private void Lerp()
        {
            for (int i = 1; i <= 1000; i++)
            {
                index = random.Next(points.Length / 2) * 2;
                x = (points[index] + x) / 2;
                y = (points[index + 1] + y) / 2;
                if (index == 0) matrix[x, y] = 2;
                if (index == 2) matrix[x, y] = 3;
                if (index == 4) matrix[x, y] = 4;
            }
        }
    }
}
