using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FightArmy
{
    abstract class Unit
    {
        public float fAttackDamage;
        public float fAttackSpeed;
        public float fAttackCooldown;
        public float fArmour;
        public float fHealth;
        public float fMana;
        public float fCriticalChance;
        public float fCriticalDamage;
        public float fDodgeChance;
        public float fRange;
        public float fSize;
        public float fSpeed;
        public int nAllinceID;
        public bool bDead;
        public bool bDamaged;
        public bool bStrike;
        public Color color;
        public Vector position;
        public Vector velocity;
        public Unit target;
        public Unit(float px, float py)
        {
            bDead = false;
            bDamaged = false;
            bStrike = false;
            target = null;
            position = new Vector(px, py);
            velocity = new Vector();
        }
        protected void RestoreStats(Unit b)
        {
            fAttackDamage = b.fAttackDamage;
            fAttackSpeed = b.fAttackSpeed;
            fAttackCooldown = b.fAttackCooldown;
            fArmour = b.fArmour;
            fHealth = fHealth < b.fHealth ? fHealth : b.fHealth;
            fCriticalChance = b.fCriticalChance;
            fCriticalDamage = b.fCriticalDamage;
            fDodgeChance = b.fDodgeChance;
            fRange = b.fRange;
            fSize = b.fSize;
            fSpeed = b.fSpeed;
        }
        public virtual void Update(float fElapsedTime)
        {
            fAttackCooldown -= fElapsedTime;
        }
        public virtual void Render(Graphics g)
        {
            if (bDamaged) 
                g.FillEllipse(Brushes.Red, position.x - fSize * 0.5f, position.y - fSize * 0.5f, fSize, fSize);
            else
                g.FillEllipse(new SolidBrush(color), position.x - fSize * 0.5f, position.y - fSize * 0.5f, fSize, fSize);
            Font font = new Font("Microsoft Sans Serif", 12f);
            SizeF s = g.MeasureString(fHealth + "", font);
            g.DrawString(fHealth + "", font, Brushes.White, position.x - s.Width * 0.5f, position.y - s.Height * 0.5f);
            bDamaged = false;
            bStrike = false;
        }
    }
    class Fighter : Unit
    {
        public float fAbilityCooldown = 10;
        public float fAbilityCurrentCooldown = 0;
        public float fAbilityActiveCooldown = 5;
        public float fAbilityActiveCurrentCooldown = 0;
        public bool bAbilityOn = false;
        public Unit before = null;
        public Fighter(float px, float py) : base(px, py) 
        {
            nAllinceID = 1;
            fAttackDamage = 15f;
            fAttackSpeed = 1f;
            fArmour = 10f;
            fHealth = 120f;
            fMana = 50f;
            fCriticalChance = 0.1f;
            fCriticalDamage = 1.5f;
            fDodgeChance = 0.05f;
            fRange = 20f;
            fSize = 50f;
            fSpeed = 80f;
            color = Color.Blue;
        }
        public override void Update(float fElapsedTime)
        {
            base.Update(fElapsedTime);
            if (!bAbilityOn)
            {
                if (fAbilityCurrentCooldown <= 0f && bStrike)
                {
                    bAbilityOn = true;
                    before = (Unit)MemberwiseClone();
                    // buffs
                    fSize *= 1.25f;
                    fAttackDamage *= 2f;
                    fAttackSpeed /= 2f;
                    fHealth *= 2f;
                    fAbilityActiveCurrentCooldown = fAbilityActiveCooldown;
                }
                else
                    fAbilityCurrentCooldown -= fElapsedTime;
            }
            else 
            {
                fAbilityActiveCurrentCooldown -= fElapsedTime;
                if (fAbilityActiveCurrentCooldown <= 0f)
                {
                    // debuffs
                    RestoreStats(before);
                    before = null;
                    fAbilityCurrentCooldown = fAbilityCooldown;
                    bAbilityOn = false;
                }
            }
        }
    }
    class Ninja : Unit
    {
        public Ninja(float px, float py) : base(px, py)
        {
            nAllinceID = 2;
            fAttackDamage = 10f;
            fAttackSpeed = 0.5f;
            fArmour = 0f;
            fHealth = 80f;
            fMana = 50f;
            fCriticalChance = 0.5f;
            fCriticalDamage = 3.5f;
            fDodgeChance = 0.2f;
            fRange = 10f;
            fSize = 30f;
            fSpeed = 100f;
            color = Color.Purple;
        }
    }
    class Goblin : Unit
    {
        public Goblin(float px, float py) : base(px, py)
        {
            nAllinceID = 3;
            fAttackDamage = 30f;
            fAttackSpeed = 1.5f;
            fArmour = 0f;
            fHealth = 250f;
            fMana = 50f;
            fCriticalChance = 0.05f;
            fCriticalDamage = 2f;
            fDodgeChance = 0.01f;
            fRange = 30f;
            fSize = 80f;
            fSpeed = 60f;
            color = Color.Green;
        }
    }
    class God : Unit
    {
        public God(float px, float py) : base(px, py)
        {
            nAllinceID = 4;
            fAttackDamage = 9999f;
            fAttackSpeed = 1.5f;
            fArmour = 0f;
            fHealth = 5000f;
            fMana = 50f;
            fCriticalChance = 0.25f;
            fCriticalDamage = 5f;
            fDodgeChance = 0.5f;
            fRange = 10f;
            fSize = 130f;
            fSpeed = 25f;
            color = Color.DarkRed;
        }
    }
    class Dummy : Unit
    {
        public Dummy(float px, float py) : base(px, py)
        {
            nAllinceID = 0;
            fAttackDamage = 0f;
            fAttackSpeed = 0f;
            fArmour = 0f;
            fHealth = 99999f;
            fMana = 0f;
            fCriticalChance = 0f;
            fCriticalDamage = 0f;
            fDodgeChance = 0f;
            fRange = 0f;
            fSize = 100f;
            fSpeed = 50f;
            color = Color.Magenta;
        }
    }
}
