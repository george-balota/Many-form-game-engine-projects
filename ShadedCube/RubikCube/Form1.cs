using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RubikCube
{
    public partial class Form1 : Form
    {
        Bitmap bitmap;
        Graphics bm;
        Mesh cube;
        Matrix matProj;
        Vector camera;
        Box cb,cb2;
        float angleX, angleY, angleZ;
        float angleInc = 0.03f;
        public Form1()
        {
            InitializeComponent();
            SetUp();
        }

        private void SetUp()
        {
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            bm = Graphics.FromImage(bitmap);
            //cube = new Mesh();

            ////SOUTH
            //cube.tris.Add(new Triangle(new Vector(0, 0, 0), new Vector(0, 1, 0), new Vector(1, 1, 0)));
            //cube.tris.Add(new Triangle(new Vector(0, 0, 0), new Vector(1, 1, 0), new Vector(1, 0, 0)));
            ////EAST
            //cube.tris.Add(new Triangle(new Vector(1, 0, 0), new Vector(1, 1, 0), new Vector(1, 1, 1)));
            //cube.tris.Add(new Triangle(new Vector(1, 0, 0), new Vector(1, 1, 1), new Vector(1, 0, 1)));
            ////NORTH
            //cube.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(1, 1, 1), new Vector(0, 1, 1)));
            //cube.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(0, 1, 1), new Vector(0, 0, 1)));
            ////WEST
            //cube.tris.Add(new Triangle(new Vector(0, 0, 1), new Vector(0, 1, 1), new Vector(0, 1, 0)));
            //cube.tris.Add(new Triangle(new Vector(0, 0, 1), new Vector(0, 1, 0), new Vector(0, 0, 0)));
            ////TOP
            //cube.tris.Add(new Triangle(new Vector(0, 1, 0), new Vector(0, 1, 1), new Vector(1, 1, 1)));
            //cube.tris.Add(new Triangle(new Vector(0, 1, 0), new Vector(1, 1, 1), new Vector(1, 1, 0)));
            ////BOTTOM
            //cube.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(0, 0, 1), new Vector(0, 0, 0)));
            //cube.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(0, 0, 0), new Vector(1, 0, 0)));

            //foreach (Triangle t in cube.tris)
            //{
            //    t.points[0] -= 0.5f;
            //    t.points[1] -= 0.5f;
            //    t.points[2] -= 0.5f;
            //}

            //camera = new Vector(0, 0, 0);

            //float fNear = 0.1f;
            //float fFar = 1000.0f;
            //float fFov = 90.0f;
            //float fAspectRatio = bitmap.Height / (float)bitmap.Width;
            //float fFovRad = 1.0f / (float)Math.Tan(fFov * 0.5f / 180.0f * Math.PI);
            //matProj = new Matrix();
            //matProj.m[0, 0] = fAspectRatio * fFovRad;
            //matProj.m[1, 1] = fFovRad;
            //matProj.m[2, 2] = fFar / (fFar - fNear);
            //matProj.m[3, 2] = (-fFar * fNear) / (fFar - fNear);
            //matProj.m[2, 3] = 1.0f;
            //matProj.m[3, 3] = 0.0f;
            cb = new Box(bitmap, new Vector(0, 0, 0));
            cb.CentreMode();
            //cb2 = new Box(bitmap, new Vector(10, 2, 5));
            //cb2.CentreMode();
        }

        private void Update(object sender, EventArgs e)
        {
            bm.Clear(Color.Transparent);

            if (Input.KeyPressed(Keys.Right)) angleY += angleInc;
            if (Input.KeyPressed(Keys.Left)) angleY -= angleInc;
            if (Input.KeyPressed(Keys.Up)) angleX -= angleInc;
            if (Input.KeyPressed(Keys.Down)) angleX += angleInc;

            if (Input.KeyPressed(Keys.Q)) cb.Scale(0.1f);
            if (Input.KeyPressed(Keys.E)) cb.Scale(-0.1f);

            //angleX += angleInc;
            //angleY += angleInc * 0.3f;
            //angleZ += angleInc * 0.5f;
            cb.RotateX(angleX);
            cb.RotateY(angleY);
            cb.RotateZ(angleZ);
            bitmap = cb.Render(bitmap);
            //cb2.RotateX(angleX);
            //cb2.RotateY(angleY);
            //cb2.RotateZ(angleZ);
            //bitmap = cb2.Render(bitmap);

            //Matrix matRotZ = new Matrix('Z', angleZ);
            //Matrix matRotY = new Matrix('Y', angleY);
            //Matrix matRotX = new Matrix('X', angleX);

            //foreach (Triangle tri in cube.tris)
            //{
            //    Triangle triRotatedX = matRotX.MatrixMult(tri);
            //    Triangle triRotatedXY = matRotY.MatrixMult(triRotatedX);
            //    Triangle triRotatedXYZ = matRotZ.MatrixMult(triRotatedXY);

            //    //OFFSET INTO THE SCREEN
            //    Triangle triTranslated = triRotatedXYZ;
            //    triTranslated.points[0].z = triRotatedXYZ.points[0].z + 1.5f;
            //    triTranslated.points[1].z = triRotatedXYZ.points[1].z + 1.5f;
            //    triTranslated.points[2].z = triRotatedXYZ.points[2].z + 1.5f;

            //    //GET THE NORMAL OF A TRIANGLE
            //    Vector line1 = triTranslated.points[1] - triTranslated.points[0];
            //    Vector line2 = triTranslated.points[2] - triTranslated.points[0];
            //    Vector normal = line2.CrossProduct(line1);
            //    normal.Normalise();

            //    //CHECK IF THE TRIANGLE IS VISIBLE
            //    if (normal.DotProduct(triTranslated.points[0] - camera) < 0.0f) 
            //    {
            //        //CALCULATE THE SHADING VALUE
            //        Vector dirLight = new Vector(0, 0, -1);
            //        dirLight.Normalise();
            //        float dp = normal.DotProduct(dirLight);
            //        float grayscale = map(dp, 0, 1, 0, 255);
            //        SolidBrush col = new SolidBrush(Color.FromArgb((int)grayscale, (int)grayscale, (int)grayscale));

            //        //PROJECT FROM 3D IN 2D
            //        Triangle triProjected = matProj.MatrixMult(triTranslated);

            //        //TRANSLATE INTO SCREEN SPACE
            //        for (int i = 0; i < 3; i++) 
            //        {
            //            triProjected.points[i] += 1.0f;
            //            triProjected.points[i].x *= 0.5f * bitmap.Width;
            //            triProjected.points[i].y *= 0.5f * bitmap.Height;
            //        }

            //        //DRAW TRIANGLES 
            //        PointF[] drp = new PointF[3];
            //        drp[0] = new PointF(triProjected.points[0].x, triProjected.points[0].y);
            //        drp[1] = new PointF(triProjected.points[1].x, triProjected.points[1].y);
            //        drp[2] = new PointF(triProjected.points[2].x, triProjected.points[2].y);
            //        bm.FillPolygon(col, drp);
            //        //bm.DrawLine(Pens.Black, drp[0], drp[1]);
            //        //bm.DrawLine(Pens.Black, drp[1], drp[2]);
            //        //bm.DrawLine(Pens.Black, drp[2], drp[0]);
            //    }
            //}
            Canvas.Image = bitmap;
        }

        float map(float value, float valuelowlimit, float valuehighlimit, float lowlimit, float highlimit)
        {
            if (value >= valuehighlimit) return highlimit;
            if (value <= valuelowlimit) return lowlimit;
            float valuelen = (float)Math.Sqrt(Math.Pow(valuelowlimit - valuehighlimit, 2));
            float limitlen = (float)Math.Sqrt(Math.Pow(lowlimit - highlimit, 2));
            float scaler = limitlen / valuelen;
            return (lowlimit + value * scaler);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e) { Input.ChangeState(e.KeyCode, true); }

        private void Form1_KeyUp(object sender, KeyEventArgs e) { Input.ChangeState(e.KeyCode, false); }
    }
}
