using System;
using System.Linq;

namespace Application
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            Console.Write("Введите n:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] array = new int[n];
            Random gena = new Random();
            for (int i = 0; i < n; i++)
            { array[i] = gena.Next(-100, 100); }
            foreach (int i in array)
            { Console.Write("{0}\t", i); }
            Console.WriteLine();
            int sum = 0;
            foreach (int i in array)
            { sum += i; }
            double AverageSum = sum / n;
            Console.WriteLine(AverageSum);
            int number = 0;
            foreach (int i in array)
            {
                if (Math.Abs(i) > AverageSum)
                { number = number + 1; }

            }
            Console.WriteLine(number);
        }
    }
}