using System;

namespace ConsoleApp62
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите n:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] array = new int[n];
            Random y = new Random();
            for (int a = 0; a < n; a++)
            {
                array[a] = y.Next(1, 100);
            }

            for (int i = 0; i < n; i++)
            {
                if (n > 20)
                { array = null; }
                else
                {
                    while (i < n)
                    {
                        Console.WriteLine("*");
                        i++;
                    }
                }

            }

        }
    }
}
