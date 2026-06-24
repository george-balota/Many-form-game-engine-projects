using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Isaac
{
    class Hexagon
    {
        private readonly double pi = 3.14;
        public int currentRadius;
        public int initialRadius;
        public int indexHole;
        public double offSetAngle;
        public double offSetAngleValue;
        public int center;
        public Point[] hexagonPath = new Point[6];

        public Hexagon(int indexHole, int currentRadius, double offSetAngleValue, int center)
        {
            initialRadius = 400;
            this.indexHole = indexHole;
            this.currentRadius = currentRadius;
            this.offSetAngleValue = offSetAngleValue;
            this.center = center;
        }

        public void Recalculate()
        {
            hexagonPath[0] = new Point((int)(center + (currentRadius * Math.Sin(pi + offSetAngle))),
                                       (int)(center + (currentRadius * Math.Cos(pi + offSetAngle))));
            hexagonPath[1] = new Point((int)(center + (currentRadius * Math.Sin(2 * pi / 3 + offSetAngle))),
                                       (int)(center + (currentRadius * Math.Cos(2 * pi / 3 + offSetAngle))));
            hexagonPath[2] = new Point((int)(center + (currentRadius * Math.Sin(pi / 3 + offSetAngle))),
                                       (int)(center + (currentRadius * Math.Cos(pi / 3 + offSetAngle))));
            hexagonPath[3] = new Point((int)(center + (currentRadius * Math.Sin(offSetAngle))),
                                       (int)(center + (currentRadius * Math.Cos(offSetAngle))));
            hexagonPath[4] = new Point((int)(center + (currentRadius * Math.Sin(-pi / 3 + offSetAngle))),
                                       (int)(center + (currentRadius * Math.Cos(-pi / 3 + offSetAngle))));
            hexagonPath[5] = new Point((int)(center + (currentRadius * Math.Sin(2 * -pi / 3 + offSetAngle))),
                                       (int)(center + (currentRadius * Math.Cos(2 * -pi / 3 + offSetAngle))));
        }

        public void ResetRadius()
        {
            currentRadius = initialRadius;
        }
    }
}
