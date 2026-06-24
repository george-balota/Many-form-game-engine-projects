using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Collider
{
    public bool bSolid;
    public bool bImovable;
    public Vector pos;
    public Vector size;
    public Collider(Vector p, float w, float h)
    {
        pos = p;
        size = new Vector(w, h);
        bSolid = true;
        bImovable = false;
    }
}

static class CollisionManager
{
    public static List<Collider> objects = new List<Collider>();
    public static void CheckCollisions()
    {
        for (int i = 0; i < objects.Count; i++)
        {
            for (int j = i + 1; j < objects.Count; j++)
            {
                Vector[] pointsi = new Vector[]
                {
                    new Vector(objects[i].pos.x - objects[i].size.x * 0.5f, objects[i].pos.y - objects[i].size.y * 0.5f),
                    new Vector(objects[i].pos.x + objects[i].size.x * 0.5f, objects[i].pos.y - objects[i].size.y * 0.5f),
                    new Vector(objects[i].pos.x + objects[i].size.x * 0.5f, objects[i].pos.y + objects[i].size.y * 0.5f),
                    new Vector(objects[i].pos.x - objects[i].size.x * 0.5f, objects[i].pos.y + objects[i].size.y * 0.5f)
                };
                Vector[] pointsj = new Vector[]
                {
                    new Vector(objects[j].pos.x - objects[j].size.x * 0.5f, objects[j].pos.y - objects[j].size.y * 0.5f),
                    new Vector(objects[j].pos.x + objects[j].size.x * 0.5f, objects[j].pos.y - objects[j].size.y * 0.5f),
                    new Vector(objects[j].pos.x + objects[j].size.x * 0.5f, objects[j].pos.y + objects[j].size.y * 0.5f),
                    new Vector(objects[j].pos.x - objects[j].size.x * 0.5f, objects[j].pos.y + objects[j].size.y * 0.5f)
                };
                float overlap = float.MaxValue;
                Vector dir = new Vector();
                for (int s = 0; s < 2; s++)
                {
                    if(s==1)Utility.Swap(ref pointsi, ref pointsj);
                    for (int p = 0; p < 4; p++)
                    {
                        Vector axp = new Vector(-(pointsi[(p + 1) % 4].y - pointsi[p].y), pointsi[(p + 1) % 4].x - pointsi[p].x).Normalize();
                        float min_r1 = float.MaxValue;
                        float max_r1 = float.MinValue;
                        for (int pt = 0; pt < 4; pt++)
                        {
                            float dot = pointsi[pt].Dot(axp);
                            min_r1 = Math.Min(min_r1, dot);
                            max_r1 = Math.Max(max_r1, dot);
                        }
                        float min_r2 = float.MaxValue;
                        float max_r2 = float.MinValue;
                        for (int pt = 0; pt < 4; pt++)
                        {
                            float dot = pointsj[pt].Dot(axp);
                            min_r2 = Math.Min(min_r2, dot);
                            max_r2 = Math.Max(max_r2, dot);
                        }
                        float tovl = Math.Min(max_r1, max_r2) - Math.Max(min_r1, min_r2);
                        if (tovl < overlap)
                        {
                            overlap = tovl;
                            dir = axp;
                        }
                    }
                }
                if(overlap > 0f)
                {
                    Vector cd = (objects[i].pos - objects[j].pos).Normalize();
                    if (cd.Dot(dir) < 0f) dir *= -1f;
                    if(objects[j].bImovable)
                    {
                        objects[i].pos.x += overlap * dir.x;
                        objects[i].pos.y += overlap * dir.y;
                    }
                    else
                    {
                        objects[j].pos.x -= overlap * dir.x;
                        objects[j].pos.y -= overlap * dir.y;
                    }
                }
            }
        }
    }
}

//Vector resolve = new Vector();
//Collider a = objects[ii];
//Collider b = objects[jj];
//float overlap = float.MaxValue;
//bool thisShape = true;
//for (int i = 0; i < 2; i++)
//{
//    //if (i == 1)
//    //{
//    //    Collider aux = a;
//    //    a = b;
//    //    b = aux;
//    //}
//    for (int j = 0; j < a.points.Length; j++)
//    {
//        int jjj = (j + 1) % a.points.Length;
//        Vector axisProj = new Vector(-(a.points[jjj].y - a.points[j].y), a.points[jjj].x - a.points[j].x);
//        axisProj.Normalize();
//        float min_r1 = float.MaxValue;
//        float max_r1 = float.MinValue;
//        for (int p = 0; p < a.points.Length; p++)
//        {
//            float dot = a.points[p].Dot(axisProj);
//            min_r1 = Math.Min(min_r1, dot);
//            max_r1 = Math.Max(max_r1, dot);
//        }
//        float min_r2 = float.MaxValue;
//        float max_r2 = float.MinValue;
//        for (int p = 0; p < b.points.Length; p++)
//        {
//            float dot = b.points[p].Dot(axisProj);
//            min_r2 = Math.Min(min_r2, dot);
//            max_r2 = Math.Max(max_r2, dot);
//        }
//        overlap = Math.Min(Math.Min(max_r1, max_r2) - Math.Max(min_r1, min_r2), overlap);
//        if (!(max_r2 >= min_r1 && max_r1 >= min_r2))
//        {
//            thisShape = false;
//            break;
//        }
//    }
//}
//if (thisShape)
//{
//    Vector centera = new Vector();
//    for (int i = 0; i < a.points.Length; i++) centera += a.points[i];
//    centera /= a.points.Length;
//    Vector centerb = new Vector();
//    for (int i = 0; i < b.points.Length; i++) centerb += b.points[i];
//    centerb /= b.points.Length;
//    Vector d = (centerb - centera).Normalize();
//    resolve = -overlap * d;
//}
//a.centre += resolve;