using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asteroids
{
    public partial class Window : Form
    {
        Random random = new Random();
        Bitmap bitmap;
        Ship ship;
        List<Asteroid> asteroids;
        List<Laser> shots;
        bool shotDeleted, asteroidHit;
        int index, indexAst, score, timer;
        public Window()
        {
            InitializeComponent();
            Start();
        }

        private void Update(object sender, EventArgs e)
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            timer++;
            ShipEvents();
            LaserEvents();
            AsteroidEvents();
            Score.Text = "Score " + score;
            Canvas.Image = bitmap;
        }

        private void Start()
        {
            timer = 1;
            score = 0;
            Score.Parent = Canvas;
            Score.BackColor = Color.Transparent;
            Score.Location = new Point(0, 0);
            ship = new Ship(Canvas.Width / 2, Canvas.Height / 2);
            asteroids = new List<Asteroid>();
            shots = new List<Laser>();
            for (int i = 0; i < 5; i++)
            {
                int size = random.Next(60, 161);
                PointF pos = new PointF();
                do
                {
                    pos.X = random.Next(-100, Canvas.Width + 100);
                    pos.Y = random.Next(-100, Canvas.Height + 100);
                } while (pos.X > 0 && pos.X < Canvas.Width && pos.Y > 0 && pos.Y < Canvas.Height);
                AddAsteroid(pos, size);
            }
        }

        private void AddAsteroid(PointF pos, int size)
        {
            int vertices = random.Next(5, 11);
            int[] offset = new int[vertices];
            for (int i = 0; i < vertices; i++) offset[i] = random.Next(-size / 5, size / 5);
            PointF vel = new PointF();
            do
            {
                vel.X = random.Next(-20, 20) / 10f;
                vel.Y = random.Next(-20, 20) / 10f;
            } while (vel.X == 0 || vel.Y == 0);
            Asteroid asteroid = new Asteroid(pos.X, pos.Y, size, vertices, offset, vel.X, vel.Y);
            asteroids.Add(asteroid);
        }
        
        private void AsteroidRemains(PointF pos, int size)
        {
            score += size;
            if (size > 100)
            {
                AddAsteroid(pos, size / 3);
                AddAsteroid(pos, size / 3);
                AddAsteroid(pos, size / 3);
            }
            else if (size > 60)
            {
                AddAsteroid(pos, size / 2);
                AddAsteroid(pos, size / 2);
            }
        }

        private void LaserEvents()
        {
            foreach (Laser laser in shots)
            {
                bitmap = laser.Show(bitmap);
                laser.Move();
                if (laser.HitAsteroid(asteroids)[0] == 1) 
                {
                    asteroidHit = true;
                    indexAst = laser.HitAsteroid(asteroids)[1];
                    shots.Remove(laser);
                    index = shots.IndexOf(laser);
                    shotDeleted = true;
                    break;
                }
                if (laser.DeletShot(bitmap))
                {
                    shots.Remove(laser);
                    index = shots.IndexOf(laser);
                    shotDeleted = true;
                    break;
                }
            }
            if (shotDeleted)
            {
                foreach (Laser laser in shots)
                {
                    if (shots.IndexOf(laser) >= index)
                    {
                        bitmap = laser.Show(bitmap);
                        laser.Move();
                    }
                }
            }
        }

        private void ShipEvents()
        {
            bitmap = ship.Show(bitmap);
            ship.Move(bitmap);
            if (Input.KeyPressed(Keys.Space) && !ship.shooted) shots.Add(ship.Shoot());
            else if (!Input.KeyPressed(Keys.Space)) ship.shooted = false;
            if (ship.ShipDestroyed(asteroids)) Start();
        }

        private void AsteroidEvents()
        {
            foreach (Asteroid asteroid in asteroids)
            {
                bitmap = asteroid.Show(bitmap);
                asteroid.Move(bitmap);
                if(asteroidHit)
                {
                    AsteroidRemains(asteroids[indexAst].pos, asteroids[indexAst].size);
                    asteroids.RemoveAt(indexAst);
                    break;
                }
            }
            if (asteroidHit)
            {
                foreach (Asteroid asteroid in asteroids)
                {
                    //if (asteroids.IndexOf(asteroid) >= indexAst)
                    //{
                        bitmap = asteroid.Show(bitmap);
                        asteroid.Move(bitmap);
                    //}
                }
                asteroidHit = false;
            }
            if (asteroids.Count < 5 || timer % 1000 == 0)  
            {
                int size = random.Next(60, 161);
                PointF pos = new PointF();
                do
                {
                    pos.X = random.Next(-100, Canvas.Width + 100);
                    pos.Y = random.Next(-100, Canvas.Height + 100);
                } while (pos.X > 0 && pos.X < Canvas.Width && pos.Y > 0 && pos.Y < Canvas.Height);
                AddAsteroid(pos, size);
            }
        }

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
