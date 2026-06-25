using System;

namespace ConsoleApp11
{
    class Program
    {
        static void Main(string[] args)
        {
            int a;
            Console.WriteLine("Введите число a:");
            a = Console.ReadLine();
            if (a > 0)
            {
                if (a > 100)
                { Console.WriteLine("Число  а больше ста"); }
                else
                { Console.WriteLine("Число  а меньше ста , но больше нуля"); }
            }
            else
            {
                Console.WriteLine("Число a меньше или равно нулю");
            }
            Console.ReadKey();

        }
    }
}
