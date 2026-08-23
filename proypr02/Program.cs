using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proypr02
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
            double m, cm;

            Console.WriteLine("Ingrese metros:");
            m = double.Parse(Console.ReadLine());

            cm = m * 100;

            Console.WriteLine($" metros: {m:f2} a cm:{cm:F2}");
            Console.ReadKey();
            */

            double h, m, s;

            Console.WriteLine("Horas:");
            h = double.Parse(Console.ReadLine());

            Console.WriteLine("Minutos:");
            m = double.Parse(Console.ReadLine());

            Console.WriteLine("Segundos:");
            s = double.Parse(Console.ReadLine());

            s = h * 3600 + m * 60 + s ;
            Console.WriteLine($"El total de segundos es:{s:N2}");
            Console.ReadKey();
        }
    }
}
