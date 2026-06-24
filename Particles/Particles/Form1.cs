using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Particles
{
    public partial class Window : Form
    {
        Random random = new Random();
        bool isSet;
        int index;
        int[,] matrix;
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
            var pens = typeof(Brushes).GetProperties(BindingFlags.Static | BindingFlags.Public).Select(p => p.GetValue(null)).OfType<Brush>().ToArray();
            SolidBrush[] colors = 
            {
                new SolidBrush(Color.Red),
                new SolidBrush(Color.Green),
                new SolidBrush(Color.Purple),
                new SolidBrush(Color.Lime),
                new SolidBrush(Color.Yellow),
                new SolidBrush(Color.Blue)
            };
            if (isSet)
            {
                for (int i = 0; i < matrix.GetLength(0); i=i+1)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        index=random.Next(colors.Length);
                        if (index >= pens.Length) index = 0;
                        canvas.FillRectangle(colors[index], i, j, 1, 1);
                    }
                }
            }
        }

        private void Update(object sender, EventArgs e)
        {
            if(isSet==false) Canvas.Invalidate();
            SetThings();
            //Homerd();
        }

        private void Homerd()
        {
            Point mouse = PointToClient(MousePosition);
            for (int i = mouse.X - 20; i <= mouse.X + 20; i++) 
            {
                for (int j = mouse.Y - 20; j <= mouse.Y + 20; j++)
                {
                    if (i >= 0 && i < matrix.GetLength(0) && j >= 0 && j < matrix.GetLength(1)) matrix[i, j] = 1;
                }
            }
        }

        private void SetThings()
        {
            if (isSet == false)
            {
                matrix = new int[Canvas.Width, Canvas.Height];
                isSet = true;
            }
        }
    }
}