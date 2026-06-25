/*Рассчитать значение z = Max(a, 2b) + Max(2a - b, b) 
 * определив и использовав пользовательский метод Max(x, y) – максимальное из двух чисел.*/
using System;

namespace ConsoleApp96
{
    class Program
    {
        static double Max(double x, double y)
        {
            return Math.Max(x, y);
        }
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите два числа ");
                double a = Convert.ToInt32(Console.ReadLine());
                double b = Convert.ToInt32(Console.ReadLine());
                double z = Max(a, 2 * b) + Max(2 * a - b, b);
                Console.WriteLine($"Сумма:{z}");}
            catch (System.FormatException)
            { Console.WriteLine("System.FormatException"); }
        }
    }
}
