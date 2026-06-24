using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Runner
{
    public partial class GameForm : Form
    {
        //variables
        Random random = new Random();
        Bitmap redPlayerImage, bluePlayerImage, roofImage, dirtImage, portalRedImage, portalBlueImage, sandImage;
        //this image (bitmap) is gonna be the whole screen image, every other image will be drawn on it
        Bitmap bitmap;
        Graphics bm;
        int[,] grid;
        int width, height, cellSize, index, timeForPlay;
        int blueGrounded, redGrounded;
        Point mouse, redPlayer, bluePlayer;
        bool buildTime, isEnded;

        public GameForm()
        {
            InitializeComponent();
            CenterToScreen();
            SetThings();
        }

        //This function gets called only once when the game loads (at the beggining of the application)
        private void SetThings()
        {
            buildTime = true;
            timeForPlay = 60;
            cellSize = 30;

            //import the images (textures)
            redPlayerImage = new Bitmap(Properties.Resources.reed, new Size(cellSize, cellSize));
            bluePlayerImage = new Bitmap(Properties.Resources.blu, new Size(cellSize, cellSize));
            roofImage = new Bitmap(Properties.Resources.NormalRoof, new Size(cellSize, cellSize));
            dirtImage = new Bitmap(Properties.Resources.Dirt, new Size(cellSize, cellSize));
            portalRedImage = new Bitmap(Properties.Resources.RedRoof, new Size(cellSize, cellSize));
            portalBlueImage = new Bitmap(Properties.Resources.BlueRoof, new Size(cellSize, cellSize));
            sandImage = new Bitmap(Properties.Resources.Sand, new Size(cellSize, cellSize));
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);

            //make the grid accourding to the resolution of the window and the cellSize
            width = Canvas.Width / cellSize;
            height = Canvas.Height / cellSize;
            grid = new int[width, height];


            LoadTheLevel();

            //Find a spot for each player
            do
            {
                redPlayer = new Point(random.Next(1, width / 2), random.Next(1, height - 1));
                bluePlayer = new Point(random.Next(width / 2, width - 1), random.Next(1, height - 1));
            } while (grid[bluePlayer.X, bluePlayer.Y] != 0 || grid[redPlayer.X, redPlayer.Y] != 0);

            //Randomise who is the catcher and ther runner
            index = random.Next(2);
            if (index == 0) { RedText.Text = "Catcher"; BlueText.Text = "Runner"; }
            if (index == 1) { BlueText.Text = "Catcher"; RedText.Text = "Runner"; }

            //Show or unshow certain text
            EndText.Visible = false;
            RedText.Visible = BlueText.Visible = true;
            isEnded = false;
            BlueText.Parent = RedText.Parent = TimePlay.Parent = EndText.Parent = Canvas;
            BlueText.BackColor = RedText.BackColor = TimePlay.BackColor = EndText.BackColor = Color.Transparent;
            TimePlay.Location = new Point(0, 0);
        }

        private void LoadTheLevel()
        {
            //Iterate through the string (array of chars) and set the value of the cell according to it
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    if (MenuForm.levelDesign[index] == 'x') grid[x, y] = 1;
                    else if (MenuForm.levelDesign[index] == 'r') grid[x, y] = 2;
                    else if (MenuForm.levelDesign[index] == 'b') grid[x, y] = 3;
                    else if (MenuForm.levelDesign[index] == 's') grid[x, y] = 4;
                    else grid[x, y] = 0;
                }
            }
        }

        //draw onto bitmap (an image)
        private void Render()
        {
            //Iterate through each cell in the matrix and draw each one based on its value
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (grid[i, j] == 0) bm.DrawImage(dirtImage, i * cellSize, j * cellSize);
                    if (grid[i, j] == 1) bm.DrawImage(roofImage, i * cellSize, j * cellSize);
                    if (grid[i, j] == 2) bm.DrawImage(portalRedImage, i * cellSize, j * cellSize);
                    if (grid[i, j] == 3) bm.DrawImage(portalBlueImage, i * cellSize, j * cellSize);
                    if (grid[i, j] == 4) bm.DrawImage(sandImage, i * cellSize, j * cellSize);
                    if (bluePlayer.X == i && bluePlayer.Y == j) bm.DrawImage(bluePlayerImage, i * cellSize, j * cellSize);
                    if (redPlayer.X == i && redPlayer.Y == j) bm.DrawImage(redPlayerImage, i * cellSize, j * cellSize);
                }
            }
        }

        private void End()
        {
            //If game has ended, show the final text and restrict the movement
            if (index == 0) EndText.Text = "Red Won\nPress R to restart\nESC to Menu";
            else EndText.Text = "Blue Won\nPress R to restart\nESC to Menu";
            EndText.Location = new Point(Canvas.Width / 2 - EndText.Width / 2, Canvas.Height / 2 - EndText.Height / 2);
            EndText.Visible = true;
            isEnded = true;
            if (Input.KeyPressed(Keys.R)) SetThings();
            if (Input.KeyPressed(Keys.Escape)) Application.Restart();
        }

        private void Canvas_Click(object sender, EventArgs e)
        {
            //If the user click on the map they increment the tile at that location
            mouse = PointToClient(MousePosition);
            if (buildTime == true)
            {
                if (grid[mouse.X / cellSize, mouse.Y / cellSize] < 4)
                    grid[mouse.X / cellSize, mouse.Y / cellSize]++;
                else grid[mouse.X / cellSize, mouse.Y / cellSize] = 0;
            }
        }

        //show the texts on screen
        private void ShowStuff()
        {
            if (buildTime == false)
            {
                //Make the Catcher and Runner text invistible then start and show the timer
                RedText.Visible = false;
                BlueText.Visible = false;
                SecondsTimer.Start();
                if (timeForPlay <= 0 && !isEnded)
                {
                    //if time ended switch the one who should win
                    index = (index + 1) % 2;
                    End();
                }
                TimePlay.Text = "Time left : " + timeForPlay;
            }
            else
            {
                //Show the Catcher and Runner text above the plyers and the build time options
                RedText.Location = new Point(redPlayer.X * cellSize + cellSize / 2 - RedText.Width / 2, redPlayer.Y * cellSize - RedText.Height);
                BlueText.Location = new Point(bluePlayer.X * cellSize + cellSize / 2 - BlueText.Width / 2, bluePlayer.Y * cellSize - BlueText.Height);
                TimePlay.Text = "You are in Build Time:\n- press the mouse button or ENTER to edit\n- SPACE to start the game\n- ESC to Menu";
                SecondsTimer.Stop();
                if (Input.KeyPressed(Keys.Space)) buildTime = false;
                if (Input.KeyPressed(Keys.Escape)) Application.Restart();

                //get the mouse position
                mouse = PointToClient(MousePosition);

                //check if mouse position isnt outside of form application, if not place the ground tile at that location
                if (Input.KeyPressed(Keys.Enter) && mouse.X >= 0 && mouse.X <= width * cellSize && mouse.Y >= 0 && mouse.Y <= height * cellSize) 
                    grid[mouse.X / cellSize, mouse.Y / cellSize] = 1;
            }
        }

        //player movement
        private void Movement()
        {
            if (buildTime == false && isEnded == false)
            {
                int place = 0;
                //move the blue player
                if (blueGrounded == 0)
                {
                    if (Input.KeyPressed(Keys.Up))
                    {
                        //check if where the player wants to go is a possible move
                        place = grid[bluePlayer.X, (bluePlayer.Y - 1 + height) % height];

                        //if it is move to that position
                        if (place == 0 || place == 4) bluePlayer.Y = (bluePlayer.Y - 1 + height) % height;
                        else if (place == 3)
                            while (place == 3)
                            {
                                place = grid[bluePlayer.X, (bluePlayer.Y - 1 + height) % height];
                                bluePlayer.Y = (bluePlayer.Y - 1 + height) % height;
                                if (place == 3) grid[bluePlayer.X, bluePlayer.Y] = 1;
                            }
                    }
                    if (Input.KeyPressed(Keys.Down))
                    {
                        place = grid[bluePlayer.X, (bluePlayer.Y + 1 + height) % height];
                        if (place == 0 || place == 4) bluePlayer.Y = (bluePlayer.Y + 1 + height) % height;
                        else if (place == 3)
                            while (place == 3)
                            {
                                place = grid[bluePlayer.X, (bluePlayer.Y + 1 + height) % height];
                                bluePlayer.Y = (bluePlayer.Y + 1 + height) % height;
                                if (place == 3) grid[bluePlayer.X, bluePlayer.Y] = 1;
                            }
                    }
                    if (Input.KeyPressed(Keys.Left))
                    {
                        place = grid[(bluePlayer.X - 1 + width) % width, bluePlayer.Y];
                        if (place == 0 || place == 4) bluePlayer.X = (bluePlayer.X - 1 + width) % width;
                        else if (place == 3)
                            while (place == 3)
                            {
                                place = grid[(bluePlayer.X - 1 + width) % width, bluePlayer.Y];
                                bluePlayer.X = (bluePlayer.X - 1 + width) % width;
                                if (place == 3) grid[bluePlayer.X, bluePlayer.Y] = 1;
                            }
                    }
                    if (Input.KeyPressed(Keys.Right))
                    {
                        place = grid[(bluePlayer.X + 1 + width) % width, bluePlayer.Y];
                        if (place == 0 || place == 4) bluePlayer.X = (bluePlayer.X + 1 + width) % width;
                        else if (place == 3)
                            while (place == 3)
                            {
                                place = grid[(bluePlayer.X + 1 + width) % width, bluePlayer.Y];
                                bluePlayer.X = (bluePlayer.X + 1 + width) % width;
                                if (place == 3) grid[bluePlayer.X, bluePlayer.Y] = 1;
                            }
                    }
                }
                //Check if the two players catched one another
                if (redPlayer.X == bluePlayer.X && redPlayer.Y == bluePlayer.Y) isEnded = true;

                //Move the red player
                if (redGrounded == 0) 
                {
                    if (Input.KeyPressed(Keys.W))
                    {
                        place = grid[redPlayer.X, (redPlayer.Y - 1 + height) % height];
                        if (place == 0 || place == 4) redPlayer.Y = (redPlayer.Y - 1 + height) % height;
                        else if (place == 2)
                            while (place == 2)
                            {
                                place = grid[redPlayer.X, (redPlayer.Y - 1 + height) % height];
                                redPlayer.Y = (redPlayer.Y - 1 + height) % height;
                                if (place == 2) grid[redPlayer.X, redPlayer.Y] = 1;
                            }
                    }
                    if (Input.KeyPressed(Keys.S))
                    {
                        place = grid[redPlayer.X, (redPlayer.Y + 1 + height) % height];
                        if (place == 0 || place == 4) redPlayer.Y = (redPlayer.Y + 1 + height) % height;
                        else if (place == 2)
                            while (place == 2)
                            {
                                place = grid[redPlayer.X, (redPlayer.Y + 1 + height) % height];
                                redPlayer.Y = (redPlayer.Y + 1 + height) % height;
                                if (place == 2) grid[redPlayer.X, redPlayer.Y] = 1;
                            }
                    }
                    if (Input.KeyPressed(Keys.A))
                    {
                        place = grid[(redPlayer.X - 1 + width) % width, redPlayer.Y];
                        if (place == 0 || place == 4) redPlayer.X = (redPlayer.X - 1 + width) % width;
                        else if (place == 2)
                            while (place == 2)
                            {
                                place = grid[(redPlayer.X - 1 + width) % width, redPlayer.Y];
                                redPlayer.X = (redPlayer.X - 1 + width) % width;
                                if (place == 2) grid[redPlayer.X, redPlayer.Y] = 1;
                            }
                    }
                    if (Input.KeyPressed(Keys.D))
                    {
                        place = grid[(redPlayer.X + 1 + width) % width, redPlayer.Y];
                        if (place == 0 || place == 4) redPlayer.X = (redPlayer.X + 1 + width) % width;
                        else if (place == 2)
                            while (place == 2)
                            {
                                place = grid[(redPlayer.X + 1 + width) % width, redPlayer.Y];
                                redPlayer.X = (redPlayer.X + 1 + width) % width;
                                if (place == 2) grid[redPlayer.X, redPlayer.Y] = 1;
                            }
                    }
                }
                if (redPlayer.X == bluePlayer.X && redPlayer.Y == bluePlayer.Y) isEnded = true;

                //Check if the players passed over a sand tile, if so they cannot move for the next 3 frames
                if (redGrounded == 0) 
                {
                    if (grid[redPlayer.X, redPlayer.Y] == 4) redGrounded = 3;
                }
                else redGrounded--;
                if (blueGrounded == 0)
                {
                    if (grid[bluePlayer.X, bluePlayer.Y] == 4) blueGrounded = 3;
                }
                else blueGrounded--;
                
                //Check if the players got stuck in any of the walls, is they did move them to the right till they are free
                while (grid[redPlayer.X, redPlayer.Y] == 1 || grid[redPlayer.X, redPlayer.Y] == 3)
                    redPlayer.X = (redPlayer.X + 1 + width) % width;
                while (grid[bluePlayer.X, bluePlayer.Y] == 1 || grid[bluePlayer.X, bluePlayer.Y] == 2)
                    bluePlayer.X = (bluePlayer.X + 1 + width) % width;
            }
        }

        //This function is called each frame of animation, like every 70 ms
        private void Update(object sender, EventArgs e)
        {
            //clear the screen
            bm.Clear(Color.Black);

            if (isEnded) End();
            Movement();
            ShowStuff();
            Render();

            //show the screen
            Canvas.Image = bitmap;
        }

        //This function gets called every 1 second to decrease the time left
        private void IncrementTimeLeft(object sender, EventArgs e)
        {
            if (isEnded == false) timeForPlay--;
        }

        //if form was closed exit the app
        private void GameForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }
    }
}
