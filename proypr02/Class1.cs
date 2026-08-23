using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proypr02
{
    public class Class1
    {
        public double cuadrado(double n)
        {
            return n * n;
        }

        public static double cuadrado(double num)
        {
            return num * num;
        }

        public static double raizCubica(double num)
        {
            return Math.Pow(num,(1/3.0));
        }

        public static double raizQuinta(double num)
        {
            return Math.Pow(num, (1 / 5.0));
        }

    }
}
