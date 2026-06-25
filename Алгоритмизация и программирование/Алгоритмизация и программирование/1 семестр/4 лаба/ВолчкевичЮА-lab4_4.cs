using System;
using System;

namespace ConsoleApp11
{
    class Program
    {
        static void Main(string[] args)
        {

            
            Console.WriteLine("Введите координату x:");
            Double x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите координату y:");
            Double y = Convert.ToDouble(Console.ReadLine());
            if ((Math.Pow(x, 2) + Math.Pow(y, 2) <= 1) && (y >= -1) && (y <= 1) && (x >= -1) && (y >= -x))
            { Console.WriteLine("Вы попали в цель"); }
            else { Console.WriteLine("Вы не попали в цель"); }
            Console.ReadKey();

        }
    }
}

