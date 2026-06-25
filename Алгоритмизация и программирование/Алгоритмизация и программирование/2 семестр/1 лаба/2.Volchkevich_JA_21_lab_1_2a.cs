using System;

/*Задан треугольник ABC длинами своих сторон a, b, c. 
 * Найти его медианы, написав пользовательский метод вычисления медианы  
 * (для стороны a). стороны a,b,c вводятся пользователем с клавиатуры.
 Измените методы из задания 1. Из этих методов сделайте методы, которые вместо того, чтобы вернуть результат 
с помощью оператора return, возвращали бы результат через параметр, передаваемый по ссылке*/
namespace ConsoleApp96
{
    class Program
    {
        public static double Medians(double st1, double st2, double st3, out double dl_med) => dl_med = 0.5 * Math.Sqrt((2 * Math.Pow(st2, 2)) + (2 * Math.Pow(st3, 2)) - Math.Pow(st1, 2));

        public static void Input(out double x)
        {
            Console.WriteLine("введите длину стороны");
            x = Convert.ToDouble(Console.ReadLine());

        }
        static void Main(string[] args)
        {
            try
            {
                Input(out double a);
                Input(out double b);
                Input(out double c);
                double dl_med1 = 0;
                if (a + b > c && a + c > b && b + c > a)// проверяем существование треугольника 
                {
                    double median1 = Medians(a, b, c, out dl_med1);
                    double median2 = Medians(b, c, a, out dl_med1);
                    double median3 = Medians(c, a, b, out dl_med1);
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

