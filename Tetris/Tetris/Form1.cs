using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tetris
{
    public partial class Window : Form
    {
        //a enum for storeing which direction the current figure is facing
        enum Direction { up, right, down, left }

        //some randomness
        Random random = new Random();

        //the grid of the game
        int[,] grid;

        //some vars
        int width, height, size, timer, difficultyValue, index, timeRotation, score, timeRotationValue = 20;

        //makeing the 7 figures
        Figure I, J, L, O, S, T, Z;
        bool canGoNext;

        //storeing the direction of each of the figures
        Direction figureI, figureJ, figureL, figureO, figureS, figureT, figureZ;
        public Window()
        {
            //window stuff
            InitializeComponent();

            //this method gets called once at the beggining of the app
            SetThings();

            //start the timer
            Time.Start();
        }

        //here we will initialize most of the properties
        private void SetThings()
        {
            //a relative measure to determine how fast the pieces are falling
            difficultyValue = 30;

            //the size of a cell in pixels (25 width, 25 height)
            size = 25;

            //determine the width and height of the matrix grid by dividing the actual width by the size
            //Ex: if the window has a height of 100 pixels and the size of a cell is 20 pixels, the grid height will be 5
            width = Canvas.Width / size;
            height = Canvas.Height / size;

            //initialize the matrix grid based of the sizes
            grid = new int[width, height];

            //first we assignt it everything with 0 (0 will mean empty space)
            for (int i = 0; i < width; i++) for (int j = 0; j < height; j++) grid[i, j] = 0;

            //Score is a label that will display the score of the game
            //here we specify on what element will be displayed, the bg color and position
            Score.Parent = Canvas;
            Score.BackColor = Color.Transparent;
            Score.Location = new Point(Canvas.Width - 30, 0);

            //initialize scroe to 0
            score = 0;

            //method that creates a random figure out of the 7 available
            MakeAnotherFigure();

            //idk
            canGoNext = true;
        }

        //create a I figure 
        // XXXX
        private void MakeI()
        {
            I = new Figure();
            I.enabled = true;
            I.color = new SolidBrush(Color.LightBlue);
            I.form = new Point[4];
            I.form[0] = new Point(I.initialPosition.X, I.initialPosition.Y + 2);
            I.form[1] = new Point(I.initialPosition.X + 1, I.initialPosition.Y + 2);
            I.form[2] = new Point(I.initialPosition.X + 2, I.initialPosition.Y + 2);
            I.form[3] = new Point(I.initialPosition.X + 3, I.initialPosition.Y + 2);
            figureI = Direction.up;
        }

        //create a J figure
        // X
        // XXX
        private void MakeJ()
        {
            J = new Figure();
            J.enabled = true;
            J.color = new SolidBrush(Color.Blue);
            J.form = new Point[4];
            J.form[0] = new Point(J.initialPosition.X, J.initialPosition.Y + 1);
            J.form[1] = new Point(J.initialPosition.X, J.initialPosition.Y + 2);
            J.form[2] = new Point(J.initialPosition.X + 1, J.initialPosition.Y + 2);
            J.form[3] = new Point(J.initialPosition.X + 2, J.initialPosition.Y + 2);
            figureJ = Direction.up;
        }

        //create a L figure
        //   X
        // XXX
        private void MakeL()
        {
            L = new Figure();
            L.enabled = true;
            L.color = new SolidBrush(Color.Orange);
            L.form = new Point[4];
            L.form[0] = new Point(L.initialPosition.X, L.initialPosition.Y + 2);
            L.form[1] = new Point(L.initialPosition.X + 1, L.initialPosition.Y + 2);
            L.form[2] = new Point(L.initialPosition.X + 2, L.initialPosition.Y + 2);
            L.form[3] = new Point(L.initialPosition.X + 2, L.initialPosition.Y + 1);
            figureL = Direction.up;
        }

        //creates a O figure
        // XX
        // XX
        private void MakeO()
        {
            O = new Figure();
            O.enabled = true;
            O.color = new SolidBrush(Color.Yellow);
            O.form = new Point[4];
            O.form[0] = new Point(O.initialPosition.X, O.initialPosition.Y + 1);
            O.form[1] = new Point(O.initialPosition.X + 1, O.initialPosition.Y + 1);
            O.form[2] = new Point(O.initialPosition.X, O.initialPosition.Y + 2);
            O.form[3] = new Point(O.initialPosition.X + 1, O.initialPosition.Y + 2);
            figureO = Direction.up;
        }

        //creates a S figure
        //  XX
        // XX
        private void MakeS()
        {
            S = new Figure();
            S.enabled = true;
            S.color = new SolidBrush(Color.Green);
            S.form = new Point[4];
            S.form[0] = new Point(S.initialPosition.X + 1, S.initialPosition.Y + 1);
            S.form[1] = new Point(S.initialPosition.X + 2, S.initialPosition.Y + 1);
            S.form[2] = new Point(S.initialPosition.X, I.initialPosition.Y + 2);
            S.form[3] = new Point(S.initialPosition.X + 1, S.initialPosition.Y + 2);
            figureS = Direction.up;
        }

        //creates a T figure
        //  X
        // XXX
        private void MakeT()
        {
            T = new Figure();
            T.enabled = true;
            T.color = new SolidBrush(Color.DarkViolet);
            T.form = new Point[4];
            T.form[0] = new Point(T.initialPosition.X, T.initialPosition.Y + 2);
            T.form[1] = new Point(T.initialPosition.X + 1, T.initialPosition.Y + 2);
            T.form[2] = new Point(T.initialPosition.X + 1, T.initialPosition.Y + 1);
            T.form[3] = new Point(T.initialPosition.X + 2, T.initialPosition.Y + 2);
            figureT = Direction.up;
        }

        //createz a Z figure
        // XX
        //  XX
        private void MakeZ()
        {
            Z = new Figure();
            Z.enabled = true;
            Z.color = new SolidBrush(Color.Red);
            Z.form = new Point[4];
            Z.form[0] = new Point(Z.initialPosition.X, Z.initialPosition.Y + 1);
            Z.form[1] = new Point(Z.initialPosition.X + 1, Z.initialPosition.Y + 1);
            Z.form[2] = new Point(Z.initialPosition.X + 1, Z.initialPosition.Y + 2);
            Z.form[3] = new Point(Z.initialPosition.X + 2, Z.initialPosition.Y + 2);
            figureZ = Direction.up;
        }

        //Here we will handle the user input and the update of the game
        private void MoveFigure(Figure fig)
        {
            //if the timer gets to the point that the figur need to be moved down, it gets moved down
            if (timer % difficultyValue == 0)
            {
                if (CollisionDown(fig))
                { 
                    for (int i = 0; i < 4; i++) 
                        fig.form[i].Y++; 
                     canGoNext = true; 
                }
                else GoNext(fig);
            }

            //here is the user input for pressing, right, left and down for changing the position
            //for Ex: if one presses right, first we will check if it can go right, if so we move it one cell to the right
            //if no, we do nothing
            if (timer % 5 == 0 && Input.KeyPressed(Keys.Right))
            {
                if (CollisionRight(fig))
                    for (int i = 0; i < 4; i++) fig.form[i].X++;
            }
            if (timer % 5 == 0 && Input.KeyPressed(Keys.Left))
            {
                if (CollisionLeft(fig))
                    for (int i = 0; i < 4; i++) fig.form[i].X--;
            }
            if (timer % 5 == 0 && Input.KeyPressed(Keys.Down))
            {
                if (CollisionDown(fig))
                    for (int i = 0; i < 4; i++) fig.form[i].Y++;
                else GoNext(fig);
            }

            //here we check if a good amount of time has passed since the last rotation
            //because we dont want it if you hold the key it to rotate nonstop very fast
            if (timeRotation == timeRotationValue)
            {
                //if we can rotate it, we check if the key was pressed
                //if yes, we roatete it
                if (Input.KeyPressed(Keys.Up))
                {
                    RotateFigure(fig);
                    timeRotation--;
                }
            }
            else
            {
                timeRotation--;
                if (timeRotation <= 0) timeRotation = timeRotationValue;
            }

            //check if a piece of the figure is above the grid and cant go below, if so the game is lost
            for (int i = 0; i < 4; i++) 
                if (fig.form[i].Y == -1 && grid[fig.form[i].X, fig.form[i].Y + 1] != 0) 
                    Lose();

            //increase the dificulty of the game over time by decreasing the time between each fall
            if (timer % 1000 == 0 && difficultyValue > 1) difficultyValue--;
        }

        private void RotateFigure(Figure fig)
        {
            //here we roatate the figures based of what figure is and what direction should go
            //each figure is has 4 building blocks, the class Figure holds 4 Points to know on what position those blocks are
            //Ex if the grid game is
            // (0,0) (1,0) (2,0)
            // (0,1) (1,1) (2,1)
            // (0,2) (1,2) (2,2)
            //we can have a firue J be at points (0,1) (0,2) (1,2) (2,2)
            // (0,0) (1,0) (2,0)
            //   X   (1,1) (2,1)
            //   X     X     X
            //if we want to rotate it we just change the position of those initial 4 points
            //It can happen that a figure after its rotated to go out of bounds, but thats ok because we have 
            //a method that if a figure is out of bound put it back in bounds
            // Below its just the implementation of each figure with every direction
            if (fig == I) 
            {
                if (figureI == Direction.up) 
                {
                    I.form[0] = new Point(I.form[0].X + 1, I.form[0].Y - 1);
                    I.form[1] = new Point(I.form[1].X, I.form[1].Y);
                    I.form[2] = new Point(I.form[2].X - 1, I.form[2].Y + 1);
                    I.form[3] = new Point(I.form[3].X - 2, I.form[3].Y + 2);
                    figureI = Direction.right;
                }
                else if (figureI == Direction.right)
                {
                    I.form[0] = new Point(I.form[0].X + 1, I.form[0].Y + 1);
                    I.form[1] = new Point(I.form[1].X, I.form[1].Y);
                    I.form[2] = new Point(I.form[2].X - 1, I.form[2].Y - 1);
                    I.form[3] = new Point(I.form[3].X - 2, I.form[3].Y - 2);
                    figureI = Direction.down;
                }
                else if (figureI == Direction.down)
                {
                    I.form[0] = new Point(I.form[0].X - 1, I.form[0].Y + 1);
                    I.form[1] = new Point(I.form[1].X, I.form[1].Y);
                    I.form[2] = new Point(I.form[2].X + 1, I.form[2].Y - 1);
                    I.form[3] = new Point(I.form[3].X + 2, I.form[3].Y - 2);
                    figureI = Direction.left;
                }
                else if (figureI == Direction.left)
                {
                    I.form[0] = new Point(I.form[0].X - 1, I.form[0].Y - 1);
                    I.form[1] = new Point(I.form[1].X, I.form[1].Y);
                    I.form[2] = new Point(I.form[2].X + 1, I.form[2].Y + 1);
                    I.form[3] = new Point(I.form[3].X + 2, I.form[3].Y + 2);
                    figureI = Direction.up;
                }
            }
            if (fig == J)
            {
                if (figureJ == Direction.up)
                {
                    J.form[0] = new Point(J.form[0].X + 2, J.form[0].Y);
                    J.form[1] = new Point(J.form[1].X + 1, J.form[1].Y - 1);
                    J.form[2] = new Point(J.form[2].X, J.form[2].Y);
                    J.form[3] = new Point(J.form[3].X - 1, J.form[3].Y + 1);
                    figureJ = Direction.right;
                }
                else if (figureJ == Direction.right)
                {
                    J.form[0] = new Point(J.form[0].X, J.form[0].Y + 2);
                    J.form[1] = new Point(J.form[1].X + 1, J.form[1].Y + 1);
                    J.form[2] = new Point(J.form[2].X, J.form[2].Y);
                    J.form[3] = new Point(J.form[3].X - 1, J.form[3].Y - 1);
                    figureJ = Direction.down;
                }
                else if (figureJ == Direction.down)
                {
                    J.form[0] = new Point(J.form[0].X - 2, J.form[0].Y);
                    J.form[1] = new Point(J.form[1].X - 1, J.form[1].Y + 1);
                    J.form[2] = new Point(J.form[2].X, J.form[2].Y);
                    J.form[3] = new Point(J.form[3].X + 1, J.form[3].Y - 1);
                    figureJ = Direction.left;
                }
                else if (figureJ == Direction.left)
                {
                    J.form[0] = new Point(J.form[0].X, J.form[0].Y - 2);
                    J.form[1] = new Point(J.form[1].X - 1, J.form[1].Y - 1);
                    J.form[2] = new Point(J.form[2].X, J.form[2].Y);
                    J.form[3] = new Point(J.form[3].X + 1, J.form[3].Y + 1);
                    figureJ = Direction.up;
                }
            }
            if (fig == L)
            {
                if (figureL == Direction.up)
                {
                    L.form[0] = new Point(L.form[0].X + 1, L.form[0].Y - 1);
                    L.form[1] = new Point(L.form[1].X, L.form[1].Y);
                    L.form[2] = new Point(L.form[2].X - 1, L.form[2].Y + 1);
                    L.form[3] = new Point(L.form[3].X, L.form[3].Y + 2);
                    figureL = Direction.right;
                }
                else if (figureL == Direction.right)
                {
                    L.form[0] = new Point(L.form[0].X + 1, L.form[0].Y + 1);
                    L.form[1] = new Point(L.form[1].X, L.form[1].Y);
                    L.form[2] = new Point(L.form[2].X - 1, L.form[2].Y - 1);
                    L.form[3] = new Point(L.form[3].X - 2, L.form[3].Y);
                    figureL = Direction.down;
                }
                else if (figureL == Direction.down)
                {
                    L.form[0] = new Point(L.form[0].X - 1, L.form[0].Y + 1);
                    L.form[1] = new Point(L.form[1].X, L.form[1].Y);
                    L.form[2] = new Point(L.form[2].X + 1, L.form[2].Y - 1);
                    L.form[3] = new Point(L.form[3].X, L.form[3].Y - 2);
                    figureL = Direction.left;
                }
                else if (figureL == Direction.left)
                {
                    L.form[0] = new Point(L.form[0].X - 1, L.form[0].Y - 1);
                    L.form[1] = new Point(L.form[1].X, L.form[1].Y);
                    L.form[2] = new Point(L.form[2].X + 1, L.form[2].Y + 1);
                    L.form[3] = new Point(L.form[3].X + 2, L.form[3].Y);
                    figureL = Direction.up;
                }
            }
            if (fig == S)
            {
                if (figureS == Direction.up)
                {
                    S.form[0] = new Point(S.form[0].X + 1, S.form[0].Y + 1);
                    S.form[1] = new Point(S.form[1].X, S.form[1].Y + 2);
                    S.form[2] = new Point(S.form[2].X + 1, S.form[2].Y - 1);
                    S.form[3] = new Point(S.form[3].X, S.form[3].Y);
                    figureS = Direction.right;
                }
                else if (figureS == Direction.right)
                {
                    S.form[0] = new Point(S.form[0].X - 1, S.form[0].Y + 1);
                    S.form[1] = new Point(S.form[1].X - 2, S.form[1].Y);
                    S.form[2] = new Point(S.form[2].X + 1, S.form[2].Y + 1);
                    S.form[3] = new Point(S.form[3].X, S.form[3].Y);
                    figureS = Direction.down;
                }
                else if (figureS == Direction.down)
                {
                    S.form[0] = new Point(S.form[0].X - 1, S.form[0].Y - 1);
                    S.form[1] = new Point(S.form[1].X, S.form[1].Y - 2);
                    S.form[2] = new Point(S.form[2].X - 1, S.form[2].Y + 1);
                    S.form[3] = new Point(S.form[3].X, S.form[3].Y);
                    figureS = Direction.left;
                }
                else if (figureS == Direction.left)
                {
                    S.form[0] = new Point(S.form[0].X + 1, S.form[0].Y - 1);
                    S.form[1] = new Point(S.form[1].X + 2, S.form[1].Y);
                    S.form[2] = new Point(S.form[2].X - 1, S.form[2].Y - 1);
                    S.form[3] = new Point(S.form[3].X, S.form[3].Y);
                    figureS = Direction.up;
                }
            }
            if (fig == T)
            {
                if (figureT == Direction.up)
                {
                    T.form[0] = new Point(T.form[0].X + 1, T.form[0].Y - 1);
                    T.form[1] = new Point(T.form[1].X, T.form[1].Y);
                    T.form[2] = new Point(T.form[2].X + 1, T.form[2].Y + 1);
                    T.form[3] = new Point(T.form[3].X - 1, T.form[3].Y + 1);
                    figureT = Direction.right;
                }
                else if (figureT == Direction.right)
                {
                    T.form[0] = new Point(T.form[0].X + 1, T.form[0].Y + 1);
                    T.form[1] = new Point(T.form[1].X, T.form[1].Y);
                    T.form[2] = new Point(T.form[2].X - 1, T.form[2].Y + 1);
                    T.form[3] = new Point(T.form[3].X - 1, T.form[3].Y - 1);
                    figureT = Direction.down;
                }
                else if (figureT == Direction.down)
                {
                    T.form[0] = new Point(T.form[0].X - 1, T.form[0].Y + 1);
                    T.form[1] = new Point(T.form[1].X, T.form[1].Y);
                    T.form[2] = new Point(T.form[2].X - 1, T.form[2].Y - 1);
                    T.form[3] = new Point(T.form[3].X + 1, T.form[3].Y - 1);
                    figureT = Direction.left;
                }
                else if (figureT == Direction.left)
                {
                    T.form[0] = new Point(T.form[0].X - 1, T.form[0].Y - 1);
                    T.form[1] = new Point(T.form[1].X, T.form[1].Y);
                    T.form[2] = new Point(T.form[2].X + 1, T.form[2].Y - 1);
                    T.form[3] = new Point(T.form[3].X + 1, T.form[3].Y + 1);
                    figureT = Direction.up;
                }
            }
            if (fig == Z)
            {
                if (figureZ == Direction.up)
                {
                    Z.form[0] = new Point(Z.form[0].X + 1, Z.form[0].Y - 1);
                    Z.form[1] = new Point(Z.form[1].X, Z.form[1].Y);
                    Z.form[2] = new Point(Z.form[2].X - 1, Z.form[2].Y - 1);
                    Z.form[3] = new Point(Z.form[3].X - 2, Z.form[3].Y);
                    figureZ = Direction.right;
                }
                else if (figureZ == Direction.right)
                {
                    Z.form[0] = new Point(Z.form[0].X + 1, Z.form[0].Y + 1);
                    Z.form[1] = new Point(Z.form[1].X, Z.form[1].Y);
                    Z.form[2] = new Point(Z.form[2].X + 1, Z.form[2].Y - 1);
                    Z.form[3] = new Point(Z.form[3].X, Z.form[3].Y - 2);
                    figureZ = Direction.down;
                }
                else if (figureZ == Direction.down)
                {
                    Z.form[0] = new Point(Z.form[0].X - 1, Z.form[0].Y + 1);
                    Z.form[1] = new Point(Z.form[1].X, Z.form[1].Y);
                    Z.form[2] = new Point(Z.form[2].X + 1, Z.form[2].Y + 1);
                    Z.form[3] = new Point(Z.form[3].X + 2, Z.form[3].Y);
                    figureZ = Direction.left;
                }
                else if (figureZ == Direction.left)
                {
                    Z.form[0] = new Point(Z.form[0].X - 1, Z.form[0].Y - 1);
                    Z.form[1] = new Point(Z.form[1].X, Z.form[1].Y);
                    Z.form[2] = new Point(Z.form[2].X - 1, Z.form[2].Y + 1);
                    Z.form[3] = new Point(Z.form[3].X, Z.form[3].Y + 2);
                    figureZ = Direction.up;
                }
            }

            //Here we have the functionallity that if a figure after its rotated if its out of bounds we just put it back in bounds
            for (int i = 0; i < 4; i++)
            {
                //if its too far on the right we just move it one cell on the left
                //we only check once and move once because after rotation it will never be more than 1 cell out
                if (fig.form[i].X >= width) for (int j = 0; j < 4; j++) fig.form[j].X--;
                if (fig.form[i].X < 0) for (int j = 0; j < 4; j++) fig.form[j].X++;
                if (fig.form[i].Y >= height) for (int j = 0; j < 4; j++) fig.form[j].Y--;
                if (fig.form[i].Y < 0) for (int j = 0; j < 4; j++) fig.form[j].Y++;
            }
        }

        private void GoNext(Figure fig)
        {
            //here we enter if a figure has colided down, that means that it got to the bottom and we need another one
            //we specify in the grid that those cells that were occupied by the figure, its index (1-7) will be holded by the grid now
            //meaning that we will lose control of that figure and it will become part of the background
            if (canGoNext == true)
            {
                for (int i = 0; i < 4; i++) grid[fig.form[i].X, fig.form[i].Y] = index;

                //then we make another one
                MakeAnotherFigure();
                canGoNext = false;
            }
        }

        //randomly schose a number between 1 and 7 and create the appropiate figure
        private void MakeAnotherFigure()
        {
            I = J = L = O = S = T = Z = new Figure();
            index = random.Next(7) + 1;
            if (index == 1) MakeI();
            if (index == 2) MakeJ();
            if (index == 3) MakeL();
            if (index == 4) MakeO();
            if (index == 5) MakeS();
            if (index == 6) MakeT();
            if (index == 7) MakeZ();
        }

        // check if the figure can go one down
        private bool CollisionDown(Figure fig)
        {
            for (int i = 0; i < 4; i++) 
            {
                //first we check if all its pieces are on the screen
                if (fig.form[0].Y >= 0 && fig.form[1].Y >= 0 && fig.form[2].Y >= 0 && fig.form[3].Y >= 0)
                { 
                    //check if the next move down will go over the window size
                    if (fig.form[i].Y + 1 == height || grid[fig.form[i].X, fig.form[i].Y + 1] != 0) 
                        return false; 
                }
            }
            return true;
        }

        //collision right, the same as down
        private bool CollisionRight(Figure fig)
        {
            for (int i = 0; i < 4; i++)
            {
                if (fig.form[0].Y >= 0 && fig.form[1].Y >= 0 && fig.form[2].Y >= 0 && fig.form[3].Y >= 0)
                { 
                    if (fig.form[i].X + 1 == width || grid[fig.form[i].X + 1, fig.form[i].Y] != 0) 
                        return false; 
                }
                else return false;
            }
            return true;
        }

        //collision left, the same as down
        private bool CollisionLeft(Figure fig)
        {
            for (int i = 0; i < 4; i++)
            {
                if (fig.form[0].Y >= 0 && fig.form[1].Y >= 0 && fig.form[2].Y >= 0 && fig.form[3].Y >= 0)
                { if (fig.form[i].X - 1 == -1 || grid[fig.form[i].X - 1, fig.form[i].Y] != 0) return false; }
                else return false;
            }
            return true;
        }

        //here we check if a full row is completed
        //it is completed if for example we have on a line in the grid everywhere values higher than 0
        //0 meaning empty space
        private void BreakRows()
        {
            for (int i = 0; i < height; i++)
            {
                int ok = 0;
                for (int j = 0; j < width; j++)
                {
                    if (grid[j, i] == 0) ok = 1;
                }
                if (ok == 0)
                {
                    for (int k = i; k >= 0; k--)
                    {
                        for (int l = 0; l < width; l++)
                        {
                            if (k != 0) grid[l, k] = grid[l, k - 1];
                            else grid[l, k] = 0;
                        }
                    }
                    score += 10;
                }
            }
        }

        //if the game is lost we just restart it again by reinitializating the stuff
        private void Lose()
        {
            SetThings();
        }
        
        //here we have the game loop
        //the code inside gets executed every a couple of miliseconds
        private void Update(object sender, EventArgs e)
        {
            //increase the timer
            timer++;

            //redraw the content of the window
            Canvas.Invalidate();

            //move the figure that we are holding
            if (index == 1) MoveFigure(I);
            if (index == 2) MoveFigure(J);
            if (index == 3) MoveFigure(L);
            if (index == 4) MoveFigure(O);
            if (index == 5) MoveFigure(S);
            if (index == 6) MoveFigure(T);
            if (index == 7) MoveFigure(Z);

            //check for full rows 
            BreakRows();

            //display the score text
            Score.Text = score.ToString();
        }

        //here we have the drawing of the content of the window
        private void Drawing(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            Pen gapColor = new Pen(Color.Black);

            //each figure has a different color
            SolidBrush[] figureColor =
            {
                new SolidBrush(Color.LightBlue),
                new SolidBrush(Color.Blue),
                new SolidBrush(Color.Orange),
                new SolidBrush(Color.Yellow),
                new SolidBrush(Color.Green),
                new SolidBrush(Color.DarkViolet),
                new SolidBrush(Color.Red),
            };

            //draw the figure that is curentlly active by drawing a big rectangle of the size of one cell in the position of 
            //every building block of it
            if (I.enabled)
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.FillRectangle(I.color, I.form[i].X * size, I.form[i].Y * size, size, size);
                    canvas.DrawRectangle(gapColor, I.form[i].X * size, I.form[i].Y * size, size, size);
                }
            }
            if (J.enabled)
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.FillRectangle(J.color, J.form[i].X * size, J.form[i].Y * size, size, size);
                    canvas.DrawRectangle(gapColor, J.form[i].X * size, J.form[i].Y * size, size, size);
                }
            }
            if (L.enabled)
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.FillRectangle(L.color, L.form[i].X * size, L.form[i].Y * size, size, size);
                    canvas.DrawRectangle(gapColor, L.form[i].X * size, L.form[i].Y * size, size, size);
                }
            }
            if (O.enabled)
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.FillRectangle(O.color, O.form[i].X * size, O.form[i].Y * size, size, size);
                    canvas.DrawRectangle(gapColor, O.form[i].X * size, O.form[i].Y * size, size, size);
                }
            }
            if (S.enabled)
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.FillRectangle(S.color, S.form[i].X * size, S.form[i].Y * size, size, size);
                    canvas.DrawRectangle(gapColor, S.form[i].X * size, S.form[i].Y * size, size, size);
                }
            }
            if (T.enabled)
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.FillRectangle(T.color, T.form[i].X * size, T.form[i].Y * size, size, size);
                    canvas.DrawRectangle(gapColor, T.form[i].X * size, T.form[i].Y * size, size, size);
                }
            }
            if (Z.enabled)
            {
                for (int i = 0; i < 4; i++)
                {
                    canvas.FillRectangle(Z.color, Z.form[i].X * size, Z.form[i].Y * size, size, size);
                    canvas.DrawRectangle(gapColor, Z.form[i].X * size, Z.form[i].Y * size, size, size);
                }
            }

            //finally we draw the rest of the background (the rest of the grid cells) 
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    //only if they are not 0 (0 meaning empty = black)
                    if (grid[i, j] != 0)
                    {
                        canvas.FillRectangle(figureColor[grid[i, j] - 1], i * size, j * size, size, size);
                        canvas.DrawRectangle(gapColor, i * size, j * size, size, size);
                    }
                }
            }
        }

        //some input stuff from window
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }
    }
}
