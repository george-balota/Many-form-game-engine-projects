using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rubik
{
    class RubikCube
    {
        Letter[] letters;
        Box[,,] rb;
        Pen stroke;
        Vector camera, forward, right, up;
        List<Quad> allVisibleQuads;
        float transX, transY;
        public float speed;
        int dir, whi, indexMove;
        bool animating, animY, animX, animZ, pressed;
        public bool startSequence, showLetters;
        int[] moves;
        public RubikCube()
        {
            speed = 0.05f;

            allVisibleQuads = new List<Quad>();
            camera = new Vector(0, 0, -5);
            forward = new Vector(0, 0, 1);
            right = new Vector(1, 0, 0);
            up = new Vector(0, 1, 0);

            stroke = new Pen(Color.Black, 3);
            stroke.Alignment = PenAlignment.Center;
            stroke.LineJoin = LineJoin.Bevel;

            SolidBrush f = new SolidBrush(Color.FromArgb(0, 155, 72));
            SolidBrush r = new SolidBrush(Color.FromArgb(185, 0, 0));
            SolidBrush l = new SolidBrush(Color.FromArgb(255, 89, 0));
            SolidBrush b = new SolidBrush(Color.FromArgb(0, 69, 173));
            SolidBrush u = new SolidBrush(Color.FromArgb(255, 213, 0));
            SolidBrush d = new SolidBrush(Color.FromArgb(255, 255, 255));
            SolidBrush bl = new SolidBrush(Color.FromArgb(0, 0, 0));
            rb = new Box[3, 3, 3];
            rb[0, 0, 0] = new Box(-1, -1, -1, f, bl, l, bl, u, bl);
            rb[0, 0, 1] = new Box(-1, -1, 0, bl, bl, l, bl, u, bl);
            rb[0, 0, 2] = new Box(-1, -1, 1, bl, bl, l, b, u, bl);
            rb[0, 1, 0] = new Box(-1, 0, -1, f, bl, l, bl, bl, bl);
            rb[0, 1, 1] = new Box(-1, 0, 0, bl, bl, l, bl, bl, bl);
            rb[0, 1, 2] = new Box(-1, 0, 1, bl, bl, l, b, bl, bl);
            rb[0, 2, 0] = new Box(-1, 1, -1, f, bl, l, bl, bl, d);
            rb[0, 2, 1] = new Box(-1, 1, 0, bl, bl, l, bl, bl, d);
            rb[0, 2, 2] = new Box(-1, 1, 1, bl, bl, l, b, bl, d);

            rb[1, 0, 0] = new Box(0, -1, -1, f, bl, bl, bl, u, bl);
            rb[1, 0, 1] = new Box(0, -1, 0, bl, bl, bl, bl, u, bl);
            rb[1, 0, 2] = new Box(0, -1, 1, bl, bl, bl, b, u, bl);
            rb[1, 1, 0] = new Box(0, 0, -1, f, bl, bl, bl, bl, bl);
            rb[1, 1, 1] = new Box(0, 0, 0, bl, bl, bl, bl, bl, bl);
            rb[1, 1, 2] = new Box(0, 0, 1, bl, bl, bl, b, bl, bl);
            rb[1, 2, 0] = new Box(0, 1, -1, f, bl, bl, bl, bl, d);
            rb[1, 2, 1] = new Box(0, 1, 0, bl, bl, bl, bl, bl, d);
            rb[1, 2, 2] = new Box(0, 1, 1, bl, bl, bl, b, bl, d);

            rb[2, 0, 0] = new Box(1, -1, -1, f, r, bl, bl, u, bl);
            rb[2, 0, 1] = new Box(1, -1, 0, bl, r, bl, bl, u, bl);
            rb[2, 0, 2] = new Box(1, -1, 1, bl, r, bl, b, u, bl);
            rb[2, 1, 0] = new Box(1, 0, -1, f, r, bl, bl, bl, bl);
            rb[2, 1, 1] = new Box(1, 0, 0, bl, r, bl, bl, bl, bl);
            rb[2, 1, 2] = new Box(1, 0, 1, bl, r, bl, b, bl, bl);
            rb[2, 2, 0] = new Box(1, 1, -1, f, r, bl, bl, bl, d);
            rb[2, 2, 1] = new Box(1, 1, 0, bl, r, bl, bl, bl, d);
            rb[2, 2, 2] = new Box(1, 1, 1, bl, r, bl, b, bl, d);

            letters = new Letter[6];
            letters[0] = new Letter('f');
            letters[1] = new Letter('b');
            letters[2] = new Letter('l');
            letters[3] = new Letter('u');
            letters[4] = new Letter('d');
            letters[5] = new Letter('r');

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    for (int k = 0; k < 3; k++) if (i == 1 || j == 1) rb[i, j, k].midBox = true;
        }
        public void Translate(float tx, float ty)
        {
            transX = tx;
            transY = ty;
        }
        public void CreateMoves(int[] randMoves)
        {
            indexMove = 0;
            moves = randMoves;
            startSequence = true;
        }
        public void Animations()
        {
            if (!startSequence)
            {
                ///Moves around Y axis
                //Reverse moves
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.U) && !animating && !pressed) { animating = animY = pressed = true; whi = 0; dir = -1; }
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.E) && !animating && !pressed) { animating = animY = pressed = true; whi = 1; dir = 1; }
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.D) && !animating && !pressed) { animating = animY = pressed = true; whi = 2; dir = 1; }
                //Normal moves
                if (Input.KeyPressed(Keys.U) && !animating && !pressed) { animating = animY = pressed = true; whi = 0; dir = 1; }
                if (Input.KeyPressed(Keys.E) && !animating && !pressed) { animating = animY = pressed = true; whi = 1; dir = -1; }
                if (Input.KeyPressed(Keys.D) && !animating && !pressed) { animating = animY = pressed = true; whi = 2; dir = -1; }
                ///Moves around X axis
                //Reverse moves
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.L) && !animating && !pressed) { animating = animX = pressed = true; whi = 0; dir = -1; }
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.M) && !animating && !pressed) { animating = animX = pressed = true; whi = 1; dir = -1; }
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.R) && !animating && !pressed) { animating = animX = pressed = true; whi = 2; dir = 1; }
                //Normal moves
                if (Input.KeyPressed(Keys.L) && !animating && !pressed) { animating = animX = pressed = true; whi = 0; dir = 1; }
                if (Input.KeyPressed(Keys.M) && !animating && !pressed) { animating = animX = pressed = true; whi = 1; dir = 1; }
                if (Input.KeyPressed(Keys.R) && !animating && !pressed) { animating = animX = pressed = true; whi = 2; dir = -1; }
                ///Moves around Z axis
                //Reverse moves
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.F) && !animating && !pressed) { animating = animZ = pressed = true; whi = 0; dir = -1; }
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.S) && !animating && !pressed) { animating = animZ = pressed = true; whi = 1; dir = -1; }
                if (Input.KeyPressed(Keys.ShiftKey) && Input.KeyPressed(Keys.B) && !animating && !pressed) { animating = animZ = pressed = true; whi = 2; dir = 1; }
                //Normal moves
                if (Input.KeyPressed(Keys.F) && !animating && !pressed) { animating = animZ = pressed = true; whi = 0; dir = 1; }
                if (Input.KeyPressed(Keys.S) && !animating && !pressed) { animating = animZ = pressed = true; whi = 1; dir = 1; }
                if (Input.KeyPressed(Keys.B) && !animating && !pressed) { animating = animZ = pressed = true; whi = 2; dir = -1; }

                if (!Input.KeyPressed(Keys.U) && !Input.KeyPressed(Keys.E) && !Input.KeyPressed(Keys.D) &&
                    !Input.KeyPressed(Keys.L) && !Input.KeyPressed(Keys.M) && !Input.KeyPressed(Keys.R) &&
                    !Input.KeyPressed(Keys.F) && !Input.KeyPressed(Keys.S) && !Input.KeyPressed(Keys.B)) pressed = false;
            }
            else
            {
                if (!animating)
                {
                    switch (Math.Abs(moves[indexMove]))
                    {
                        case 1:
                            animating = animY = true; whi = 0;
                            dir = moves[indexMove] > 0 ? 1 : -1; break;
                        case 2:
                            animating = animY = true; whi = 1;
                            dir = moves[indexMove] > 0 ? -1 : 1; ; break;
                        case 3:
                            animating = animY = true; whi = 2;
                            dir = moves[indexMove] > 0 ? -1 : 1; ; break;
                        case 4:
                            animating = animX = true; whi = 0;
                            dir = moves[indexMove] > 0 ? 1 : -1; break;
                        case 5:
                            animating = animX = true; whi = 1;
                            dir = moves[indexMove] > 0 ? 1 : -1; break;
                        case 6:
                            animating = animX = true; whi = 2;
                            dir = moves[indexMove] > 0 ? -1 : 1; break;
                        case 7:
                            animating = animZ = true; whi = 0;
                            dir = moves[indexMove] > 0 ? 1 : -1; break;
                        case 8:
                            animating = animZ = true; whi = 1;
                            dir = moves[indexMove] > 0 ? 1 : -1; break;
                        case 9:
                            animating = animZ = true; whi = 2;
                            dir = moves[indexMove] > 0 ? -1 : 1; break;
                    }
                    indexMove++;
                    if (indexMove >= moves.Length)
                    {
                        startSequence = false;
                        indexMove = moves.Length - 1;
                    }
                }
            }
            if (animX) PitchRotation(whi, dir);
            if (animY) YawRotation(whi, dir);
            if (animZ) RollRotation(whi, dir);
        }
        private void PitchRotation(int which, int direction)
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    rb[which, i, j].angleX += speed * direction;
            if (Math.Abs(rb[which, 1, 1].angleX) >= Math.PI * 0.5f)
            {
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                    {
                        float sin_t = (float)Math.Sin(Math.PI * 0.5f * direction);
                        float cos_t = (float)Math.Cos(Math.PI * 0.5f * direction);
                        for (int q = 0; q < rb[which, i, j].quads.Length; q++)
                        {
                            for (int p = 0; p < rb[which, i, j].quads[q].points.Length; p++)
                            {
                                Vector node = rb[which, i, j].quads[q].points[p];
                                float y = node.y;
                                float z = node.z;
                                rb[which, i, j].quads[q].points[p].y = y * cos_t - z * sin_t;
                                rb[which, i, j].quads[q].points[p].z = z * cos_t + y * sin_t;
                            }
                        }
                        rb[which, i, j].angleX = 0.0f;
                    }
                animating = false;
                animX = false;
                Permut(ref rb[which, 0, 2], ref rb[which, 0, 1], ref rb[which, 0, 0], ref rb[which, 1, 0],
                       ref rb[which, 2, 0], ref rb[which, 2, 1], ref rb[which, 2, 2], ref rb[which, 1, 2], direction);
            }
        }
        private void YawRotation(int which, int direction)
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    rb[i, which, j].angleY += speed * direction;
            if (Math.Abs(rb[1, which, 1].angleY) >= Math.PI * 0.5f)
            {
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                    {
                        float sin_t = (float)Math.Sin(-Math.PI * 0.5f * direction);
                        float cos_t = (float)Math.Cos(-Math.PI * 0.5f * direction);
                        for (int q = 0; q < rb[i, which, j].quads.Length; q++)
                        {
                            for (int p = 0; p < rb[i, which, j].quads[q].points.Length; p++)
                            {
                                Vector node = rb[i, which, j].quads[q].points[p];
                                float x = node.x;
                                float z = node.z;
                                rb[i, which, j].quads[q].points[p].x = x * cos_t - z * sin_t;
                                rb[i, which, j].quads[q].points[p].z = z * cos_t + x * sin_t;
                            }
                        }
                        rb[i, which, j].angleY = 0.0f;
                    }
                animating = false;
                animY = false;
                Permut(ref rb[0, which, 2], ref rb[1, which, 2], ref rb[2, which, 2], ref rb[2, which, 1],
                       ref rb[2, which, 0], ref rb[1, which, 0], ref rb[0, which, 0], ref rb[0, which, 1], direction);
            }
        }
        private void RollRotation(int which, int direction)
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    rb[i, j, which].angleZ += speed * direction;
            if (Math.Abs(rb[1, 1, which].angleZ) >= Math.PI * 0.5f)
            {
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                    {
                        float sin_t = (float)Math.Sin(Math.PI * 0.5f * direction);
                        float cos_t = (float)Math.Cos(Math.PI * 0.5f * direction);
                        for (int q = 0; q < rb[i, j, which].quads.Length; q++)
                        {
                            for (int p = 0; p < rb[i, j, which].quads[q].points.Length; p++)
                            {
                                Vector node = rb[i, j, which].quads[q].points[p];
                                float x = node.x;
                                float y = node.y;
                                rb[i, j, which].quads[q].points[p].x = x * cos_t - y * sin_t;
                                rb[i, j, which].quads[q].points[p].y = y * cos_t + x * sin_t;
                            }
                        }
                        rb[i, j, which].angleZ = 0.0f;
                    }
                animating = false;
                animZ = false;
                Permut(ref rb[0, 0, which], ref rb[1, 0, which], ref rb[2, 0, which], ref rb[2, 1, which],
                       ref rb[2, 2, which], ref rb[1, 2, which], ref rb[0, 2, which], ref rb[0, 1, which], direction);
            }
        }
        private void Permut(ref Box b0, ref Box b1, ref Box b2, ref Box b3, 
                            ref Box b4, ref Box b5, ref Box b6, ref Box b7, int d)
        {
            Box tb0 = b0;
            Box tb1 = b1;
            Box tb2 = b2;
            Box tb3 = b3;
            Box tb4 = b4;
            Box tb5 = b5;
            Box tb6 = b6;
            Box tb7 = b7;
            if (d == 1)
            {
                b0 = tb6;
                b1 = tb7;
                b2 = tb0;
                b3 = tb1;
                b4 = tb2;
                b5 = tb3;
                b6 = tb4;
                b7 = tb5;
            }
            else
            {
                b0 = tb2;
                b1 = tb3;
                b2 = tb4;
                b3 = tb5;
                b4 = tb6;
                b5 = tb7;
                b6 = tb0;
                b7 = tb1;
            }
        }
        public void Scale()
        {
            if (Input.KeyPressed(Keys.Q))
                foreach (Box box in rb) box.size += 10.0f;
            if (Input.KeyPressed(Keys.W))
                foreach (Box box in rb) box.size -= 10.0f;
        }
        public void RotateMouse(PointF mouse)
        {
            float angX = -mouse.Y;
            Vector temp = new Vector(right.x, right.y, right.z);
            forward = Matrix3x3_MultiplyVector(forward, RotateGivenAxis(temp, angX));
            up = Matrix3x3_MultiplyVector(up, RotateGivenAxis(temp, angX));
            right = Matrix3x3_MultiplyVector(right, RotateGivenAxis(temp, angX));

            float angY = mouse.X;
            temp = new Vector(up.x, up.y, up.z);
            forward = Matrix3x3_MultiplyVector(forward, RotateGivenAxis(temp, angY));
            up = Matrix3x3_MultiplyVector(up, RotateGivenAxis(temp, angY));
            right = Matrix3x3_MultiplyVector(right, RotateGivenAxis(temp, angY));
        }
        public Bitmap Render(Bitmap bitmap)
        {
            var bm = Graphics.FromImage(bitmap);
            allVisibleQuads.Clear();
            foreach (Box cubie in rb)
            {
                camera = new Vector(forward.x * -5, forward.y * -5, forward.z * -5);
                cubie.Render(Matrix_LookAt(camera, forward, up, right), camera);
                foreach (Quad qd in cubie.visible) allVisibleQuads.Add(qd);
            }
            allVisibleQuads = allVisibleQuads.OrderBy(a => a.IsQuadOutside()).ThenByDescending(b => b.LengthFromCamera(camera)).ToList();
            if (showLetters)
            {
                foreach (Letter l in letters)
                {
                    l.Render(Matrix_LookAt(camera, forward, up, right), camera);
                    foreach (Quad q in l.visible) allVisibleQuads.Add(q);
                }
            }
            foreach (Quad q in allVisibleQuads)
            {
                PointF[] points = new PointF[5];
                points[0] = new PointF(q.points[0].x + transX, q.points[0].y + transY);
                points[1] = new PointF(q.points[1].x + transX, q.points[1].y + transY);
                points[2] = new PointF(q.points[2].x + transX, q.points[2].y + transY);
                points[3] = new PointF(q.points[3].x + transX, q.points[3].y + transY);
                points[4] = new PointF(q.points[0].x + transX, q.points[0].y + transY);
                bm.FillPolygon(q.color, points);
                if (q.color.Color != Color.FromArgb(20, 20, 20)) bm.DrawLines(stroke, points);
            }
            return bitmap;
        }
        float[,] Matrix_LookAt(Vector pos, Vector forward, Vector up, Vector right)
        {
            float[,] m =
            {
                { right.x, right.y, right.z, 0},
                { up.x, up.y, up.z, 0},
                { forward.x, forward.y, forward.z, 0},
                { pos.x, pos.y, pos.z, 1}
            };
            float[,] matrix =
            {
                { m[0,0], m[1,0], m[2,0], 0},
                { m[0,1], m[1,1], m[2,1], 0},
                { m[0,2], m[1,2], m[2,2], 0},
                { -(m[3,0] * m[0,0] + m[3,1] * m[0,1] + m[3,2] * m[0,2]),
                  -(m[3,0] * m[1,0] + m[3,1] * m[1,1] + m[3,2] * m[1,2]),
                  -(m[3,0] * m[2,0] + m[3,1] * m[2,1] + m[3,2] * m[2,2]), 1}
            };
            return matrix;
        }
        Vector Matrix3x3_MultiplyVector(Vector v, float[,] m)
        {
            float x, y, z;
            x = v.x * m[0, 0] + v.y * m[0, 1] + v.z * m[0, 2];
            y = v.x * m[1, 0] + v.y * m[1, 1] + v.z * m[1, 2];
            z = v.x * m[2, 0] + v.y * m[2, 1] + v.z * m[2, 2];
            return new Vector(x, y, z);
        }
        float[,] RotateGivenAxis(Vector u, float angle)
        {
            u.Normalize();
            float[,] rotateAxis = new float[3, 3];
            rotateAxis[0, 0] = (float)(Math.Cos(angle) + u.x * u.x * (1 - Math.Cos(angle)));
            rotateAxis[0, 1] = (float)(u.x * u.y * (1 - Math.Cos(angle)) - u.z * Math.Sin(angle));
            rotateAxis[0, 2] = (float)(u.x * u.z * (1 - Math.Cos(angle)) + u.y * Math.Sin(angle));
            rotateAxis[1, 0] = (float)(u.y * u.x * (1 - Math.Cos(angle)) + u.z * Math.Sin(angle));
            rotateAxis[1, 1] = (float)(Math.Cos(angle) + u.y * u.y * (1 - Math.Cos(angle)));
            rotateAxis[1, 2] = (float)(u.y * u.z * (1 - Math.Cos(angle)) - u.x * Math.Sin(angle));
            rotateAxis[2, 0] = (float)(u.z * u.x * (1 - Math.Cos(angle)) - u.y * Math.Sin(angle));
            rotateAxis[2, 1] = (float)(u.z * u.y * (1 - Math.Cos(angle)) + u.x * Math.Sin(angle));
            rotateAxis[2, 2] = (float)(Math.Cos(angle) + u.z * u.z * (1 - Math.Cos(angle)));
            return rotateAxis;
        }
    }
}
