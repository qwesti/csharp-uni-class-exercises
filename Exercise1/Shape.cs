using System;
using System.Collections.Generic;
using RealColor = System.Drawing.Color;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSHARP_UPR1
{
    internal abstract class Shape
    {
        public enum Colors
        {
            Blue,
            Red,
            Green
        }
        public int Color { get; set; }

        public RealColor GetColor()
        {
            switch (Color)
            {
                case (int)Colors.Red:
                    return RealColor.FromArgb(255, 0, 0);
                case (int)Colors.Green:
                    return RealColor.FromArgb(0, 255, 0);
                case (int)Colors.Blue:
                    return RealColor.FromArgb(0, 0, 255);
                default:
                    break;
            }
            return RealColor.Black;
        }

        public void SetColor(RealColor color)
        {
            if (color == RealColor.Red)
            {
                Color = (int)Colors.Red;
            }

            if (color == RealColor.Green)
            {
                Color = (int)Colors.Green;
            }

            if (color == RealColor.Blue)
            {
                Color = (int)Colors.Blue;
            }
        }

        public abstract double Perimeter();
        public abstract double Area();
        
    }
}
