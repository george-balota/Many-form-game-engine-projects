using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazeGenerator
{
    public partial class Maze : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Graphics bm;
        List<Point> hints = new List<Point>();
        int timer, entryX, entryY, exitX, exitY, offSet = 15;
        int firstX, firstY, nextX, nextY, indexNext, indexMove = -1;
        int[] indexValue = new int[4];
        int[] moves = new int[Window.cellsRowValue * Window.cellsColValue];
        bool isSized, isMatrixSet, isLocated, isStopped, canSolution, isEntryExitSet, wasHinted, getHint, boundsDrawn;
        int timeBetweenSteps, timeBetweenStepsValue = 10, indexHint, yourTime;
        int cellSize = Window.cellSizeValue;
        int mazeSizeWidth = Window.cellsRowValue;
        int mazeSizeHeight = Window.cellsColValue;
        int[,] CanvasMatrix;
        int[,] CanvasMatrixPath = new int[Window.cellsRowValue, Window.cellsColValue];
        int[,] CanvasMatrixWhereCanGo = new int[Window.cellsRowValue, Window.cellsColValue];

        private void StartLocation()
        {
            if (isLocated == false)
            {
                nextX = firstX = random.Next(0, mazeSizeWidth);
                nextY = firstY = random.Next(0, mazeSizeHeight);
                CanvasMatrixPath[firstX, firstY] = 1;
                CanvasMatrixWhereCanGo[firstX, firstY] = 1;
                isLocated = true;
            }
        }

        private void FindSolution()
        {
            if (canSolution)
            {
                SetEntryExit();
                if (!wasHinted) HintSolution(entryX, entryY, exitX, exitY);
                if (!AllDone() && !isStopped) StartFindingSolution();
            }
        }
        
        private void HintSolution(int sx, int sy, int ex, int ey)
        {
            bool firstOne = false;
            int[,] Loc = new int[mazeSizeWidth, mazeSizeHeight];
            while (sx != ex || sy != ey)
            {
                if (!firstOne)
                {
                    hints.Add(new Point(sx, sy));
                    Loc[sx, sy] = 1;
                    firstOne = true;
                }
                indexNext = 0;
                for (int i = 0; i < indexValue.Length; i++) indexValue[i] = 0;
                if (CanvasMatrix[sx * cellSize + 1, sy * cellSize] == 0) if (Loc[sx, sy - 1] == 0) indexValue[0] = 1;
                if (CanvasMatrix[sx * cellSize + cellSize, sy * cellSize + 1] == 0) if (Loc[sx + 1, sy] == 0) indexValue[1] = 2;
                if (CanvasMatrix[sx * cellSize + 1, sy * cellSize + cellSize] == 0) if (Loc[sx, sy + 1] == 0) indexValue[2] = 3;
                if (CanvasMatrix[sx * cellSize, sy * cellSize + 1] == 0) if (Loc[sx - 1, sy] == 0) indexValue[3] = 4;
                if (indexValue[0] != 0 || indexValue[1] != 0 || indexValue[2] != 0 || indexValue[3] != 0)
                {
                    while (indexNext == 0) indexNext = indexValue[random.Next(indexValue.Length)];
                    if (indexNext == 1) sy -= 1;
                    if (indexNext == 2) sx += 1;
                    if (indexNext == 3) sy += 1;
                    if (indexNext == 4) sx -= 1;
                    hints.Add(new Point(sx, sy));
                    Loc[sx, sy] = 1;
                }
                else
                {
                    if (hints.Count > 0)
                    {
                        hints.RemoveAt(hints.Count - 1);
                        if (hints.Count > 0)
                        {
                            sx = hints[hints.Count - 1].X;
                            sy = hints[hints.Count - 1].Y;
                        }
                    }
                }
            }
            wasHinted = true;
        }

        private void SetEntryExit()
        {
            if (isEntryExitSet == false) 
            {
                TimeSeconds.Start();
                entryX = nextX = 0;
                entryY = nextY = 0;
                exitX = CanvasMatrixPath.GetLength(0) - 1;
                exitY = CanvasMatrixPath.GetLength(1) - 1;
                CanvasMatrixPath[nextX, nextY] = 2;
                CanvasMatrixWhereCanGo[nextX, nextY] = 2;
                enterLabel.Font = exitLabel.Font = new Font("Microsoft Sans Serif", cellSize / 7, FontStyle.Bold);
                enterLabel.ForeColor = exitLabel.ForeColor = Color.White;
                enterLabel.Parent = exitLabel.Parent = Canvas;
                enterLabel.BackColor = exitLabel.BackColor = Color.Transparent;
                enterLabel.Location = new Point(cellSize / 2 - enterLabel.Width / 2, cellSize / 2 - enterLabel.Height / 2);
                exitLabel.Location = new Point(Canvas.Width - cellSize / 2 - exitLabel.Width / 2 - 1, Canvas.Height - cellSize / 2 - exitLabel.Height / 2);
                enterLabel.Visible = exitLabel.Visible = true;
                isEntryExitSet = true;
            }
        }

        private void SecoundsCount(object sender, EventArgs e)
        {
            yourTime++;
        }

        private bool AllDone()
        {
            if (nextX == exitX && nextY == exitY && canSolution) return true;
            else return false;
        }

        private void Update(object sender, EventArgs e)
        {
            ActiveForm.Text = "Maze  FPS: " + CalculateFrameRate();
            if (canSolution) ActiveForm.Text += "  Press h for a hint";
            if (isStopped == false) timer++;
            if (AllDone()) { Time.Stop(); EndText(); }

            SizeTheMaze();
            SetMatrix();
            DrawBoundsCells(); 

            TimeEvents();
            StartGenerating();
            FindSolution();
            DrawThePath();
        }

        private void EndText()
        {
            FinalText.Parent = Canvas;
            FinalText.BackColor = Color.Transparent;
            FinalText.Font = new Font("Microsoft Sans Serif", mazeSizeWidth * 3, FontStyle.Bold);
            FinalText.Location = new Point(bitmap.Width / 2 - FinalText.Width / 2, bitmap.Height / 2 - FinalText.Height / 2);
            FinalText.Text += "\nYour time: " + yourTime + "s";
            FinalText.Visible = true;
        }

        private void DrawThePath()
        {
            Canvas.Invalidate();
            if (isMatrixSet && isLocated)
            {
                for (int i = 0; i < CanvasMatrixPath.GetLength(0); i++)
                {
                    for (int j = 0; j < CanvasMatrixPath.GetLength(1); j++)
                    {
                        if (CanvasMatrixPath[i, j] == 1)
                            bm.FillRectangle(Brushes.Red, i * cellSize + 1, j * cellSize + 1, cellSize - 1, cellSize - 1);
                        if (CanvasMatrixPath[i, j] == 2)
                            bm.FillRectangle(Brushes.Green, i * cellSize + 1 + cellSize * offSet / 100, j * cellSize + 1 + cellSize * offSet / 100,
                                                                cellSize - 1 - offSet * cellSize / 50, cellSize - 1 - offSet * cellSize / 50);
                        if (CanvasMatrixPath[i, j] == 0)
                            bm.FillRectangle(Brushes.Black, i * cellSize + 1, j * cellSize + 1, cellSize - 1, cellSize - 1);
                    }
                }
                if (getHint && hints.Count > 0) 
                {
                    bm.FillRectangle(Brushes.Green, hints[indexHint].X * cellSize + 1 + cellSize * offSet / 100, hints[indexHint].Y * cellSize + 1 + cellSize * offSet / 100,
                                                    cellSize - 1 - offSet * cellSize / 50, cellSize - 1 - offSet * cellSize / 50);
                    indexHint++;
                    if (indexHint >= hints.Count - 2) 
                    {
                        indexHint = 0;
                        getHint = false;
                    }
                }
            }
        }

        private void StartFindingSolution()
        {
            indexNext = 0;
            for (int i = 0; i < indexValue.Length; i++) indexValue[i] = 0;
            if (CanvasMatrix[nextX * cellSize + 1, nextY * cellSize] == 0)
                if (CanvasMatrixWhereCanGo[nextX, nextY - 1] == 1) indexValue[0] = 1;
            if (CanvasMatrix[nextX * cellSize + cellSize, nextY * cellSize + 1] == 0)
                if (CanvasMatrixWhereCanGo[nextX + 1, nextY] == 1) indexValue[1] = 2;
            if (CanvasMatrix[nextX * cellSize + 1, nextY * cellSize + cellSize] == 0)
                if (CanvasMatrixWhereCanGo[nextX, nextY + 1] == 1) indexValue[2] = 3;
            if (CanvasMatrix[nextX * cellSize, nextY * cellSize + 1] == 0)
                if (CanvasMatrixWhereCanGo[nextX - 1, nextY] == 1) indexValue[3] = 4;
            if(Input.KeyPressed(Keys.Up) && timeBetweenSteps == 0)
            {
                if (indexValue[0] == 1) 
                {
                    MakeAPathUp(3);
                    nextY -= 1;
                    CanvasMatrixPath[nextX, nextY] = 2;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 2;
                }
                else if(CanvasMatrix[nextX * cellSize + cellSize / 2, nextY * cellSize] == 3)
                {
                    MakeAPathUp(0);
                    CanvasMatrixPath[nextX, nextY] = 0;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 1;
                    nextY -= 1;
                }
                timeBetweenSteps = timeBetweenStepsValue;
            }
            if (Input.KeyPressed(Keys.Right) && timeBetweenSteps==0)
            {
                if (indexValue[1] == 2)
                {
                    MakeAPathRight(3);
                    nextX += 1;
                    CanvasMatrixPath[nextX, nextY] = 2;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 2;
                }
                else if(CanvasMatrix[nextX * cellSize + cellSize, nextY * cellSize + cellSize / 2] == 3)
                {
                    MakeAPathRight(0);
                    CanvasMatrixPath[nextX, nextY] = 0;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 1;
                    nextX += 1;
                }
                timeBetweenSteps = timeBetweenStepsValue;
            }
            if (Input.KeyPressed(Keys.Down) && timeBetweenSteps == 0)
            {
                if (indexValue[2] == 3)
                {
                    MakeAPathDown(3);
                    nextY += 1;
                    CanvasMatrixPath[nextX, nextY] = 2;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 2;
                }
                else if (CanvasMatrix[nextX * cellSize + cellSize / 2, nextY * cellSize + cellSize] == 3)
                {
                    MakeAPathDown(0);
                    CanvasMatrixPath[nextX, nextY] = 0;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 1;
                    nextY += 1;
                }
                timeBetweenSteps = timeBetweenStepsValue;
            }
            if (Input.KeyPressed(Keys.Left) && timeBetweenSteps == 0)
            {
                if (indexValue[3] == 4)
                {
                    MakeAPathLeft(3);
                    nextX -= 1;
                    CanvasMatrixPath[nextX, nextY] = 2;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 2;
                }
                else if (CanvasMatrix[nextX * cellSize, nextY * cellSize + cellSize / 2] == 3)
                {
                    MakeAPathLeft(0);
                    CanvasMatrixPath[nextX, nextY] = 0;
                    CanvasMatrixWhereCanGo[nextX, nextY] = 1;
                    nextX -= 1;
                }
                timeBetweenSteps = timeBetweenStepsValue;
            }
            if (timeBetweenSteps > 0) timeBetweenSteps--;
            if (!Input.KeyPressed(Keys.Up) && !Input.KeyPressed(Keys.Right) && !Input.KeyPressed(Keys.Down) && !Input.KeyPressed(Keys.Left)) timeBetweenSteps = 0;
        }

        private void TimeEvents()
        {
            if (Input.KeyPressed(Keys.P)) isStopped = true;
            if (Input.KeyPressed(Keys.O)) isStopped = false;
            if (Input.KeyPressed(Keys.H)) getHint = true;
        }

        private void StartGenerating()
        {
            StartLocation();
            if(Window.instant) while (!canSolution) StartMoving();
            else if (!canSolution && !isStopped && timer > 1) StartMoving();
        }

        private void StartMoving()
        {
            indexNext = 0;
            for (int i = 0; i < indexValue.Length; i++) indexValue[i] = 0;
            if (nextX > -1 && nextX < mazeSizeWidth && nextY - 1 > -1 && nextY - 1 < mazeSizeHeight)
            {
                if (CanvasMatrixWhereCanGo[nextX, nextY - 1] == 0) indexValue[0] = 1;
            }
            if (nextX + 1 > -1 && nextX + 1 < mazeSizeWidth && nextY > -1 && nextY < mazeSizeHeight)
            {
                if (CanvasMatrixWhereCanGo[nextX + 1, nextY] == 0) indexValue[1] = 2;
            }
            if (nextX > -1 && nextX < mazeSizeWidth && nextY + 1 > -1 && nextY + 1 < mazeSizeHeight)
            {
                if (CanvasMatrixWhereCanGo[nextX, nextY + 1] == 0) indexValue[2] = 3;
            }
            if (nextX - 1 > -1 && nextX - 1 < mazeSizeWidth && nextY > -1 && nextY < mazeSizeHeight)
            {
                if (CanvasMatrixWhereCanGo[nextX - 1, nextY] == 0) indexValue[3] = 4;
            }
            if (indexValue[0] != 0 || indexValue[1] != 0 || indexValue[2] != 0 || indexValue[3] != 0)
            {
                indexMove++;
                while (indexNext == 0) indexNext = indexValue[random.Next(indexValue.Length)];
                moves[indexMove] = indexNext;
            }
            else
            {
                if (DoneGeneratingMaze() >= 1) GoBack();
                else
                {
                    canSolution = true;
                    bitmap.Save(@"Output\maze" + Window.imgIndex + ".bmp", ImageFormat.Bmp);
                }
            }
            if (indexNext == 1)
            {
                MakeAPathUp(2);
                nextY -= 1;
                CanvasMatrixPath[nextX, nextY] = 1;
                CanvasMatrixWhereCanGo[nextX, nextY] = 1;
            }
            if (indexNext == 2)
            {
                MakeAPathRight(2);
                nextX += 1;
                CanvasMatrixPath[nextX, nextY] = 1;
                CanvasMatrixWhereCanGo[nextX, nextY] = 1;
            }
            if (indexNext == 3)
            {
                MakeAPathDown(2);
                nextY += 1;
                CanvasMatrixPath[nextX, nextY] = 1;
                CanvasMatrixWhereCanGo[nextX, nextY] = 1;
            }
            if (indexNext == 4)
            {
                MakeAPathLeft(2);
                nextX -= 1;
                CanvasMatrixPath[nextX, nextY] = 1;
                CanvasMatrixWhereCanGo[nextX, nextY] = 1;
            }
        }

        private void GoBack()
        {
            CanvasMatrixPath[nextX, nextY] = 0;
            if (moves[indexMove] == 1) 
            {
                MakeAPathDown(0);
                nextY += 1;
            }
            if (moves[indexMove] == 2)
            {
                MakeAPathLeft(0);
                nextX -= 1;
            }
            if (moves[indexMove] == 3)
            {
                MakeAPathUp(0);
                nextY -= 1;
            }
            if (moves[indexMove] == 4)
            {
                MakeAPathRight(0);
                nextX += 1;
            }
            if (indexMove > 0) indexMove--;
        }

        private void MakeAPathUp(int color)
        {
            if (nextY * cellSize != 0 && !canSolution) 
            {
                for (int i = 1; i < cellSize; i++)
                {
                    CanvasMatrix[nextX * cellSize + i, nextY * cellSize] = color;
                    if (color == 2) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize, Color.Red);
                    if (color == 0) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize, Color.Black);
                }
            }
            if (canSolution) 
            {
                for (int j = -cellSize * offSet / 100 - 1; j <= cellSize * offSet / 100 + 1; j++)
                {
                    for (int i = cellSize * offSet / 100 + 1; i < cellSize * (100 - offSet) / 100; i++) 
                    {
                        CanvasMatrix[nextX * cellSize + i, nextY * cellSize + j] = color;
                        if (color == 3) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize + j, Color.Green);
                        if (color == 0) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize + j, Color.Black);
                    }
                }
            }
        }

        private void MakeAPathRight(int color)
        {
            if (nextX * cellSize + cellSize != CanvasMatrix.GetLength(0) - 1 && !canSolution) 
            {
                for (int i = 1; i < cellSize; i++)
                {
                    CanvasMatrix[nextX * cellSize + cellSize, nextY * cellSize + i] = color;
                    if (color == 2) bitmap.SetPixel(nextX * cellSize + cellSize, nextY * cellSize + i, Color.Red);
                    if (color == 0) bitmap.SetPixel(nextX * cellSize + cellSize, nextY * cellSize + i, Color.Black);
                }
            }
            if (canSolution)
            {
                for (int j = -cellSize * offSet / 100 - 1; j <= cellSize * offSet / 100 + 1; j++) 
                {
                    for (int i = cellSize * offSet / 100 + 1; i < cellSize * (100 - offSet) / 100; i++)
                    {
                        CanvasMatrix[nextX * cellSize + cellSize + j, nextY * cellSize + i] = color;
                        if (color == 3) bitmap.SetPixel(nextX * cellSize + cellSize + j, nextY * cellSize + i, Color.Green);
                        if (color == 0) bitmap.SetPixel(nextX * cellSize + cellSize + j, nextY * cellSize + i, Color.Black);
                    }
                }
            }
        }

        private void MakeAPathDown(int color)
        {
            if (nextY * cellSize + cellSize != CanvasMatrix.GetLength(1) - 1 && !canSolution)
            {
                for (int i = 1; i < cellSize; i++)
                {
                    CanvasMatrix[nextX * cellSize + i, nextY * cellSize + cellSize] = color;
                    if (color == 2) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize + cellSize, Color.Red);
                    if (color == 0) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize + cellSize, Color.Black);
                }
            }
            if (canSolution)
            {
                for (int j = -cellSize * offSet / 100 - 1; j <= cellSize * offSet / 100 + 1; j++)
                {
                    for (int i = cellSize * offSet / 100 + 1; i < cellSize * (100 - offSet) / 100; i++)
                    {
                        CanvasMatrix[nextX * cellSize + i, nextY * cellSize + cellSize + j] = color;
                        if (color == 3) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize + cellSize + j, Color.Green);
                        if (color == 0) bitmap.SetPixel(nextX * cellSize + i, nextY * cellSize + cellSize + j, Color.Black);
                    }
                }
            }
        }

        private void MakeAPathLeft(int color)
        {
            if (nextX * cellSize != 0 && !canSolution)
            {
                for (int i = 1; i < cellSize; i++)
                {
                    CanvasMatrix[nextX * cellSize, nextY * cellSize + i] = color;
                    if (color == 2) bitmap.SetPixel(nextX * cellSize, nextY * cellSize + i, Color.Red);
                    if (color == 0) bitmap.SetPixel(nextX * cellSize, nextY * cellSize + i, Color.Black);
                }
            }
            if (canSolution)
            {
                for (int j = -cellSize * offSet / 100 - 1; j <= cellSize * offSet / 100 + 1; j++)
                {
                    for (int i = cellSize * offSet / 100 + 1; i < cellSize * (100 - offSet) / 100; i++)
                    {
                        CanvasMatrix[nextX * cellSize + j, nextY * cellSize + i] = color;
                        if (color == 3) bitmap.SetPixel(nextX * cellSize + j, nextY * cellSize + i, Color.Green);
                        if (color == 0) bitmap.SetPixel(nextX * cellSize + j, nextY * cellSize + i, Color.Black);
                    }
                }
            }
        }

        private void SetMatrix()
        {
            if (isMatrixSet == false)
            {
                CanvasMatrix = new int[Canvas.Width, Canvas.Height];
                isMatrixSet = true;
            }
        }

        private void SizeTheMaze()
        {
            if (isSized == false)
            {
                ActiveForm.Width = mazeSizeWidth * cellSize + 17;
                ActiveForm.Height = mazeSizeHeight * cellSize + 40;
                bitmap = new Bitmap(Canvas.Width, Canvas.Height);
                bm = Graphics.FromImage(bitmap);
                Canvas.Image = bitmap;
                isSized = true;
            }
        }

        private void DrawBoundsCells()
        {
            if (!boundsDrawn)
            {
                for (int i = 0; i < CanvasMatrix.GetLength(0); i++)
                {
                    for (int j = 0; j < CanvasMatrix.GetLength(1); j++)
                    {
                        if (i % cellSize == 0 || j % cellSize == 0)
                        {
                            bitmap.SetPixel(i, j, Color.White);
                            CanvasMatrix[i, j] = 1;
                        }
                    }
                }
                boundsDrawn = true;
            }
        }

        private int DoneGeneratingMaze()
        {
            int sum = 0;
            for (int i = 0; i < CanvasMatrixPath.GetLength(0); i++)
            {
                for (int j = 0; j < CanvasMatrixPath.GetLength(1); j++)
                {
                    sum += CanvasMatrixPath[i,j];
                }
            }
            return sum;
        }

        private void Maze_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }

        private void Maze_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }

        public Maze()
        {
            InitializeComponent();
            Time.Tick += Update;
            Time.Start();
        }

        private int lastTick;
        private int lastFrameRate;
        private int frameRate;
        public int CalculateFrameRate()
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