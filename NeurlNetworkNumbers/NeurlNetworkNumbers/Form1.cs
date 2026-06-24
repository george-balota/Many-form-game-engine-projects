using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeurlNetworkNumbers
{
    public partial class Form1 : Form
    {
        Random r = new Random();
        Bitmap bCanvas, bSheetImage;
        Graphics g;
        float[] InputColumn;
        float[,] WeightsInput;
        float[] BiasesInput;
        List<Bitmap> numbers;
        int k;
        public Form1()
        {
            InitializeComponent();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            bSheetImage = new Bitmap(Properties.Resources.scan_000, new Size(560, 840));
            g = Graphics.FromImage(bCanvas);
            InputColumn = new float[10];
            BiasesInput = new float[10];
            WeightsInput = new float[10, 10];
            for (int i = 0; i < InputColumn.Length; i++)
            {
                InputColumn[i] = r.Next(-400, 401) / 100f;
                BiasesInput[i] = r.Next(-400, 401) / 100f;
                for (int j = 0; j < InputColumn.Length; j++)
                {
                    WeightsInput[i, j] = r.Next(-400, 401) / 100f;
                }
            }
            numbers = new List<Bitmap>();
            LoadNumbers();
        }

        private void LoadNumbers()
        {
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    Bitmap b = new Bitmap(bSheetImage.Width / 20-4, bSheetImage.Height / 30-4);
                    for (int x = 0; x < b.Width; x++)
                    {
                        for (int y = 0; y < b.Height; y++)
                        {
                            b.SetPixel(x, y, bSheetImage.GetPixel(bSheetImage.Width / 20 * i + x + 2, 
                                                                  bSheetImage.Height / 30 * j + y + 2));
                        }
                    }
                    numbers.Add(new Bitmap(b, new Size(28, 28)));
                }
            }
        }

        private void Draw()
        {
            g.DrawImage(numbers[k], 0, 0);
            k++;
            if (k >= numbers.Count) k = 0;
        }

        private void Update(object sender, EventArgs e)
        {
            g.Clear(Color.Black);
            Draw();
            Canvas.Image = bCanvas;
        }
    }
}
