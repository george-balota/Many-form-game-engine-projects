using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.ES10;
using OpenTK.Input;

namespace OpenGL_TK
{
    class Game : GameWindow
    {
        public Game(int width, int height, string title) : base(width, height, GraphicsMode.Default, title) { }
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            KeyboardState input = Keyboard.GetState();
            if (input.IsKeyDown(Key.Escape))
            {
                Exit();
            }
            //if (input.IsKeyDown(Key.F))
            //{
                Console.WriteLine(UpdateFrequency);
            //}
            if (input.IsKeyDown(Key.Q))
            {
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height; y++)
                    {
                        
                    }
                }
            }
            //base.OnUpdateFrame(e);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            using (Game game = new Game(800, 600, "DemoOpenGL"))
            {
                game.Run();
            }
        }
    }
}
