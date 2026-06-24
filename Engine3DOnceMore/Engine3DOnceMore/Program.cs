using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Engine3DOnceMore
{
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
            Console.WriteLine(mesh.tris.Count);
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
            Clear(Pixel.Black);
            fTheta += fElapsedTime;
            Matrix matRot = Matrix.RotationXYZ(fTheta * 0.5f, 0f, fTheta);
            viewed.Clear();
            foreach (Triangle tri in mesh.tris)
            {
                Triangle triProjected = new Triangle();
                Triangle triTr = new Triangle();
                Triangle triRotated = new Triangle();

                for (int i = 0; i < 3; i++)
                {
                    triRotated.p[i] = matRot.Multiply(tri.p[i]);
                    triTr.p[i] = triRotated.p[i].Clone();
                    triTr.p[i].z += fDistance;
                }
                Vector line1 = triTr.p[1] - triTr.p[0];
                Vector line2 = triTr.p[2] - triTr.p[0];
                Vector normal = line1.Cross(line2).Normalize();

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
                    triProjected.shade = Pixel.RGB(g, g, g);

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
                    viewed.Add(triProjected);
                }
            }
            viewed.Sort((t1, t2) => t2.ZValue().CompareTo(t1.ZValue()));
            //Console.WriteLine(viewed.Count);
            foreach (Triangle tri in viewed)
            {
                FillTriangle(tri.p[0], tri.p[1], tri.p[2], tri.shade);
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Engine3D e3d = new Engine3D();
            e3d.Construct(1200, 800, 1, 1);
        }
    }
}
