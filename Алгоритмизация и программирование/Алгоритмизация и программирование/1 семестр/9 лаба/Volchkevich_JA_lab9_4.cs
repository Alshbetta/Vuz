using System;

namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите n: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] array2 = new int[n, n];
            Random rnd = new Random();
            for (int str = 0; str < n; str++)
            {
                for (int stlb = 0; stlb < n; stlb++)
                {
                    array2[str, stlb] = rnd.Next(100);
                    Console.Write("{0}\t", array2[str, stlb]);
                }
                Console.WriteLine();
            }
            Console.WriteLine("Одномерный массив: ");
            int[] array1 = new int[n - 1];
            int count = 0;
            for (int str = 0; str < n; str++)
            {
                for (int stlb = str + 1; stlb < n; stlb++)
                {
                    array1[count] = array2[str, stlb];
                    Console.Write("{0}\t", array1[count]);
                }

            }



        }
    }
}
