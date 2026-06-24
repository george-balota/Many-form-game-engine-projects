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

namespace Shooter
{
    public partial class Shot : Form
    {
        public Shot()
        {
            InitializeComponent();
            PlatformShooter ps = new PlatformShooter();
            ps.Construct(this, 1200, 800);
        }
        class Player
        {
            public Vector vSize;
            public Vector vPos;
            public Vector vVel;
            public Bitmap bImg;
            public float fSpeed;
            public float fJumpforce;
            public float fGravityforce;
            public float fEdgegap;
            public float fFriction;
            public float fRange;
            public float fDamaged;
            public float fHitForce;
            public float fAttackSpeed;
            public float fACD;
            public float fShootAnimTime;
            public float fSCD;
            public float fIntangibleTime;
            public float fICD;
            public float fDashSpeed;
            public float fDashTime;
            public float fDCD;
            public int nFacing;
            public int nJumps;
            public int nTotaljumps;
            public int nKeyConfig;
            public bool bDownslide;
            public bool bGrounded;
            public Player(Bitmap img, float px, float py)
            {
                vSize = new Vector(50, 100);
                vPos = new Vector(px, py);
                vVel = new Vector();
                if (img != null) bImg = new Bitmap(img, (int)vSize.x, (int)vSize.y);
                fSpeed = 50f;
                fJumpforce = 700f;
                fGravityforce = 30f;
                nTotaljumps = 3;
                fEdgegap = 5f;
                fFriction = 0.925f;
                fRange = 100f;
                fHitForce = 500f;
                fAttackSpeed = 1f;
                fShootAnimTime = 0.1f;
                fDashSpeed = 500f;
                fIntangibleTime = 0.25f;
                fDashTime = 2f;
            }
            public void CollisionPlatform(List<Platform> ps)
            {
                foreach (Platform p in ps)
                {
                    if (p.vPos.y - p.vSize.y * 0.5f + fEdgegap > vPos.y + vSize.y * 0.5f &&
                        p.vPos.x - p.vSize.x * 0.5f < vPos.x + vSize.x * 0.5f &&
                        p.vPos.x + p.vSize.x * 0.5f > vPos.x - vSize.x * 0.5f &&
                        p.vPos.y - p.vSize.y * 0.5f < vPos.y + vSize.y * 0.5f && vVel.y > 0f && !bDownslide)
                    {
                        bGrounded = true;
                        vPos.y = -vSize.y * 0.5f + p.vPos.y - p.vSize.y * 0.5f;
                        vVel.y = 0f; ;
                    }
                }
            }
            public void CollisionGround(List<Ground> gs)
            {
                foreach (Ground g in gs)
                {
                    if (g.vPos.y - g.vSize.y * 0.5f < vPos.y + vSize.y * 0.5f &&
                        g.vPos.x - g.vSize.x * 0.5f < vPos.x + vSize.x * 0.5f &&
                        g.vPos.x + g.vSize.x * 0.5f > vPos.x - vSize.x * 0.5f &&
                        g.vPos.y + g.vSize.y * 0.5f > vPos.y - vSize.y * 0.5f)
                    {
                        Vector offset = (g.vSize + vSize) * 0.5f - (g.vPos - vPos);
                        Vector direction = new Vector(1f, 1f);
                        if (vPos.x > g.vPos.x)
                        {
                            offset.x = g.vSize.x + vSize.x - offset.x;
                            direction.x = -1f;
                        }
                        if (vPos.y > g.vPos.y)
                        {
                            offset.y = g.vSize.y + vSize.y - offset.y;
                            direction.y = -1f;
                        }
                        if (Math.Abs(offset.x - offset.y) < 0.1f)
                        {
                            vPos.x -= offset.x * direction.x;
                            vPos.y -= offset.y * direction.y;
                            vVel.x = 0f;
                            vVel.y = 0f;
                            bGrounded = true;
                        }
                        else
                        {
                            if (offset.x < offset.y)
                            {
                                vPos.x -= offset.x * direction.x;
                                vVel.x = 0f;
                            }
                            else
                            {
                                bGrounded = true;
                                vPos.y -= offset.y * direction.y;
                                vVel.y = 0f;
                            }
                        }
                    }
                }
            }
            public void Controller(float fixedstamp, Player p)
            {
                if (nKeyConfig == 1)
                {
                    if (Input.KeyPressed(Keys.Up))
                    {
                        if (nJumps < nTotaljumps)
                        {
                            vVel.y = -fJumpforce;
                            nJumps++;
                        }
                        nFacing = 3;
                    }
                    if (Input.KeyHeld(Keys.Down))
                    {
                        vVel.y += fSpeed * fixedstamp;
                        bDownslide = true;
                        nFacing = 1;
                    }
                    if (Input.KeyHeld(Keys.Right))
                    {
                        vVel.x += fSpeed * fixedstamp;
                        nFacing = 0;
                    }
                    if (Input.KeyHeld(Keys.Left))
                    {
                        vVel.x -= fSpeed * fixedstamp;
                        nFacing = 2;
                    }
                    if (Input.KeyPressed(Keys.X) && fACD <= 0f)
                    {
                        Shooting(p);
                    }
                    if (Input.KeyPressed(Keys.Z) && fDCD <= 0f)
                    {
                        fICD = fIntangibleTime;
                        fDCD = fDashTime;
                        Vector dashdir = new Vector();
                        if (Input.KeyHeld(Keys.Up)) dashdir.y += -1f;
                        if (Input.KeyHeld(Keys.Right)) dashdir.x += 1f;
                        if (Input.KeyHeld(Keys.Down)) dashdir.y += 1f;
                        if (Input.KeyHeld(Keys.Left)) dashdir.x += -1f;
                        dashdir.Normalize();
                        vVel += fDashSpeed * dashdir;
                    }
                }
                if (nKeyConfig == 2)
                {
                    if (Input.KeyPressed(Keys.W))
                    {
                        if (nJumps < nTotaljumps)
                        {
                            vVel.y = -fJumpforce;
                            nJumps++;
                        }
                        nFacing = 3;
                    }
                    if (Input.KeyHeld(Keys.S))
                    {
                        vVel.y += fSpeed * fixedstamp;
                        bDownslide = true;
                        nFacing = 1;
                    }
                    if (Input.KeyHeld(Keys.D))
                    {
                        vVel.x += fSpeed * fixedstamp;
                        nFacing = 0;
                    }
                    if (Input.KeyHeld(Keys.A))
                    {
                        vVel.x -= fSpeed * fixedstamp;
                        nFacing = 2;
                    }
                    if (Input.KeyPressed(Keys.P) && fACD <= 0f)
                    {
                        Shooting(p);
                    }
                    if (Input.KeyPressed(Keys.O) && fDCD <= 0f)
                    {
                        fICD = fIntangibleTime;
                        fDCD = fDashTime;
                        Vector dashdir = new Vector();
                        if (Input.KeyHeld(Keys.W)) dashdir.y += -1f;
                        if (Input.KeyHeld(Keys.D)) dashdir.x += 1f;
                        if (Input.KeyHeld(Keys.S)) dashdir.y += 1f;
                        if (Input.KeyHeld(Keys.A)) dashdir.x += -1f;
                        dashdir.Normalize();
                        vVel += fDashSpeed * dashdir;
                    }
                }
            }
            public void Shooting(Player p)
            {
                Vector dr = vPos + fRange * Vector.VectorFromAngle((float)Math.PI * 0.5f * nFacing);
                Vector mid = vPos.Lerp(dr);
                float rng = (vPos - dr).Magnitude();
                float dp = (dr - vPos).Normalize().Dot((p.vPos - vPos).Normalize());
                float dx = Math.Max(Math.Max((p.vPos.x - p.vSize.x * 0.5f) - mid.x, 0), mid.x - (p.vPos.x + p.vSize.x * 0.5f));
                float dy = Math.Max(Math.Max((p.vPos.y - p.vSize.y * 0.5f) - mid.y, 0), mid.y - (p.vPos.y + p.vSize.y * 0.5f));
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist < rng * 0.5f && dp > 0.5f && p.fICD <= 0f) 
                {
                    p.vVel = (p.vPos - vPos).Normalize() * fHitForce * (p.fDamaged + 1f);
                    p.fDamaged += 0.5f;
                }
                fACD = 1f / fAttackSpeed;
                fSCD = fShootAnimTime;
            }
            public void Update(float fElapsedTime, float w, float h, List<Platform> ps, List<Ground> gs, Player p)
            {
                float fixedstamp = 60f * fElapsedTime;
                fDCD -= fElapsedTime;
                fICD -= fElapsedTime;
                fACD -= fElapsedTime;
                fSCD -= fElapsedTime;
                bGrounded = false;
                bDownslide = false;
                Controller(fixedstamp, p);
                vVel.y += fGravityforce * fixedstamp;
                float pposy = vPos.y;
                vPos += vVel * fElapsedTime;
                vVel.x *= (float)Math.Pow(fFriction, fixedstamp);
                if (Math.Abs(vVel.x) < 1f) vVel.x = 0f;
                if (Math.Abs(vVel.y) < 1f) vVel.y = 0f;
                fEdgegap = (vPos.y - pposy + 1f > 1f) ? vPos.y - pposy + 1f : 1f;
                CollisionPlatform(ps);
                CollisionGround(gs);
                if (vPos.y >= h - vSize.y * 0.5f)
                {
                    vPos.y = h - vSize.y * 0.5f;
                    vVel.y = 0f;
                    bGrounded = true;
                }
                if (bGrounded) nJumps = 0;
            }
            public void Render(Graphics g)
            {
                if (bImg != null)
                {
                    g.DrawImage(bImg, (vPos - vSize * 0.5f).AsPoint());
                }
                else
                {
                    if (fICD > 0f) g.FillRectangle(Brushes.Blue, vPos.x - vSize.x * 0.5f, vPos.y - vSize.y * 0.5f, vSize.x, vSize.y);
                    else g.FillRectangle(Brushes.DarkRed, vPos.x - vSize.x * 0.5f, vPos.y - vSize.y * 0.5f, vSize.x, vSize.y);
                    if (nFacing == 0)
                    {
                        g.FillRectangle(Brushes.White, vPos.x, vPos.y - 5f, fRange * 0.5f, 10f);
                        if (fSCD > 0f) g.FillEllipse(Brushes.Yellow, vPos.x, vPos.y - fRange * 0.5f, fRange, fRange);
                    }
                    if (nFacing == 1)
                    {
                        g.FillRectangle(Brushes.White, vPos.x - 5f, vPos.y, 10f, fRange * 0.5f);
                        if (fSCD > 0f) g.FillEllipse(Brushes.Yellow, vPos.x - fRange * 0.5f, vPos.y, fRange, fRange);
                    }
                    if (nFacing == 2)
                    {
                        g.FillRectangle(Brushes.White, vPos.x - fRange * 0.5f, vPos.y - 5f, fRange * 0.5f, 10f);
                        if (fSCD > 0f) g.FillEllipse(Brushes.Yellow, vPos.x - fRange, vPos.y - fRange * 0.5f, fRange, fRange);
                    }
                    if (nFacing == 3)
                    {
                        g.FillRectangle(Brushes.White, vPos.x - 5f, vPos.y - fRange * 0.5f, 10f, fRange * 0.5f);
                        if (fSCD > 0f) g.FillEllipse(Brushes.Yellow, vPos.x - fRange * 0.5f, vPos.y - fRange, fRange, fRange);
                    }
                }
            }
        }
        class Platform
        {
            public Vector vSize;
            public Vector vPos;
            public Bitmap bImg;
            public Platform(Bitmap img, float px, float py)
            {
                vSize = new Vector(100, 5);
                vPos = new Vector(px, py);
                if (img != null) bImg = new Bitmap(img, (int)vSize.x, (int)vSize.y);
            }
            public void Render(Graphics g)
            {
                if (bImg != null)
                {
                    g.DrawImage(bImg, (vPos - vSize * 0.5f).AsPoint());
                }
                else
                {
                    g.FillRectangle(Brushes.Green, vPos.x - vSize.x * 0.5f, vPos.y - vSize.y * 0.5f, vSize.x, vSize.y);
                }
            }
        }
        class Ground
        {
            public Vector vSize;
            public Vector vPos;
            public Bitmap bImg;
            public Ground(Bitmap img, float px, float py)
            {
                vSize = new Vector(200, 100);
                vPos = new Vector(px, py);
                if (img != null) bImg = new Bitmap(img, (int)vSize.x, (int)vSize.y);
            }
            public void Render(Graphics g)
            {
                if (bImg != null)
                {
                    g.DrawImage(bImg, (vPos - vSize * 0.5f).AsPoint());
                }
                else
                {
                    g.FillRectangle(Brushes.DarkMagenta, vPos.x - vSize.x * 0.5f, vPos.y - vSize.y * 0.5f, vSize.x, vSize.y);
                }
            }
        }
        class PlatformShooter : FormGameEngine
        {
            bool debugmode;
            List<Vector> path;
            Player p1;
            Player p2;
            List<Platform> platforms;
            List<Ground> grounds;
            Ground selected;
            public PlatformShooter()
            {
                AppName = "PlatformShooter";
            }
            public override void OnUserCreate()
            {
                p1 = new Player(null, ScreenWidth() * 0.3f, ScreenHeight() * 0.5f);
                p2 = new Player(null, ScreenWidth() * 0.5f, ScreenHeight() * 0.5f);
                p1.nKeyConfig = 1;
                p2.nKeyConfig = 2;
                platforms = new List<Platform>();
                for (int i = 0; i < 5; i++)
                {
                    Vector v = new Vector(rnd.Next(ScreenWidth()), rnd.Next(ScreenHeight()));
                    platforms.Add(new Platform(null, v.x, v.y));
                }
                grounds = new List<Ground>();
                grounds.Add(new Ground(null, 600, 500));
                grounds.Add(new Ground(null, 350, 500));
                path = new List<Vector>();
            }
            public override void OnUserUpdate(float fElapsedTime)
            {
                //for (int i = 0; i < 20000000; i++) { }   // 15fps
                //for (int i = 0; i < 10000000; i++) { }   // 30fps
                //for (int i = 0; i < 3000000; i++) { }    // 60fps
                if (Input.KeyPressed(Keys.Tab)) debugmode = !debugmode;
                gCanvas.Clear(Color.Black);
                p1.Update(fElapsedTime, ScreenWidth(), ScreenHeight(), platforms, grounds, p2);
                p2.Update(fElapsedTime, ScreenWidth(), ScreenHeight(), platforms, grounds, p1);
                foreach (Ground ground in grounds)
                    ground.Render(gCanvas);
                foreach (Platform platform in platforms)
                    platform.Render(gCanvas);
                p1.Render(gCanvas);
                p2.Render(gCanvas);


                path.Add(p1.vPos);
                path.Add(p2.vPos);
                if (path.Count > 200) path.RemoveAt(0);
                if (path.Count > 200) path.RemoveAt(0);
                if (debugmode) 
                {
                    if (Input.KeyPressed(MouseButtons.Left))
                        foreach (Ground gr in grounds)
                            if (!Input.MousePos().OutsideBounds(gr.vPos.x - gr.vSize.x * 0.5f, gr.vPos.y - gr.vSize.y * 0.5f, 
                                                                gr.vPos.x + gr.vSize.x * 0.5f, gr.vPos.y + gr.vSize.y * 0.5f)) selected = gr;
                    if (Input.KeyHeld(MouseButtons.Left) && selected != null) selected.vPos += Input.MousePos() - Input.PMousePos();
                    if (Input.KeyReleased(MouseButtons.Left)) selected = null;
                    Font font = new Font("Microsoft Serif Sans", 12f);
                    string text = "Pos: X=" + (int)p1.vPos.x + " Y=" + (int)p1.vPos.y + "\n" +
                                  "Vel: X=" + (int)p1.vVel.x + " Y=" + (int)p1.vVel.y + "\n" +
                                  "Grounded: " + p1.bGrounded + "\n" +
                                  "JumpsLeft: " + (p1.nTotaljumps - p1.nJumps) + "\n" +
                                  "Damaged: " + p1.fDamaged;
                    SizeF size = gCanvas.MeasureString(text, font);
                    gCanvas.DrawString(text, font, Brushes.White, p1.vPos.x - size.Width * 0.5f, p1.vPos.y - size.Height * 0.5f);
                    gCanvas.DrawRectangle(Pens.White, p1.vPos.x - p1.vSize.x * 0.5f, p1.vPos.y - p1.vSize.y * 0.5f, p1.vSize.x, p1.vSize.y);
                    text = "Pos: X=" + (int)p2.vPos.x + " Y=" + (int)p2.vPos.y + "\n" +
                           "Vel: X=" + (int)p2.vVel.x + " Y=" + (int)p2.vVel.y + "\n" +
                           "Grounded: " + p2.bGrounded + "\n" +
                           "JumpsLeft: " + (p2.nTotaljumps - p2.nJumps) + "\n" +
                           "Damaged: " + p2.fDamaged;
                    size = gCanvas.MeasureString(text, font);
                    gCanvas.DrawString(text, font, Brushes.White, p2.vPos.x - size.Width * 0.5f, p2.vPos.y - size.Height * 0.5f);
                    gCanvas.DrawRectangle(Pens.White, p2.vPos.x - p2.vSize.x * 0.5f, p2.vPos.y - p2.vSize.y * 0.5f, p2.vSize.x, p2.vSize.y);
                    Vector dr = p1.vPos + p1.fRange * Vector.VectorFromAngle((float)Math.PI * 0.5f * p1.nFacing);
                    Vector mid = p1.vPos.Lerp(dr);
                    float rng = (p1.vPos - dr).Magnitude();
                    gCanvas.DrawEllipse(Pens.White, mid.x - rng * 0.5f, mid.y - rng * 0.5f, rng, rng);
                    dr = p2.vPos + p2.fRange * Vector.VectorFromAngle((float)Math.PI * 0.5f * p2.nFacing);
                    mid = p2.vPos.Lerp(dr);
                    rng = (p2.vPos - dr).Magnitude();
                    gCanvas.DrawEllipse(Pens.White, mid.x - rng * 0.5f, mid.y - rng * 0.5f, rng, rng);
                    foreach (Ground gr in grounds)
                    {
                        gCanvas.DrawRectangle(Pens.White, gr.vPos.x - gr.vSize.x * 0.5f, gr.vPos.y - gr.vSize.y * 0.5f, gr.vSize.x, gr.vSize.y);
                        gCanvas.FillEllipse(Brushes.White, gr.vPos.x - 2f, gr.vPos.y - 2f, 4f, 4f);
                    }
                    foreach (Platform pf in platforms)
                    {
                        gCanvas.DrawRectangle(Pens.White, pf.vPos.x - pf.vSize.x * 0.5f, pf.vPos.y - pf.vSize.y * 0.5f, pf.vSize.x, p1.fEdgegap > p2.fEdgegap ? p1.fEdgegap : p2.fEdgegap);
                        gCanvas.FillEllipse(Brushes.White, pf.vPos.x - 2f, pf.vPos.y - 2f, 4f, 4f);
                    }
                    foreach (Vector v in path)
                        gCanvas.FillEllipse(Brushes.White, v.x - 2f, v.y - 2f, 4f, 4f);
                }
            }
        }
    }
}
