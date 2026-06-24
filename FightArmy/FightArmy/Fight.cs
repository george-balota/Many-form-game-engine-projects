using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FightArmy
{
    public partial class Fight : Form
    {
        Random rnd = new Random();
        List<Unit> army;
        Bitmap bCanvas;
        Graphics gCanvas;
        int epochs = 1;
        public Fight()
        {
            InitializeComponent();
            bCanvas = new Bitmap(Canvas.Width, Canvas.Height);
            gCanvas = Graphics.FromImage(bCanvas);
            army = new List<Unit>();
            //for (int i = 0; i < 300; i++)
            //{
            //    switch (rnd.Next(1,4))
            //    {
            //        case 1: army.Add(new Fighter(rnd.Next(bCanvas.Width), rnd.Next(bCanvas.Height))); break;
            //        case 2: army.Add(new Ninja(rnd.Next(bCanvas.Width), rnd.Next(bCanvas.Height))); break;
            //        case 3: army.Add(new Goblin(rnd.Next(bCanvas.Width), rnd.Next(bCanvas.Height))); break;
            //    }
            //}

            for (int i = 0; i < 80; i++)
                army.Add(new Ninja(rnd.Next(bCanvas.Width / 3), rnd.Next(bCanvas.Height)));
            for (int i = 0; i < 80; i++)
                army.Add(new Fighter(rnd.Next(bCanvas.Width / 3, 2 * bCanvas.Width / 3), rnd.Next(bCanvas.Height)));
            for (int i = 0; i < 80; i++)
                army.Add(new Goblin(rnd.Next(2 * bCanvas.Width / 3, bCanvas.Width), rnd.Next(bCanvas.Height)));
            army.Add(new God(rnd.Next(bCanvas.Width), rnd.Next(bCanvas.Height)));

            //army.Add(new Fighter(0, 0));
            //army.Add(new Dummy(bCanvas.Width / 2f, bCanvas.Height / 2f));
            Timer.Start();
            Input.LinkReferences(this, Canvas);
        }

        private void Update(object sender, EventArgs e)
        {
            Timer.Reset();
            if (Input.KeyPressed(Keys.Space)) epochs++;
            if (Input.KeyPressed(Keys.R)) epochs = 1;
            for (int i = 0; i < epochs; i++)
            {
                gCanvas.Clear(Color.Black);
                foreach (Unit unit in army)
                {
                    if (!OneAlliance())
                    {
                        if (unit.target == null)
                        {
                            //bool found = false;
                            //while (!found)
                            //{
                            //    int index = rnd.Next(army.Count);
                            //    if (unit != army[index] && unit.nAllinceID != army[index].nAllinceID)
                            //    {
                            //        found = true;
                            //        unit.target = army[index];
                            //    }
                            //}
                            int iclosest = -1;
                            float closest = float.MaxValue;
                            foreach (Unit target in army)
                            {
                                if (unit != target && unit.nAllinceID != target.nAllinceID) 
                                {
                                    float dist = (target.position - unit.position).Magnitude();
                                    if (dist < closest)
                                    {
                                        iclosest = army.IndexOf(target);
                                        closest = dist;
                                    }
                                }
                            }
                            unit.target = army[iclosest];
                        }
                        else
                        {
                            if ((unit.position - unit.target.position).Magnitude() -
                                (unit.fSize + unit.target.fSize) * 0.5f <= unit.fRange)
                            {
                                Battle(unit, unit.target);
                            }
                            else
                            {
                                unit.velocity = (unit.target.position - unit.position).Normalize();
                            }
                            if (unit.target.bDead) unit.target = null;
                        }
                    }
                    foreach (Unit unit2 in army)
                    {
                        if (unit != unit2)
                        {
                            float dist = (unit.position - unit2.position).Magnitude();
                            if (dist < (unit.fSize + unit2.fSize) * 0.5f)
                            {
                                Vector v = (unit.position - unit2.position).Normalize();
                                float overlap = dist - (unit.fSize + unit2.fSize) * 0.5f;
                                unit.position -= v * overlap * (unit2.fSize / (unit.fSize + unit2.fSize));
                                unit2.position += v * overlap * (unit.fSize / (unit.fSize + unit2.fSize)); ;
                            }
                        }
                    }
                    unit.Update(Timer.fElapsedTime);
                    unit.position += unit.velocity * unit.fSpeed * Timer.fElapsedTime;
                    //if (unit.position.x < 0f) unit.position.x = bCanvas.Width - 1;
                    //if (unit.position.y < 0f) unit.position.y = bCanvas.Height - 1;
                    //if (unit.position.x >= bCanvas.Width) unit.position.x = 0f;
                    //if (unit.position.y >= bCanvas.Height) unit.position.y = 0f;
                    if (unit.position.x < unit.fSize * 0.5f) unit.position.x = unit.fSize * 0.5f;
                    if (unit.position.y < unit.fSize * 0.5f) unit.position.y = unit.fSize * 0.5f;
                    if (unit.position.x >= bCanvas.Width - unit.fSize * 0.5f) unit.position.x = bCanvas.Width - 1 - unit.fSize * 0.5f;
                    if (unit.position.y >= bCanvas.Height - unit.fSize * 0.5f) unit.position.y = bCanvas.Height - 1 - unit.fSize * 0.5f;
                    unit.Render(gCanvas);
                }
                army.RemoveAll(unit => unit.bDead);
                Canvas.Image = bCanvas;
            }
            Input.UpdateKeys();
        }
        private bool OneAlliance()
        {
            int id = army[0].nAllinceID;
            for (int i = 1; i < army.Count; i++)
                if (army[i].nAllinceID != id) return false;
            return true;
        }
        private void Battle(Unit a, Unit b)
        {
            if (a.fAttackCooldown <= 0f)
            {
                if (!a.bStrike) a.bStrike = true;
                if (rnd.NextDouble() > b.fDodgeChance)
                {
                    float atk;
                    if (rnd.NextDouble() <= a.fCriticalChance)
                    {
                        atk = a.fCriticalDamage * a.fAttackDamage - b.fArmour;
                        b.fHealth -= atk > 0f ? atk : 0f;
                    }
                    else
                    {
                        atk = a.fAttackDamage - b.fArmour;
                        b.fHealth -= atk > 0f ? atk : 0f;
                    }
                    if (b.fHealth <= 0f) b.bDead = true;
                    if (atk > 0f) b.bDamaged = true;
                }
                a.fAttackCooldown = a.fAttackSpeed;
            }
        }
    }
}
