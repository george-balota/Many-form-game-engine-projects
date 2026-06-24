using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MapGenerator
{
    class Map
    {
        Random r = new Random();
        public List<Room> rooms;
        float posx;
        float posy;
        int gap = 10;
        int chance = 5;
        public Map(float px, float py)
        {
            posx = px;
            posy = py;
            rooms = new List<Room>();
            rooms.Add(new Room(px, py));
        }
        public void Generate()
        {
            int count = rooms.Count;
            for (int i = 0; i < count; i++)
            {
                if (rooms[i].n && rooms[i].vn == null)
                {
                    Room temp = new Room(rooms[i].posx, rooms[i].posy - rooms[i].size - gap,
                        r.Next(chance) == 0 ? true : false,
                        true,
                        r.Next(chance) == 0 ? true : false,
                        r.Next(chance) == 0 ? true : false);
                    temp = Check(i, count, gap, temp, 's');
                    temp.vs = rooms[i];
                    rooms[i].vn = temp;
                    rooms.Add(temp);
                }
                if (rooms[i].s && rooms[i].vs == null)
                {
                    Room temp = new Room(rooms[i].posx, rooms[i].posy + rooms[i].size + gap,
                        true,
                        r.Next(chance) == 0 ? true : false,
                        r.Next(chance) == 0 ? true : false,
                        r.Next(chance) == 0 ? true : false);
                    temp = Check(i, count, gap, temp, 'n');
                    temp.vn = rooms[i];
                    rooms[i].vs = temp;
                    rooms.Add(temp);
                }
                if (rooms[i].w && rooms[i].vw == null)
                {
                    Room temp = new Room(rooms[i].posx - rooms[i].size - gap, rooms[i].posy,
                        r.Next(chance) == 0 ? true : false,
                        r.Next(chance) == 0 ? true : false,
                        r.Next(chance) == 0 ? true : false,
                        true);
                    temp = Check(i, count, gap, temp, 'e');
                    temp.ve = rooms[i];
                    rooms[i].vw = temp;
                    rooms.Add(temp);
                }
                if (rooms[i].e && rooms[i].ve == null)
                {
                    Room temp = new Room(rooms[i].posx + rooms[i].size + gap, rooms[i].posy,
                        r.Next(chance) == 0 ? true : false,
                        r.Next(chance) == 0 ? true : false,
                        true,
                        r.Next(chance) == 0 ? true : false);
                    temp = Check(i, count, gap, temp, 'w');
                    temp.vw = rooms[i];
                    rooms[i].ve = temp;
                    rooms.Add(temp);
                }
            }
            for (int i = 0; i < rooms.Count; i++)
            {
                for (int j = i + 1; j < rooms.Count; j++)
                {
                    if(rooms[i].posx == rooms[j].posx && rooms[i].posy == rooms[j].posy)
                    {
                        rooms.RemoveAt(i);
                    }
                }
            }
            if (count != rooms.Count)
            {
                if(rooms.Count > 50)
                {
                    rooms = new List<Room>();
                    rooms.Add(new Room(posx, posy));
                    Generate();
                }
                else Generate();
            }
            else
            {
                if (rooms.Count < 10)
                {
                    rooms = new List<Room>();
                    rooms.Add(new Room(posx, posy));
                    Generate();
                }
                else
                {
                    for (int i = 0; i < rooms.Count; i++)
                    {
                        rooms[i] = Check(i, rooms.Count, gap, rooms[i], ' ');
                        if (!rooms[i].n && !rooms[i].s && !rooms[i].w && !rooms[i].e) rooms.RemoveAt(i);
                    }
                    Debug.WriteLine(rooms.Count);
                    PrepareMinimap();
                }
            }
        }
        private void PrepareMinimap()
        {
            
        }
        private Room Check(int i, int count, int gap, Room temp, char c)
        {
            for (int j = 0; j < count; j++)
            {
                if (i != j)
                {
                    if (temp.n == false && temp.w == false && temp.e == false) break;
                    if (temp.n == true && c != 'n')
                    {
                        if (rooms[j].posy == (temp.posy - temp.size - gap) && rooms[j].posx == temp.posx)
                        {
                            if (rooms[j].s)
                            {
                                temp.vn = rooms[j];
                                rooms[j].vs = temp;
                            }
                            else
                            {
                                temp.n = false;
                                temp.vn = null;
                            }
                        }
                    }
                    if (temp.s == true && c != 's')
                    {
                        if (rooms[j].posy == (temp.posy + temp.size + gap) && rooms[j].posx == temp.posx)
                        {
                            if (rooms[j].n)
                            {
                                temp.vs = rooms[j];
                                rooms[j].vn = temp;
                            }
                            else
                            {
                                temp.s = false;
                                temp.vs = null;
                            }
                        }
                    }
                    if (temp.w == true && c != 'w')
                    {
                        if (rooms[j].posy == temp.posy && rooms[j].posx == (temp.posx - temp.size - gap))
                        {
                            if (rooms[j].e)
                            {
                                temp.vw = rooms[j];
                                rooms[j].ve = temp;
                            }
                            else
                            {
                                temp.w = false;
                                temp.vw = null;
                            }
                        }
                    }
                    if (temp.e == true && c != 'e')
                    {
                        if (rooms[j].posy == temp.posy && rooms[j].posx == (temp.posx + temp.size + gap))
                        {
                            if (rooms[j].w)
                            {
                                temp.ve = rooms[j];
                                rooms[j].vw = temp;
                            }
                            else
                            {
                                temp.e = false;
                                temp.ve = null;
                            }
                        }
                    }
                }
            }
            return temp;
        }
        public Bitmap RenderRaw(Bitmap b)
        {
            Graphics g = Graphics.FromImage(b);
            foreach (Room room in rooms)
            {
                float f = 0.33f;
                b = room.Render(b);
                if (room.n)
                {
                    g.DrawLine(Pens.Black, new PointF(room.p1.X + room.size * f, room.p1.Y),
                                           new PointF(room.p2.X - room.size * f, room.p2.Y));
                    g.DrawLine(Pens.White, new PointF(room.p1.X + room.size * f, room.p1.Y),
                                           new PointF(room.p1.X + room.size * f, room.p1.Y - gap));
                    g.DrawLine(Pens.White, new PointF(room.p2.X - room.size * f, room.p2.Y),
                                           new PointF(room.p2.X - room.size * f, room.p2.Y - gap));
                }
                if (room.s) g.DrawLine(Pens.Black, new PointF(room.p4.X + room.size * f, room.p4.Y),
                                                   new PointF(room.p3.X - room.size * f, room.p3.Y));
                if (room.w)
                {
                    g.DrawLine(Pens.Black, new PointF(room.p1.X, room.p1.Y + room.size * f),
                                           new PointF(room.p4.X, room.p4.Y - room.size * f));
                    g.DrawLine(Pens.White, new PointF(room.p1.X - gap, room.p1.Y + room.size * f),
                                           new PointF(room.p1.X, room.p1.Y + room.size * f));
                    g.DrawLine(Pens.White, new PointF(room.p4.X - gap, room.p4.Y - room.size * f),
                                           new PointF(room.p4.X, room.p4.Y - room.size * f));
                }
                if (room.e) g.DrawLine(Pens.Black, new PointF(room.p2.X, room.p2.Y + room.size * f),
                                                   new PointF(room.p3.X, room.p3.Y - room.size * f));
            } 
            g.Dispose();
            return b;
        }
        public Bitmap RenderMinimap(Bitmap b)
        {
            Graphics g = Graphics.FromImage(b);
            int w = b.Width / 4;
            int h = b.Height / 4;
            g.DrawRectangle(Pens.White, b.Width - w, 0, w - 1, h - 1);

            g.Dispose();
            return b;
        }
    }
    class Room
    {
        public bool n;
        public bool s;
        public bool w;
        public bool e;
        public Room vn;
        public Room vs;
        public Room vw;
        public Room ve;
        public int size = 60;
        public float posx;
        public float posy;
        public PointF p1;
        public PointF p2;
        public PointF p3;
        public PointF p4;
        public Room(float px, float py, bool n = true, bool s = true, bool w = true, bool e = true)
        {
            this.n = n;
            this.s = s;
            this.w = w;
            this.e = e;
            vn = null;
            vs = null;
            vw = null;
            ve = null;
            posx = px;
            posy = py;
            p1 = new PointF(posx - size * 0.5f, posy - size * 0.5f);
            p2 = new PointF(posx + size * 0.5f, posy - size * 0.5f);
            p3 = new PointF(posx + size * 0.5f, posy + size * 0.5f);
            p4 = new PointF(posx - size * 0.5f, posy + size * 0.5f);
        }
        public Bitmap Render(Bitmap b)
        {
            Graphics g = Graphics.FromImage(b);
            g.DrawLine(Pens.White, p1, p2);
            g.DrawLine(Pens.White, p3, p4);
            g.DrawLine(Pens.White, p1, p4);
            g.DrawLine(Pens.White, p2, p3);
            g.Dispose();
            return b;
        }
    }
}
