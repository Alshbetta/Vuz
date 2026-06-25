using System;

namespace ConsoleApp58
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите n");
            int n = Convert.ToInt32(Console.ReadLine());
            char[] a = new char[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Введите {0}-й элемент", i + 1);
                a[i] = char.Parse(Console.ReadLine());
            }
            Console.WriteLine(a);

        }
    }
}
