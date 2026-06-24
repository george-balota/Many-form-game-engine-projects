using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tetris
{
    //the figure class
    class Figure
    {
        //it holds a color
        public SolidBrush color;

        //the 4 points that make the figure
        public Point[] form;

        //the position in which will the figure be put at first
        //its at -3 Y meaning it will be above the window at first so it will slide down beautifuly
        public Point initialPosition = new Point(0, -3);

        //if it is enabled or dissabled
        public bool enabled;
    }
}
