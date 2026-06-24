using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worms
{
    class Noise
    {
        public static float[] GenerateNoise(float[] RandomInput)
        {
            float[] Output = new float[RandomInput.Length];
            for (int i = 0; i < Output.Length; i++)
            {
                float fNoise = 0.0f;
                float fScaleAcc = 0.0f;
                float fScale = 1.0f;
                for (int o = 0; o < 8; o++)
                {
                    int nPitch = Output.Length >> o;
                    int nSample1 = (i / nPitch) * nPitch;
                    int nSample2 = (nSample1 + nPitch) % Output.Length;
                    float fBlend = (i - nSample1) / (float)nPitch;
                    float fSample = (1.0f - fBlend) * RandomInput[nSample1] + fBlend * RandomInput[nSample2];
                    fScaleAcc += fScale;
                    fNoise += fSample * fScale;
                    fScale = fScale / 2.0f;
                }
                Output[i] = fNoise / fScaleAcc;
            }
            return Output;
        }
    }
}
