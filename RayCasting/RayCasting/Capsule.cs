using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RayCasting
{
    class Capsule
    {
        PointF pos;
        PointF[] dir;
        PointF forward;
        float dirOfView;
        float angleOfView;
        float[] distances;
        float size;
        int rayCasted;
        public Capsule(float x, float y)
        {
            size = 10;
            rayCasted = 200;
            angleOfView = (float)Math.PI / 4.0f;
            dirOfView = 0.0f;
            forward.X = (float)Math.Cos(dirOfView);
            forward.Y = (float)Math.Sin(dirOfView);
            pos = new PointF(x, y);
            dir = new PointF[rayCasted];
            distances = new float[rayCasted];
            for (int i = 0; i < rayCasted; i++) 
            {
                float ang = Map(i, 0, rayCasted - 1, dirOfView - angleOfView, dirOfView + angleOfView);
                dir[i].X = (float)Math.Cos(ang);
                dir[i].Y = (float)Math.Sin(ang);
            }
        }
        public Bitmap Show(Bitmap bitmap, List<Object> o)
        {
            var g = Graphics.FromImage(bitmap);
            if (pos.X < size * 0.5f) pos.X = size * 0.5f;
            if (pos.Y < size * 0.5f) pos.Y = size * 0.5f;
            if (pos.X >= (bitmap.Width - size) * 0.5f) pos.X = (bitmap.Width - size) * 0.5f - 1;
            if (pos.Y >= bitmap.Height - size * 0.5f) pos.Y = bitmap.Height - size * 0.5f - 1;
            PointF tg = new PointF(pos.X, pos.Y);
            float x3 = pos.X;
            float y3 = pos.Y;
            for (int i = 0; i < rayCasted; i++)
            {
                float x4 = pos.X + dir[i].X;
                float y4 = pos.Y + dir[i].Y;
                float distance = float.MaxValue;
                for (int j = 0; j < o.Count; j++)
                {
                    float x1 = o[j].st.X;
                    float y1 = o[j].st.Y;
                    float x2 = o[j].en.X;
                    float y2 = o[j].en.Y;

                    float d = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);
                    float t = ((x1 - x3) * (y3 - y4) - (y1 - y3) * (x3 - x4)) / d;
                    float u = -((x1 - x2) * (y1 - y3) - (y1 - y2) * (x1 - x3)) / d;
                    if (t >= 0 && t <= 1 && u >= 0)
                    {
                        PointF tempTg = new PointF();
                        tempTg.X = x1 + t * (x2 - x1);
                        tempTg.Y = y1 + t * (y2 - y1);
                        float tempDist = (float)Math.Sqrt(Math.Pow(pos.X - tempTg.X, 2) + Math.Pow(pos.Y - tempTg.Y, 2));
                        if (tempDist < distance)
                        {
                            tg = new PointF(tempTg.X, tempTg.Y);
                            distance = tempDist;
                            distances[i] = distance;
                        }
                    }
                }
                g.DrawLine(Pens.White, pos.X, pos.Y, tg.X, tg.Y);
            }
            g.FillEllipse(Brushes.Red, pos.X - size * 0.5f, pos.Y - size * 0.5f, size, size);
            g.Dispose();
            return bitmap;
        }
        public Bitmap RenderView(Bitmap bitmap, float midw)
        {
            var g = Graphics.FromImage(bitmap);
            float max = (float)Math.Sqrt(midw * midw + bitmap.Height * bitmap.Height);
            float colw = midw / rayCasted;
            //for (int i = 0; i < rayCasted; i++) 
            //{
            //    float d = 0;
            //    int grayValue = 255 - (int)map(distances[i], 0, max, 0, 255);
            //    if (distances[i] >= max * 0.5) d = max * 0.5f;
            //    else d = distances[i];
            //    float dp = dir[i].X * forward.X + dir[i].Y * forward.Y;
            //    float hValue = bitmap.Height - distances[i] * dp;
            //    //float hValue = bitmap.Height - map(distances[i], 0, max, 0, bitmap.Height);
            //    float offhValue = bitmap.Height - hValue;
            //    SolidBrush c = new SolidBrush(Color.FromArgb(grayValue, grayValue, grayValue));
            //    g.FillRectangle(c, midw + colw * i, offhValue * 0.5f, colw, bitmap.Height - offhValue);
            //}
            for (int i = 0; i < distances.Length; i++)
            {
                int grayValue = 255 - (int)Map(distances[i], 0, max, 0, 255);
                float Ceiling = bitmap.Height / 2 - bitmap.Height / distances[i] * 50;
                float Floor = bitmap.Height - Ceiling * 2;
                SolidBrush c = new SolidBrush(Color.FromArgb(grayValue, grayValue, grayValue));
                g.FillRectangle(c, midw + colw * i, Ceiling, colw, Floor);
                c.Dispose();
            }
            g.Dispose();
            return bitmap;
        }
        public void SetDirectionOfView(float amount)
        {
            dirOfView += amount;
            forward.X = (float)Math.Cos(dirOfView);
            forward.Y = (float)Math.Sin(dirOfView);
            for (int i = 0; i < rayCasted; i++)
            {
                float ang = Map(i, 0, rayCasted - 1, dirOfView - angleOfView, dirOfView + angleOfView);
                dir[i].X = (float)Math.Cos(ang);
                dir[i].Y = (float)Math.Sin(ang);
            }
        }
        public void SetPosition(PointF target)
        {
            pos.X = target.X;
            pos.Y = target.Y;
        }
        public void SetPosition(bool axis, float speed)
        {
            if (axis)
            {
                pos.X += forward.X * speed;
                pos.Y += forward.Y * speed;
            }
            else
            {
                pos.X -= forward.Y * speed;
                pos.Y += forward.X * speed;
            }
        }
        float Map(float value, float valuelowlimit, float valuehighlimit, float lowlimit, float highlimit)
        {
            if (value >= valuehighlimit) return highlimit;
            if (value <= valuelowlimit) return lowlimit;
            float valuelen = (float)Math.Sqrt(Math.Pow(valuelowlimit - valuehighlimit, 2));
            float limitlen = (float)Math.Sqrt(Math.Pow(lowlimit - highlimit, 2));
            float scaler = limitlen / valuelen;
            return (lowlimit + value * scaler);
        }
    }
}
