using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConvexCollision
{
    class ConvexShape
    {
        List<PointF> points = new List<PointF>();
        PointF centre;
        float angle;
        float radius;
        float speed;
        int numOfPoints;
        public bool active;
        public ConvexShape(int numOfPoints, float radius, float originX, float originY)
        {
            speed = 2.5f;
            centre = new PointF(originX, originY);
            this.numOfPoints = numOfPoints;
            this.radius = radius;
            Recalculate();
        }
        private void Recalculate()
        {
            points.Clear();
            float ang = (float)(2 * Math.PI / numOfPoints);
            for (int i = 0; i < numOfPoints; i++)
            {
                PointF newPoint = new PointF
                {
                    X = (float)(centre.X + radius * Math.Cos(angle + ang * i - Math.PI / 2)),
                    Y = (float)(centre.Y + radius * Math.Sin(angle + ang * i - Math.PI / 2))
                };
                points.Add(newPoint);
            }
        }
        public void Update()
        {
            if (active)
            {
                if (Input.KeyPressed(Keys.Right)) angle += 0.05f;
                if (Input.KeyPressed(Keys.Left)) angle -= 0.05f;
                if (Input.KeyPressed(Keys.Up) || Input.KeyPressed(Keys.Down))
                {
                    PointF vec = new PointF(points[0].X - centre.X, points[0].Y - centre.Y);
                    float mag = (float)Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y);
                    vec.X /= mag;
                    vec.Y /= mag;
                    if (Input.KeyPressed(Keys.Up))
                    {
                        centre.X += vec.X * speed;
                        centre.Y += vec.Y * speed;
                    }
                    else
                    {
                        centre.X -= vec.X * speed;
                        centre.Y -= vec.Y * speed;
                    }
                }
            }
        }
        public void CollisionSAT(List<ConvexShape> other)
        {
            foreach (ConvexShape shape in other)
            {
                if (shape != this)
                {
                    ConvexShape a = this;
                    ConvexShape b = shape;
                    float overlap = float.MaxValue;
                    bool thisShape = true;
                    for (int i = 0; i < 2; i++)
                    {
                        if (i == 1)
                        {
                            ConvexShape aux = a;
                            a = b;
                            b = aux;
                        }
                        for (int j = 0; j < a.numOfPoints; j++)
                        {
                            int jj = (j + 1) % a.numOfPoints;
                            PointF axisProj = new PointF(-(a.points[jj].Y - a.points[j].Y), a.points[jj].X - a.points[j].X);

                            float dd = (float)Math.Sqrt(axisProj.X * axisProj.X + axisProj.Y * axisProj.Y);
                            axisProj = new PointF(axisProj.X / dd, axisProj.Y / dd);

                            float min_r1 = float.MaxValue, max_r1 = float.MinValue;
                            for (int p = 0; p < a.numOfPoints; p++)
                            {
                                float dot = a.points[p].X * axisProj.X + a.points[p].Y * axisProj.Y;
                                min_r1 = Math.Min(min_r1, dot);
                                max_r1 = Math.Max(max_r1, dot);
                            }
                            float min_r2 = float.MaxValue, max_r2 = float.MinValue;
                            for (int p = 0; p < b.numOfPoints; p++)
                            {
                                float dot = b.points[p].X * axisProj.X + b.points[p].Y * axisProj.Y;
                                min_r2 = Math.Min(min_r2, dot);
                                max_r2 = Math.Max(max_r2, dot);
                            }
                            overlap = Math.Min(Math.Min(max_r1, max_r2) - Math.Max(min_r1, min_r2), overlap);
                            if (!(max_r2 >= min_r1 && max_r1 >= min_r2))
                            {
                                thisShape = false;
                                break;
                            }
                        }
                    }
                    if (thisShape)
                    {
                        PointF d = new PointF(b.centre.X - a.centre.X, b.centre.Y - a.centre.Y);
                        float s = (float)Math.Sqrt(d.X * d.X + d.Y * d.Y);
                        centre.X += overlap * d.X / s;
                        centre.Y += overlap * d.Y / s;
                    }
                }
            }
        }
        public void CollisionDIAG(List<ConvexShape> other)
        {
            foreach (ConvexShape shape in other)
            {
                if (shape != this)
                {
                    ConvexShape a = this;
                    ConvexShape b = shape;
                    for (int i = 0; i < 2; i++)
                    {
                        if (i == 1)
                        {
                            ConvexShape aux = a;
                            a = b;
                            b = aux;
                        }
                        for (int p = 0; p < a.numOfPoints; p++)
                        {
                            PointF line_r1s = a.centre;
                            PointF line_r1e = a.points[p];
                            PointF displacement = new PointF();
                            for (int q = 0; q < b.numOfPoints; q++)
                            {
                                PointF line_r2s = b.points[q];
                                PointF line_r2e = b.points[(q + 1) % b.numOfPoints];

                                float h = (line_r2e.X - line_r2s.X) * (line_r1s.Y - line_r1e.Y) - (line_r1s.X - line_r1e.X) * (line_r2e.Y - line_r2s.Y);
                                float t1 = ((line_r2s.Y - line_r2e.Y) * (line_r1s.X - line_r2s.X) + (line_r2e.X - line_r2s.X) * (line_r1s.Y - line_r2s.Y)) / h;
                                float t2 = ((line_r1s.Y - line_r1e.Y) * (line_r1s.X - line_r2s.X) + (line_r1e.X - line_r1s.X) * (line_r1s.Y - line_r2s.Y)) / h;
                                if (t1 >= 0.0f && t1 < 1.0f && t2 >= 0.0f && t2 < 1.0f)
                                {
                                    displacement.X += (1.0f - t1) * (line_r1e.X - line_r1s.X);
                                    displacement.Y += (1.0f - t1) * (line_r1e.Y - line_r1s.Y);
                                }
                            }
                            centre.X += displacement.X * (i == 0 ? -1 : +1);
                            centre.Y += displacement.Y * (i == 0 ? -1 : +1);
                        }
                    }
                }
            }
        }
        public Bitmap Show(Bitmap bitmap)
        {
            Recalculate();
            Pen color = active ? new Pen(Color.Cyan) : new Pen(Color.White);
            var bm = Graphics.FromImage(bitmap);
            for (int i = 0; i < points.Count; i++) bm.DrawLine(color, points[i], points[(i + 1) % points.Count]);
            bm.DrawLine(color, points[0], centre);
            return bitmap;
        }
    }
}
