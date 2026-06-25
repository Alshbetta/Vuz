using System;
/*Задан треугольник ABC длинами своих сторон a, b, c. 
 * Найти его медианы, написав пользовательский метод вычисления медианы  
 * (для стороны a). стороны a,b,c вводятся пользователем с клавиатуры.
 Измените методы из задания 1*/
namespace ConsoleApp96
{
    class Program
    {
        static double Medians(double st1, double st2, double st3, ref double dl_med1) => dl_med1 = 0.5 * Math.Sqrt((2 * Math.Pow(st2, 2)) + (2 * Math.Pow(st3, 2)) - Math.Pow(st1, 2));
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите стороны треугольника");
                double a = Double.Parse(Console.ReadLine());
                double b = Double.Parse(Console.ReadLine());
                double c = Double.Parse(Console.ReadLine());
                double dl_med1 = 0;
                if (a + b > c && a + c > b && b + c > a)// проверяем существование треугольника 
                {
                    double median1 = Medians(a, b, c, ref dl_med1);
                    double median2 = Medians(b, c, a, ref dl_med1);
                    double median3 = Medians(c, a, b, ref dl_med1);
                    Console.WriteLine($"Медианы: {median1}, {median2}, {median3}");
                }
                else
                { Console.WriteLine("Такого треугольника не существует"); }
            }
            catch (System.FormatException)
            { Console.WriteLine("System.FormatException"); }
        }


    }
}