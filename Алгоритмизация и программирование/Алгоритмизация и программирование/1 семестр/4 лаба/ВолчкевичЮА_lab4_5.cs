using System;

namespace ConsoleApp11
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите x:");
            Double x = Convert.ToDouble(Console.ReadLine());
            Double y1 = x / (1 + Math.Pow(Math.E, 2));
            Double y2 = Math.Pow(Math.E, -x) / (1 + Math.Pow(x, 2));
            if (y1 == y2)
            { Console.WriteLine(" Числа равны "); }
            if (y1 > y2)
            { Console.WriteLine(" Первое число больше второго"); }
            else { Console.WriteLine("Второе число больше первого"); }
            Console.ReadKey();
        }
    }
}

