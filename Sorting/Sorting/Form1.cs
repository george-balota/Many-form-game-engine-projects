using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sorting
{
    public partial class Window : Form
    {
        Random random = new Random();
        int[] arrayToSort;
        int[] arrayCheck;
        bool isArrayInitialised;
        int timer, steps, size = 1;
        public Window()
        {
            InitializeComponent();
            Time.Tick += Update;
            Time.Start();
        }

        private void Update(object sender, EventArgs e)
        {
            timer++;
            Steps.Text = steps.ToString();
            Canvas.Invalidate();
            InitialiseArray();
            if(timer>100) StartSorting();
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            if (isArrayInitialised)
            {
                Graphics canvas = e.Graphics;
                for (int i = 0; i < arrayToSort.Length; i = i + size + 1)
                {
                    canvas.FillRectangle(Brushes.White, i, arrayToSort[i], size, Canvas.Height);
                }
            }
        }

        private void InitialiseArray()
        {
            if (isArrayInitialised == false) 
            {
                arrayToSort = new int[Canvas.Width];
                arrayCheck = new int[Canvas.Width];
                for (int i = 0; i < arrayCheck.Length; i++) arrayCheck[i] = 0;
                RandomiseArray();
                isArrayInitialised = true;
            }
        }

        private void RandomiseArray()
        {
            int maxValue = Canvas.Height, finalValue, indexValue;
            int[] values = new int[maxValue];
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = i;
            }
            for (int i = 0; i < arrayToSort.Length; i++)
            {
                indexValue = random.Next(values.Length);
                while (arrayCheck[indexValue] != 0) 
                {
                    indexValue = random.Next(values.Length);
                }
                finalValue = values[indexValue];
                arrayToSort[i] = finalValue;
            }
        }

        private void StartSorting()
        {
            int aux, ok = 0;
            for (int i = 0; i < arrayToSort.Length - 1; i++) 
            {
                for (int j = 0; j < arrayToSort.Length - i - 1; j++)
                {
                    if (arrayToSort[j] < arrayToSort[j + 1])
                    {
                        aux = arrayToSort[j];
                        arrayToSort[j] = arrayToSort[j + 1];
                        arrayToSort[j + 1] = aux;
                        ok = 1;
                        steps++;
                        //break;
                    }
                }
                //if (ok == 1) break;
            }
        }
    }
}
