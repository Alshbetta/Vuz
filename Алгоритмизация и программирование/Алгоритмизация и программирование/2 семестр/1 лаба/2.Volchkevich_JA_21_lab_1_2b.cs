/*Рассчитать значение z = Max(a, 2b) + Max(2a - b, b) 
 * определив и использовав пользовательский метод Max(x, y) – максимальное из двух чисел.
 Измените методы из задания 1. Из этих методов сделайте методы, которые вместо того, чтобы вернуть результат с помощью оператора return,
возвращали бы результат через параметр, передаваемый по ссылке*/
using System;
namespace ConsoleApp96
{
    class Program
    {
        static double Max(double x, double y, out double maximym) => maximym = Math.Max(x, y);
        static double Max(double x, double y)
        {     return Math.Max(x, y);

        }
        static void Main(string[] args)
        {
            double maximym = 0;
            try
            {
                Console.WriteLine("Введите два числа ");
                double a = Convert.ToInt32(Console.ReadLine());
                double b = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Сумма:{Max(a, 2 * b, out maximym) + Max(a * 2 - b, b, out maximym)}");
            }
            catch (System.FormatException)
            { Console.WriteLine("System.FormatException"); }
        }
    }
}
