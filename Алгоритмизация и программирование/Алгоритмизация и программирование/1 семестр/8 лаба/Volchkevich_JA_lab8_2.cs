using System;

namespace ConsoleApp85
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите n:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] array = new int[n];
            Random gena = new Random();
            for (int i = 0; i < n; i++)
            { array[i] = gena.Next(1, 100); }
            int sum = 0;
            foreach (int i in array)
            {sum += i; }
            double AverageSum = sum  / n;
            int number = 1;
            for (int i = 0; i < n; i++)
            { if (i < AverageSum)
                { number = number + 1; }
            }
            Console.WriteLine(number);
            
        }
    }
}
