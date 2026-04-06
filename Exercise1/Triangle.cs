using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace CSHARP_UPR1
{
    internal class Triangle<T> : Shape, IElipse where T : INumber<T>
    {
        public T A { get; set; }
        public T B { get; set; }
        public T C { get; set; }
        public static bool GetInstance(T a, T b, T c, ref Triangle<T> triangle)
        {
            if (a + b <= c) return false;
            if (c + b <= a) return false;
            if (a + c <= b) return false;

            triangle.A = a;
            triangle.B = b;
            triangle.C = c;

            return true;
        }

        public bool IsElipse()
        {
            return false;
        }
        public override double Area()
        {
            double a = double.Parse(A.ToString());
            double b = double.Parse(B.ToString());
            double c = double.Parse(C.ToString());

            double s = (a+b+c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        }

        public override double Perimeter()
        {
            T perimeter = A + B + C;

            return double.Parse(perimeter.ToString());
        }
    }
}
