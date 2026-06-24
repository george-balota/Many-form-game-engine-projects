using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniAdventure
{
    class Adventure : FormGameEngine
    {
        World main;
        Player player;
        Monster monster;
        Sprite playerSprite;
        public override void OnUserCreate()
        {
            AppName = "Zelda";
            main = new World(this);
            main.GenerateMap(50, 50);
            playerSprite = new Sprite("../../playerSprite.png");
            player = new Player(Vector.Zero, new Vector(24, 24));
            monster = new Monster(new Vector(100, 100), new Vector(24, 24));
            player.userControl = true;

            Animation idleDown = new Animation(Animation.CutIntoFrames(playerSprite, 0, 0, 120, 130, 3));
            idleDown.SetFrameTimes(2f, 0.1f, 0.1f);

            Animation idleLeft = new Animation(Animation.CutIntoFrames(playerSprite, 0, 130, 120, 130, 3));
            idleLeft.SetFrameTimes(2f, 0.1f, 0.1f);

            Animation idleUp = new Animation(Animation.CutIntoFrames(playerSprite, 0, 260, 120, 130, 1));
            idleUp.SetFrameTimes(0f);

            Animation idleRight = new Animation(Animation.CutIntoFrames(playerSprite, 0, 390, 120, 130, 3));
            idleRight.SetFrameTimes(2f, 0.1f, 0.1f);

            Animation runDown = new Animation(Animation.CutIntoFrames(playerSprite, 0, 520, 120, 130, 10));
            runDown.SetFrameTimes(0.1f);

            Animation runLeft = new Animation(Animation.CutIntoFrames(playerSprite, 0, 650, 120, 130, 10));
            runLeft.SetFrameTimes(0.1f);

            Animation runUp = new Animation(Animation.CutIntoFrames(playerSprite, 0, 780, 120, 130, 10));
            runUp.SetFrameTimes(0.1f);

            Animation runRight = new Animation(Animation.CutIntoFrames(playerSprite, 0, 910, 120, 130, 10));
            runRight.SetFrameTimes(0.1f);

            player.AddAnimation(idleDown, AnimationState.IdleDown);
            player.AddAnimation(idleLeft, AnimationState.IdleLeft);
            player.AddAnimation(idleUp, AnimationState.IdleUp);
            player.AddAnimation(idleRight, AnimationState.IdleRight);
            player.AddAnimation(runDown, AnimationState.RunDown);
            player.AddAnimation(runLeft, AnimationState.RunLeft);
            player.AddAnimation(runUp, AnimationState.RunUp);
            player.AddAnimation(runRight, AnimationState.RunRight);

            monster.AddAnimation(idleDown, AnimationState.IdleDown);
            monster.AddAnimation(idleLeft, AnimationState.IdleLeft);
            monster.AddAnimation(idleUp, AnimationState.IdleUp);
            monster.AddAnimation(idleRight, AnimationState.IdleRight);
            monster.AddAnimation(runDown, AnimationState.RunDown);
            monster.AddAnimation(runLeft, AnimationState.RunLeft);
            monster.AddAnimation(runUp, AnimationState.RunUp);
            monster.AddAnimation(runRight, AnimationState.RunRight);

        }
        public override void OnUserUpdate(float fElapsedTime)
        {
            Clear(Pixel.Black);
            if (Input.KeyHeld(Keys.Space)) 
            {
                //monster.MoveToLocation(player.pos);
                main.camera.Follow(player.pos + player.size / 2);
            }

            player.Update(main.map);

            //monster.Update(main.map);

            //main.camera.Follow(player.pos + player.size / 2f);

            main.RenderMap();

            player.Render(this, player.pos, main.camera);
            
            //monster.Render(this, monster.pos - main.camera);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Adventure adventure = new Adventure();
            adventure.Construct(300, 200, 4, 4);
        }
    }
}
