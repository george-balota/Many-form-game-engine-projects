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

namespace _3DEngine
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Engine3D e = new Engine3D();
            e.Construct(this, 1200, 800);
        }
        class Engine3D : FormGameEngine
        {
            Mesh mesh;
            Matrix mProjection;
            Vector vCamera;
            List<Triangle> viewed;
            float fTheta = 0f;
            float fDistance;
            float w;
            float h;
            public Engine3D()
            {
                AppName = "GameEngine3D";
            }
            public override void OnUserCreate()
            {
                vCamera = new Vector();
                mesh = new Mesh();
                //mesh.tris.Add(new Triangle(0.0f, 0.0f, 0.0f, 0.0f, 1.0f, 0.0f, 1.0f, 1.0f, 0.0f));
                //mesh.tris.Add(new Triangle(0.0f, 0.0f, 0.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f));
                //mesh.tris.Add(new Triangle(1.0f, 0.0f, 0.0f, 1.0f, 1.0f, 0.0f, 1.0f, 1.0f, 1.0f));
                //mesh.tris.Add(new Triangle(1.0f, 0.0f, 0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f));
                //mesh.tris.Add(new Triangle(1.0f, 0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 0.0f, 1.0f, 1.0f));
                //mesh.tris.Add(new Triangle(1.0f, 0.0f, 1.0f, 0.0f, 1.0f, 1.0f, 0.0f, 0.0f, 1.0f));
                //mesh.tris.Add(new Triangle(0.0f, 0.0f, 1.0f, 0.0f, 1.0f, 1.0f, 0.0f, 1.0f, 0.0f));
                //mesh.tris.Add(new Triangle(0.0f, 0.0f, 1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, 0.0f));
                //mesh.tris.Add(new Triangle(0.0f, 1.0f, 0.0f, 0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f));
                //mesh.tris.Add(new Triangle(0.0f, 1.0f, 0.0f, 1.0f, 1.0f, 1.0f, 1.0f, 1.0f, 0.0f));
                //mesh.tris.Add(new Triangle(1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f));
                //mesh.tris.Add(new Triangle(1.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, 1.0f, 0.0f, 0.0f));
                mesh.LoadFromObjectFile("../../assets/Cow.obj");
                fDistance = 8f;
                Debug.WriteLine(mesh.tris.Count);
                viewed = new List<Triangle>();
                float fNear = 0.1f;
                float fFar = 1000.0f;
                float fFov = 90.0f;
                float fAspectRatio = ScreenHeight() / (float)ScreenWidth();
                float fFovRad = 1.0f / (float)Math.Tan(fFov * 0.5f / 180.0f * 3.14159f);
                mProjection = new Matrix(4, 4);
                mProjection.matrix[0, 0] = fAspectRatio * fFovRad;
                mProjection.matrix[1, 1] = fFovRad;
                mProjection.matrix[2, 2] = fFar / (fFar - fNear);
                mProjection.matrix[3, 2] = (-fFar * fNear) / (fFar - fNear);
                mProjection.matrix[2, 3] = 1.0f;
                w = ScreenWidth();
                h = ScreenHeight();
            }
            public override void OnUserUpdate(float fElapsedTime)
            {
                gCanvas.Clear(Color.Black);
                Matrix matRotZ = Matrix.RotationZ(fTheta);
                Matrix matRotX = Matrix.RotationX(fTheta * 0.5f);
                fTheta += 1.0f * fElapsedTime;
                viewed.Clear();
                foreach (Triangle tri in mesh.tris)
                {
                    Triangle triProjected = new Triangle();
                    Triangle triTr = new Triangle();
                    Triangle triRotatedZ = new Triangle();
                    Triangle triRotatedZX = new Triangle();

                    for (int i = 0; i < 3; i++)
                    {
                        triRotatedZ.p[i] = matRotZ.Multiply(tri.p[i]);
                        triRotatedZX.p[i] = matRotX.Multiply(triRotatedZ.p[i]);
                        triTr.p[i] = triRotatedZX.p[i].Clone();
                        triTr.p[i].z += fDistance;
                    }

                    Vector line1 = triTr.p[1] - triTr.p[0];
                    Vector line2 = triTr.p[2] - triTr.p[0];
                    Vector normal = line1.Cross(line2).Normalize();

                    //if the camera can see the triangle, we project and draw it
                    if (normal.Dot(triTr.p[0] - vCamera) < 0f)
                    {
                        Vector dirlight = new Vector(0f, 0f, -1f).Normalize();
                        float dp = normal.Dot(dirlight);

                        for (int i = 0; i < 3; i++)
                        {
                            Matrix vec = new Matrix(new float[,] { { triTr.p[i].x, triTr.p[i].y, triTr.p[i].z, 1f } });
                            Matrix mat = vec.Multiply(mProjection);
                            triProjected.p[i].x = mat.matrix[0, 0];
                            triProjected.p[i].y = mat.matrix[0, 1];
                            triProjected.p[i].z = mat.matrix[0, 2];
                            if (mat.matrix[0, 3] != 0f) triProjected.p[i] /= mat.matrix[0, 3];
                        }

                        int g = (int)Utility.Map(dp, 0, 1, 0, 255);
                        triProjected.shade = Color.FromArgb(g, g, g);

                        // Scale into view
                        triProjected.p[0].x += 1.0f;
                        triProjected.p[0].y += 1.0f;
                        triProjected.p[1].x += 1.0f;
                        triProjected.p[1].y += 1.0f;
                        triProjected.p[2].x += 1.0f;
                        triProjected.p[2].y += 1.0f;
                        triProjected.p[0].x *= 0.5f * w;
                        triProjected.p[0].y *= 0.5f * h;
                        triProjected.p[1].x *= 0.5f * w;
                        triProjected.p[1].y *= 0.5f * h;
                        triProjected.p[2].x *= 0.5f * w;
                        triProjected.p[2].y *= 0.5f * h;
                        // Store triangle for sorting
                        viewed.Add(triProjected);
                    }
                }
                Debug.WriteLine(viewed.Count);
                viewed.Sort((t1, t2) => t2.ZValue().CompareTo(t1.ZValue()));
                foreach (Triangle tri in viewed)
                {
                    tri.Render(gCanvas, false);
                }
            }
        }
    }
}
