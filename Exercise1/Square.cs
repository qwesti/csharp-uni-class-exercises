using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSHARP_UPR1
{
    internal class Square : Rectangle, IElipse
    {
        public static double GetArea(double side)
        {
            return Math.Pow(side, 2);
        }
    }
}
