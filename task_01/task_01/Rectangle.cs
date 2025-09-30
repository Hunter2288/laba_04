using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_01
{
    class Rectangle
    {
        public int xL { get; set; }
        public int yL { get; set; }
        public int xR { get; set; }
        public int yR { get; set; }
        public Rectangle(int xL, int yL, int xR, int yR)
        {
            this.xL = xL;
            this.yL = yL;
            this.xR = xR;
            this.yR = yR;
        }

        public bool Contains(Point point)
        {
            if((xL <= point.x && point.x <= xR) && (yL <= point.y && point.y <= yR))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
