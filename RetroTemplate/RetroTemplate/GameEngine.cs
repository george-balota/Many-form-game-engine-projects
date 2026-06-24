using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
class RetroGameEngine
{
    public Random rnd = new Random();
    public string AppName;
    public Bitmap IconImage;
    int nScreenWidth;
    int nScreenHeight;
    int nPixelWidth;
    int nPixelHeight;
    CanvasRenderer crCanvas;
    PictureBox Canvas;
    Timer MainTimer;
    Stopwatch s;
    Form form;
    TimeSpan t;
    float fElapsedTime;
    float fpsTime;
    int fps;
    double t1;
    double t2;
    public void Construct(Form form, int ScreenWidth, int ScreenHeight, int PixelWidth, int PixelHeight)
    {
        if (ScreenWidth <= 0) ScreenWidth = 200;
        if (ScreenHeight <= 0) ScreenHeight = 200;
        if (PixelWidth <= 0) PixelWidth = 4;
        if (PixelHeight <= 0) PixelHeight = 4;

        this.form = form;
        form.StartPosition = FormStartPosition.CenterScreen;
        nScreenWidth = ScreenWidth;
        nScreenHeight = ScreenHeight;
        nPixelWidth = PixelWidth;
        nPixelHeight = PixelHeight;
        form.Width = nScreenWidth * PixelWidth + 16;
        form.Height = nScreenHeight * PixelHeight + 39;
        form.MaximumSize = new Size(form.Width, form.Height);
        form.MinimumSize = new Size(form.Width, form.Height);

        Canvas = new PictureBox();
        Canvas.BackColor = Color.Black;
        Canvas.Dock = DockStyle.Fill;
        form.Controls.Add(Canvas);

        Input.LinkReferences(form, Canvas);

        crCanvas = new CanvasRenderer(ScreenWidth, ScreenHeight, PixelWidth, PixelHeight);

        MainTimer = new Timer();
        MainTimer.Interval = 1;
        MainTimer.Start();
        //MainTimer.Tick += Update;
        Application.Idle += Update;

        s = new Stopwatch();
        s.Start();
        OnUserCreate();
        if (IconImage != null) form.Icon = Icon.FromHandle(IconImage.GetHicon());
    }
    public int ScreenWidth()
    {
        return nScreenWidth;
    }
    public int ScreenHeight()
    {
        return nScreenHeight;
    }
    public int PixelWidth()
    {
        return nPixelWidth;
    }
    public int PixelHeight()
    {
        return nPixelHeight;
    }
    public int MouseX()
    {
        return (int)Math.Round(Input.MousePos().x / nPixelWidth);
    }
    public int MouseY()
    {
        return (int)Math.Round(Input.MousePos().y / nPixelHeight);
    }
    public Vector MousePosition()
    {
        Vector v = Input.MousePos();
        return new Vector((int)Math.Round(v.x / nPixelWidth), (int)Math.Round(v.y / nPixelHeight));
    }
    public virtual void OnUserCreate() { }
    public virtual void OnUserUpdate(float fElapsedTime) { }
    private void Update(object sender, EventArgs e)
    {
        t = s.Elapsed;
        t1 = t.TotalSeconds;
        fElapsedTime = (float)(t1 - t2);
        t2 = t1;
        fpsTime += fElapsedTime;
        if(fps == 0) fps = (int)(1f / fElapsedTime);
        if (fpsTime >= 0.25f)
        {
            fpsTime = 0f;
            fps = (int)(1f / fElapsedTime);
        }
        form.Text = AppName + " : " + fps;
        crCanvas.Process(nPixelWidth, nPixelHeight);
        OnUserUpdate(fElapsedTime);
        Canvas.Image = crCanvas.bitmap;
        Input.UpdateKeys();
    }
    public void ClearScreen(Color color)
    {
        crCanvas.Clear(color);
    }
    public void Swap<T>(ref T x, ref T y)
    {
        T t = y;
        y = x;
        x = t;
    }
    private float Map(float Value, float Valuelowlimit, float Valuehighlimit, float Maplowlimit, float Maphighlimit)
    {
        if (Value >= Valuehighlimit) return Maphighlimit;
        if (Value <= Valuelowlimit) return Maplowlimit;
        float valuelen = Valuehighlimit - Valuelowlimit;
        float limitlen = Maphighlimit - Maplowlimit;
        float scaler = limitlen / valuelen;
        return (Maplowlimit + Value * scaler);
    }
    public Color GetPixel(int x, int y)
    {
        return crCanvas.GetPixel(x, y);
    }
    public void DrawPixel(Color color, int x, int y)
    {
        crCanvas.SetPixel(x, y, color.R, color.G, color.B, color.A);
    }
    public void DrawCircle(Color color, float x, float y, int radius)
    {
        int x0 = 0;
        int y0 = radius;
        int d = 3 - 2 * radius;
        if (radius == 0) return;
        while (y0 >= x0)
        {
            DrawPixel(color, (int)x + x0, (int)y - y0);
            DrawPixel(color, (int)x + y0, (int)y - x0);
            DrawPixel(color, (int)x + y0, (int)y + x0);
            DrawPixel(color, (int)x + x0, (int)y + y0);
            DrawPixel(color, (int)x - x0, (int)y + y0);
            DrawPixel(color, (int)x - y0, (int)y + x0);
            DrawPixel(color, (int)x - y0, (int)y - x0);
            DrawPixel(color, (int)x - x0, (int)y - y0);
            if (d < 0) d += 4 * x0++ + 6;
            else d += 4 * (x0++ - y0--) + 10;
        }
    }
    public void FillCircle(Color color, float x, float y, int radius)
    {
        int x0 = 0;
        int y0 = radius;
        int d = 3 - 2 * radius;
        if (radius == 0) return;
        while (y0 >= x0)
        {
            for (int i = (int)x - x0; i <= x + x0; i++) DrawPixel(color, i, (int)y - y0);
            for (int i = (int)x - y0; i <= x + y0; i++) DrawPixel(color, i, (int)y - x0);
            for (int i = (int)x - x0; i <= x + x0; i++) DrawPixel(color, i, (int)y + y0);
            for (int i = (int)x - y0; i <= x + y0; i++) DrawPixel(color, i, (int)y + x0);
            if (d < 0) d += 4 * x0++ + 6;
            else d += 4 * (x0++ - y0--) + 10;
        }
    }
    public void DrawLine(Color color, int x1, int y1, int x2, int y2, uint pattern = 0xffffffff)
    {
        int x, y, dx, dy, dx1, dy1, px, py, xe, ye, i;
        dx = x2 - x1; dy = y2 - y1;
        bool rol() => ((pattern = (pattern << 1) | (pattern >> 31)) & 1) != 0;
        if (dx == 0)
        {
            if (y2 < y1)
            {
                int t = y1;
                y1 = y2;
                y2 = t;
            }
            for (y = y1; y <= y2; y++)
                if (rol()) DrawPixel(color, x1, y);
            return;
        }
        if (dy == 0)
        {
            if (x2 < x1)
            {
                int t = x1;
                x1 = x2;
                x2 = t;
            }
            for (x = x1; x <= x2; x++)
                if (rol()) DrawPixel(color, x, y1);
            return;
        }
        dx1 = Math.Abs(dx); dy1 = Math.Abs(dy);
        px = 2 * dy1 - dx1; py = 2 * dx1 - dy1;
        if (dy1 <= dx1)
        {
            if (dx >= 0)
            {
                x = x1; 
                y = y1; 
                xe = x2;
            }
            else
            {
                x = x2;
                y = y2;
                xe = x1;
            }
            if (rol()) DrawPixel(color, x, y);
            for (i = 0; x < xe; i++)
            {
                x++;
                if (px < 0) px += 2 * dy1;
                else
                {
                    if ((dx < 0 && dy < 0) || (dx > 0 && dy > 0)) y++; 
                    else y--;
                    px += 2 * (dy1 - dx1);
                }
                if (rol()) DrawPixel(color, x, y);
            }
        }
        else
        {
            if (dy >= 0)
            {
                x = x1; 
                y = y1; 
                ye = y2;
            }
            else
            {
                x = x2;
                y = y2; 
                ye = y1;
            }
            if (rol()) DrawPixel(color, x, y);
            for (i = 0; y < ye; i++)
            {
                y++;
                if (py <= 0) py += 2 * dx1;
                else
                {
                    if ((dx < 0 && dy < 0) || (dx > 0 && dy > 0)) x++; 
                    else x--;
                    py += 2 * (dx1 - dy1);
                }
                if (rol()) DrawPixel(color, x, y);
            }
        }
    }
    public void DrawRectangle(Color color, int x, int y, int w, int h, bool centre = false)
    {
        if (centre)
        {
            DrawLine(color, x - w / 2, y - h / 2, x + w / 2, y - h / 2);
            DrawLine(color, x + w / 2, y - h / 2, x + w / 2, y + h / 2);
            DrawLine(color, x + w / 2, y + h / 2, x - w / 2, y + h / 2);
            DrawLine(color, x - w / 2, y + h / 2, x - w /2, y - h / 2);
        }
        else
        {
            DrawLine(color, x, y, x + w, y);
            DrawLine(color, x + w, y, x + w, y + h);
            DrawLine(color, x + w, y + h, x, y + h);
            DrawLine(color, x, y + h, x, y);
        }
    }
    public void FillRectangle(Color color, int x, int y, int w, int h, bool centre = false)
    {
        if (centre)
        {
            for (int i = x - w / 2; i <= x + w / 2; i++)
                for (int j = y - h / 2; j <= y + h / 2; j++)
                    DrawPixel(color, i, j);
        }
        else
        {
            for (int i = x; i <= x + w; i++)
                for (int j = y; j <= y + h; j++)
                    DrawPixel(color, i, j);
        }
    }
    public void DrawTriangle(Color color, int x1, int y1, int x2, int y2, int x3, int y3)
    {
        DrawLine(color, x1, y1, x2, y2);
        DrawLine(color, x2, y2, x3, y3);
        DrawLine(color, x3, y3, x1, y1);
    }
    public void FillTriangle(Color color, int x1, int y1, int x2, int y2, int x3, int y3)
    {
        int t1x, t2x, y, minx, maxx, t1xp, t2xp;
        bool changed1 = false;
        bool changed2 = false;
        int signx1, signx2, dx1, dy1, dx2, dy2;
        int e1, e2;
        if (y1 > y2) { int t = y1; y1 = y2; y2 = t; ; t = x1; x1 = x2; x2 = t; }
        if (y1 > y3) { int t = y1; y1 = y3; y3 = t; ; t = x1; x1 = x3; x3 = t; }
        if (y2 > y3) { int t = y2; y2 = y3; y3 = t; ; t = x2; x2 = x3; x3 = t; }
        t1x = t2x = x1; y = y1; 
        dx1 = x2 - x1; if (dx1 < 0) { dx1 = -dx1; signx1 = -1; }
        else signx1 = 1;
        dy1 = y2 - y1;
        dx2 = x3 - x1; if (dx2 < 0) { dx2 = -dx2; signx2 = -1; }
        else signx2 = 1;
        dy2 = y3 - y1;
        if (dy1 > dx1)
        {   
            int t = dx1; dx1 = dy1; dy1 = t;
            changed1 = true;
        }
        if (dy2 > dx2)
        {   
            int t = dx2; dx2 = dy2; dy2 = t;
            changed2 = true;
        }
        e2 = dx2 >> 1;
        if (y1 == y2) goto next;
        e1 = dx1 >> 1;
        for (int i = 0; i < dx1;)
        {
            t1xp = 0; t2xp = 0;
            if (t1x < t2x) { minx = t1x; maxx = t2x; }
            else { minx = t2x; maxx = t1x; }
            while (i < dx1)
            {
                i++;
                e1 += dy1;
                while (e1 >= dx1)
                {
                    e1 -= dx1;
                    if (changed1) t1xp = signx1;
                    else goto next1;
                }
                if (changed1) break;
                else t1x += signx1;
            }
        next1:
            while (true)
            {
                e2 += dy2;
                while (e2 >= dx2)
                {
                    e2 -= dx2;
                    if (changed2) t2xp = signx2;
                    else goto next2;
                }
                if (changed2) break;
                else t2x += signx2;
            }
        next2:
            if (minx > t1x) minx = t1x;
            if (minx > t2x) minx = t2x;
            if (maxx < t1x) maxx = t1x;
            if (maxx < t2x) maxx = t2x;
            DrawLine(color, minx, y, maxx, y);
            if (!changed1) t1x += signx1;
            t1x += t1xp;
            if (!changed2) t2x += signx2;
            t2x += t2xp;
            y += 1;
            if (y == y2) break;

        }
    next:
        dx1 = x3 - x2; if (dx1 < 0) { dx1 = -dx1; signx1 = -1; }
        else signx1 = 1;
        dy1 = y3 - y2;
        t1x = x2;
        if (dy1 > dx1)
        {  
            int t = dx1; dx1 = dy1; dy1 = t;
            changed1 = true;
        }
        else changed1 = false;
        e1 = dx1 >> 1;
        for (int i = 0; i <= dx1; i++)
        {
            t1xp = 0; t2xp = 0;
            if (t1x < t2x) { minx = t1x; maxx = t2x; }
            else { minx = t2x; maxx = t1x; }
            while (i < dx1)
            {
                e1 += dy1;
                while (e1 >= dx1)
                {
                    e1 -= dx1;
                    if (changed1) { t1xp = signx1; break; }
                    else goto next3;
                }
                if (changed1) break;
                else t1x += signx1;
                if (i < dx1) i++;
            }
        next3:
            while (t2x != x3)
            {
                e2 += dy2;
                while (e2 >= dx2)
                {
                    e2 -= dx2;
                    if (changed2) t2xp = signx2;
                    else goto next4;
                }
                if (changed2) break;
                else t2x += signx2;
            }
        next4:
            if (minx > t1x) minx = t1x;
            if (minx > t2x) minx = t2x;
            if (maxx < t1x) maxx = t1x;
            if (maxx < t2x) maxx = t2x;
            DrawLine(color, minx, y, maxx, y);
            if (!changed1) t1x += signx1;
            t1x += t1xp;
            if (!changed2) t2x += signx2;
            t2x += t2xp;
            y += 1;
            if (y > y3) return;
        }
    }
    public void DrawSprite(Bitmap image, float x, float y, bool centre = false)
    {
        if (centre) crCanvas.ProcessFromBitmap(image, (int)(x - image.Width * 0.5f), (int)(y - image.Height * 0.5f));
        else crCanvas.ProcessFromBitmap(image, (int)x, (int)y);
    }
    public void DrawPartialSprite(Bitmap image, float x, float y, int ix, int iy, int iw, int ih, bool centre = false)
    {
        Rectangle rec = new Rectangle(ix, iy, iw, ih);
        Bitmap bit = image.Clone(rec, image.PixelFormat);
        if (centre) crCanvas.ProcessFromBitmap(bit, (int)(x - bit.Width * 0.5f), (int)(y - bit.Height * 0.5f));
        else crCanvas.ProcessFromBitmap(bit, (int)x, (int)y);
        bit.Dispose();
    }
    public void DrawString(string text, Color color, float x, float y, string fontName = "Microsoft Sans Serif", float fontSize = 12f, bool centre = false)
    {
        if (fontSize <= 0f) fontSize = 12f;
        Graphics g = Graphics.FromImage(crCanvas.bitmap);
        SolidBrush sb = new SolidBrush(color);
        Font f = new Font(fontName, fontSize);
        if (centre)
        {
            SizeF size = g.MeasureString(text, f);
            g.DrawString(text, f, sb, x * nPixelWidth - size.Width * 0.5f, y * nPixelHeight - size.Height * 0.5f);
        }
        else g.DrawString(text, f, sb, x * nPixelWidth, y * nPixelHeight);
        g.Dispose();
        f.Dispose();
        sb.Dispose();
    }
}
class Vector
{
    public float x;
    public float y;
    public float z;
    public Vector(float _x = 0f, float _y = 0f, float _z = 0f)
    {
        x = _x;
        y = _y;
        z = _z;
    }
    public Vector(PointF p)
    {
        x = p.X;
        y = p.Y;
        z = 0f;
    }
    public Vector Clone()
    {
        return new Vector(x, y, z);
    }
    public float Dot(Vector v)
    {
        return (x * v.x + y * v.y + z * v.z);
    }
    public Vector Cross(Vector v)
    {
        return new Vector(y * v.z - z * v.y, z * v.x - x * v.z, x * v.y - y * v.x);
    }
    public float Magnitude()
    {
        return (float)Math.Sqrt(x * x + y * y + z * z);
    }
    public Vector Normalize()
    {
        float d = (float)Math.Sqrt(x * x + y * y + z * z);
        x /= d;
        y /= d;
        z /= d;
        return Clone();
    }
    public Vector Limit(float value)
    {
        if (Magnitude() > value)
        {
            Vector v = Normalize() * value;
            x = v.x;
            y = v.y;
            z = v.z;
        }
        return Clone();
    }
    public Vector Rotate(float angle)
    {
        float x_ = (float)(Math.Cos(angle) * x - Math.Sin(angle) * y);
        float y_ = (float)(Math.Sin(angle) * x + Math.Sin(angle) * y);
        x = x_;
        y = y_;
        return Clone();
    }
    public Vector VectorFromAngle(float angle)
    {
        return new Vector((float)Math.Cos(angle), (float)Math.Sin(angle));
    }
    public float AngleFromVector()
    {
        return (float)Math.Atan2(y, x);
    }
    public bool OutsideBounds(float x1, float y1, float x2, float y2)
    {
        if (x1 > x2)
        {
            float t = x1;
            x1 = x2;
            x2 = t;
        }
        if (y1 > y2)
        {
            float t = y1;
            y1 = y2;
            y2 = t;
        }
        if (x >= x1 && y >= y1 && x <= x2 && y <= y2) return false;
        return true;
    }
    public PointF AsPoint()
    {
        return new PointF(x, y);
    }
    public string Info()
    {
        return $"x: {x}, y: {y}, z: {z}";
    }
    public static Vector operator *(Vector v1, float scalar)
    {
        return new Vector(v1.x * scalar, v1.y * scalar, v1.z * scalar);
    }
    public static Vector operator *(float scalar, Vector v1)
    {
        return new Vector(v1.x * scalar, v1.y * scalar, v1.z * scalar);
    }
    public static Vector operator /(Vector v1, float scalar)
    {
        return new Vector(v1.x / scalar, v1.y / scalar, v1.z / scalar);
    }
    public static Vector operator /(float scalar, Vector v1)
    {
        return new Vector(v1.x / scalar, v1.y / scalar, v1.z / scalar);
    }
    public static Vector operator +(Vector v1, Vector v2)
    {
        return new Vector(v1.x + v2.x, v1.y + v2.y, v1.z + v2.z);
    }
    public static Vector operator -(Vector v1, Vector v2)
    {
        return new Vector(v1.x - v2.x, v1.y - v2.y, v1.z - v2.z);
    }
}
static class Input
{
    private static readonly Hashtable kb_prev = new Hashtable();
    private static readonly Hashtable kb_now = new Hashtable();
    private static bool ScrollUp;
    private static bool ScrollDown;
    private static Vector mouse;
    private static Vector pmouse;
    public static void LinkReferences(Form form, PictureBox canvas)
    {
        mouse = new Vector();
        pmouse = new Vector();
        form.KeyPreview = true;
        form.KeyDown += EventKeyDown;
        form.KeyUp += EventKeyUp;
        canvas.MouseDown += EventMouseDown;
        canvas.MouseUp += EventMouseUp;
        canvas.MouseMove += EvenMouseMove;
        canvas.MouseWheel += EventMouseWheel;
    }
    private static void EventMouseWheel(object sender, MouseEventArgs e)
    {
        if (e.Delta > 0)
        {
            ScrollUp = true;
            ScrollDown = false;
        }
        else if(e.Delta < 0)
        {
            ScrollUp = false;
            ScrollDown = true;
        }
    }
    private static void EvenMouseMove(object sender, MouseEventArgs e)
    {
        pmouse = mouse.Clone();
        mouse.x = e.X;
        mouse.y = e.Y;
    }
    private static void EventMouseDown(object sender, MouseEventArgs e)
    {
        UpdateState(e.Button, true);
    }
    private static void EventMouseUp(object sender, MouseEventArgs e)
    {
        UpdateState(e.Button, false);
    }
    private static void EventKeyDown(object sender, KeyEventArgs e)
    {
        UpdateState(e.KeyCode, true);
    }
    private static void EventKeyUp(object sender, KeyEventArgs e)
    {
        UpdateState(e.KeyCode, false);
    }
    public static bool WheelScrollUp()
    {
        bool state = ScrollUp;
        ScrollUp = false;
        return state;
    }
    public static bool WheelScrollDown()
    {
        bool state = ScrollDown;
        ScrollDown = false;
        return state;
    }
    public static bool KeyPressed(MouseButtons key)
    {
        if (kb_now[key] != null)
        {
            if (!(bool)kb_prev[key])
                return (bool)kb_now[key];
            else
                return false;
        }
        else return false;
    }
    public static bool KeyReleased(MouseButtons key)
    {
        if (kb_now[key] != null)
        {
            if ((bool)kb_prev[key])
                return !(bool)kb_now[key];
            else
                return false;
        }
        else return false;
    }
    public static bool KeyHeld(MouseButtons key)
    {
        if (kb_now[key] == null) return false;
        return (bool)kb_now[key];
    }
    public static bool KeyPressed(Keys key)
    {
        if (kb_now[key] != null)
        {
            if (!(bool)kb_prev[key])
                return (bool)kb_now[key];
            else
                return false;
        }
        else return false;
    }
    public static bool KeyReleased(Keys key)
    {
        if (kb_now[key] != null)
        {
            if ((bool)kb_prev[key])
                return !(bool)kb_now[key];
            else
                return false;
        }
        else return false;
    }
    public static bool KeyHeld(Keys key)
    {
        if (kb_now[key] == null) return false;
        return (bool)kb_now[key];
    }
    public static Vector MousePos()
    {
        return mouse;
    }
    public static Vector PMousePos()
    {
        return pmouse;
    }
    public static void UpdateKeys()
    {
        foreach (DictionaryEntry key in kb_now)
            kb_prev[key.Key] = (bool)kb_now[key.Key];
    }
    public static void UpdateState(Keys key, bool state)
    {
        kb_now[key] = state;
        if (kb_prev[key] == null) kb_prev[key] = false;
    }
    public static void UpdateState(MouseButtons key, bool state)
    {
        kb_now[key] = state;
        if (kb_prev[key] == null) kb_prev[key] = false;
    }
}
unsafe class CanvasRenderer
{
    public Bitmap bitmap;
    public int Width;
    public int Height;
    byte[] pixels;
    public CanvasRenderer(int width, int height, int pixw, int pixh)
    {
        Width = width;
        Height = height;
        bitmap = new Bitmap(width * pixw, height * pixh);
        pixels = new byte[width * height * 4];
        Clear(Color.Transparent);
    }
    public void Clear(Color color)
    {
        byte r = color.R;
        byte g = color.G;    
        byte b = color.B;
        byte a = color.A;
        int length = pixels.Length;
        for (int i = 0; i < length; i += 4)
        {
            pixels[i + 0] = b;
            pixels[i + 1] = g;
            pixels[i + 2] = r;
            pixels[i + 3] = a;
        }
    }
    public void SetPixel(int x, int y, int r, int g, int b, int a)
    {
        if (!(x >= 0 && x < Width && y >= 0 && y < Height)) return;
        if (r < 0) r = 0;
        if (g < 0) g = 0;
        if (b < 0) b = 0;
        if (a < 0) a = 0;
        if (r > 255) r = 255;
        if (g > 255) g = 255;
        if (b > 255) b = 255;
        if (a > 255) a = 255;
        pixels[x * 4 + y * Width * 4 + 0] = (byte)b;
        pixels[x * 4 + y * Width * 4 + 1] = (byte)g;
        pixels[x * 4 + y * Width * 4 + 2] = (byte)r;
        int ca = pixels[x * 4 + y * Width * 4 + 3] + a;
        if (ca > 255) ca = 255;
        pixels[x * 4 + y * Width * 4 + 3] = (byte)ca;
    }
    public Color GetPixel(int x, int y)
    {
        int a, r, g, b;
        b = pixels[x * 4 + y * Width * 4 + 0];
        g = pixels[x * 4 + y * Width * 4 + 1];
        r = pixels[x * 4 + y * Width * 4 + 2];
        a = pixels[x * 4 + y * Width * 4 + 3];
        return Color.FromArgb(a, r, g, b);
    }
    public void Process(int pixw, int pixh)
    {
        Rectangle area = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
        BitmapData bitmapData = bitmap.LockBits(area, ImageLockMode.ReadWrite, bitmap.PixelFormat);
        byte* ptrFirstPixel = (byte*)bitmapData.Scan0;
        int h = Height;
        int w = Width * 4;
        int pw = pixw;
        int ph = pixh;
        int stride = bitmapData.Stride;
        for (int py = 0; py < h; py++)
        {
            byte* currentLine = ptrFirstPixel + (py * ph * stride);
            for (int px = 0; px < w; px += 4) 
            {
                byte b = pixels[px + py * w + 0];
                byte g = pixels[px + py * w + 1];
                byte r = pixels[px + py * w + 2];
                byte a = pixels[px + py * w + 3];
                for (int y = 0; y < ph; y++)
                {
                    for (int x = 0; x < pw; x++)
                    {
                        currentLine[px * pw + x * 4 + y * stride + 0] = b;
                        currentLine[px * pw + x * 4 + y * stride + 1] = g;
                        currentLine[px * pw + x * 4 + y * stride + 2] = r;
                        currentLine[px * pw + x * 4 + y * stride + 3] = a;
                    }
                }
            }
        }
        bitmap.UnlockBits(bitmapData);
    }
    public void ProcessFromBitmap(Bitmap bit, int offx, int offy)
    {
        Rectangle area = new Rectangle(0, 0, bit.Width, bit.Height);
        BitmapData bitmapData = bit.LockBits(area, ImageLockMode.ReadWrite, bit.PixelFormat);
        byte* ptrFirstPixel = (byte*)bitmapData.Scan0;
        int w = bit.Width * 4;
        int h = bit.Height;
        for (int y = 0; y < h; y++)
        {
            byte* currentLine = ptrFirstPixel + (y * bitmapData.Stride);
            for (int x = 0; x < w; x += 4)
            {
                if (x / 4 + offx >= 0 && x / 4 + offx < Width && y + offy >= 0 && y + offy < Height)
                {
                    int b = currentLine[x + 0];
                    int g = currentLine[x + 1];
                    int r = currentLine[x + 2];
                    int a = currentLine[x + 3];
                    SetPixel(x / 4 + offx, y + offy, r, g, b, a);
                }
            }
        }
        bit.UnlockBits(bitmapData);
    }
}