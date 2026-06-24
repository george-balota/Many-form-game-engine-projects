using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RubikCube
{
    class Box
    {
        Mesh boxMesh;
        Matrix matProj;
        Vector transformPos;
        float angX;
        float angY;
        float angZ;
        public Box(Bitmap bitmap, Vector transformPos)
        {
            this.transformPos = transformPos;
            boxMesh = new Mesh();
            //SOUTH
            boxMesh.tris.Add(new Triangle(new Vector(0, 0, 0), new Vector(0, 1, 0), new Vector(1, 1, 0)));
            boxMesh.tris.Add(new Triangle(new Vector(0, 0, 0), new Vector(1, 1, 0), new Vector(1, 0, 0)));
            //EAST
            boxMesh.tris.Add(new Triangle(new Vector(1, 0, 0), new Vector(1, 1, 0), new Vector(1, 1, 1)));
            boxMesh.tris.Add(new Triangle(new Vector(1, 0, 0), new Vector(1, 1, 1), new Vector(1, 0, 1)));
            //NORTH
            boxMesh.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(1, 1, 1), new Vector(0, 1, 1)));
            boxMesh.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(0, 1, 1), new Vector(0, 0, 1)));
            //WEST
            boxMesh.tris.Add(new Triangle(new Vector(0, 0, 1), new Vector(0, 1, 1), new Vector(0, 1, 0)));
            boxMesh.tris.Add(new Triangle(new Vector(0, 0, 1), new Vector(0, 1, 0), new Vector(0, 0, 0)));
            //TOP
            boxMesh.tris.Add(new Triangle(new Vector(0, 1, 0), new Vector(0, 1, 1), new Vector(1, 1, 1)));
            boxMesh.tris.Add(new Triangle(new Vector(0, 1, 0), new Vector(1, 1, 1), new Vector(1, 1, 0)));
            //BOTTOM
            boxMesh.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(0, 0, 1), new Vector(0, 0, 0)));
            boxMesh.tris.Add(new Triangle(new Vector(1, 0, 1), new Vector(0, 0, 0), new Vector(1, 0, 0)));

            float fNear = 0.1f;
            float fFar = 1000.0f;
            float fFov = 90.0f;
            float fAspectRatio = bitmap.Height / (float)bitmap.Width;
            float fFovRad = 1.0f / (float)Math.Tan(fFov * 0.5f / 180.0f * Math.PI);
            matProj = new Matrix();
            matProj.m[0, 0] = fAspectRatio * fFovRad;
            matProj.m[1, 1] = fFovRad;
            matProj.m[2, 2] = fFar / (fFar - fNear);
            matProj.m[3, 2] = (-fFar * fNear) / (fFar - fNear);
            matProj.m[2, 3] = 1.0f;
            matProj.m[3, 3] = 0.0f;
        }
        public void Scale(float scale)
        {
            transformPos.z += scale;
        }
        public void CentreMode()
        {
            foreach (Triangle t in boxMesh.tris)
            {
                t.points[0] -= 0.5f;
                t.points[1] -= 0.5f;
                t.points[2] -= 0.5f;
            }
        }
        public Bitmap Render(Bitmap bitmap)
        {
            Matrix matRotZ = new Matrix('Z', angZ);
            Matrix matRotY = new Matrix('Y', angY);
            Matrix matRotX = new Matrix('X', angX);

            foreach (Triangle tri in boxMesh.tris)
            {
                Triangle triRotatedX = matRotX.MatrixMult(tri);
                Triangle triRotatedXY = matRotY.MatrixMult(triRotatedX);
                Triangle triRotatedXYZ = matRotZ.MatrixMult(triRotatedXY);

                //OFFSET INTO THE SCREEN
                Triangle triTranslated = triRotatedXYZ;
                triTranslated.points[0].z = triRotatedXYZ.points[0].z + 1.5f;
                triTranslated.points[1].z = triRotatedXYZ.points[1].z + 1.5f;
                triTranslated.points[2].z = triRotatedXYZ.points[2].z + 1.5f;
                triTranslated.points[0] += transformPos;
                triTranslated.points[1] += transformPos;
                triTranslated.points[2] += transformPos;

                //GET THE NORMAL OF A TRIANGLE
                Vector line1 = triTranslated.points[1] - triTranslated.points[0];
                Vector line2 = triTranslated.points[2] - triTranslated.points[0];
                Vector normal = line2.CrossProduct(line1);
                normal.Normalise();

                //CHECK IF THE TRIANGLE IS VISIBLE
                if (normal.DotProduct(triTranslated.points[0]) < 0.0f)
                {
                    //CALCULATE THE SHADING VALUE
                    Vector dirLight = new Vector(0, 0, -1);
                    dirLight.Normalise();
                    float dp = normal.DotProduct(dirLight);
                    float grayscale = map(dp, 0, 1, 0, 255);
                    SolidBrush col = new SolidBrush(Color.FromArgb((int)grayscale, (int)grayscale, (int)grayscale));

                    //PROJECT FROM 3D IN 2D
                    Triangle triProjected = matProj.MatrixMult(triTranslated);

                    //TRANSLATE INTO SCREEN SPACE
                    for (int i = 0; i < 3; i++)
                    {
                        triProjected.points[i] += 1.0f;
                        triProjected.points[i].x *= 0.5f * bitmap.Width;
                        triProjected.points[i].y *= 0.5f * bitmap.Height;
                    }

                    //DRAW TRIANGLES 
                    PointF[] drp = new PointF[3];
                    drp[0] = new PointF(triProjected.points[0].x, triProjected.points[0].y);
                    drp[1] = new PointF(triProjected.points[1].x, triProjected.points[1].y);
                    drp[2] = new PointF(triProjected.points[2].x, triProjected.points[2].y);
                    var bm = Graphics.FromImage(bitmap);
                    bm.FillPolygon(col, drp);
                    //bm.DrawLine(Pens.Black, drp[0], drp[1]);
                    //bm.DrawLine(Pens.Black, drp[1], drp[2]);
                    //bm.DrawLine(Pens.Black, drp[2], drp[0]);
                }
            }
            return bitmap;
        }

        public void RotateX(float angle)
        {
            angX = angle;
        }
        public void RotateY(float angle)
        {
            angY = angle;
        }
        public void RotateZ(float angle)
        {
            angZ = angle;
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
    }
}
