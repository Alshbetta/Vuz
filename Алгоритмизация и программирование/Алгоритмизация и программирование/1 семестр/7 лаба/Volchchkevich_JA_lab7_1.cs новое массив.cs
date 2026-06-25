using System;

namespace ConsoleApp93
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите n:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] array = new int[n];
            Random for_random = new Random();
            for (int a = 0; a < n; a++)
            {
                array[a] = for_random.Next(1, 100);
            }
            for (int i = 0; i < n; i++)
            { Console.Write("{0}\t", array[i]); }
            Console.WriteLine();

            foreach (int i in array)
            {
                if (n > 20)
                { array = null; }
                else
                {
                   if (i > 9)
                    { Console.Write("**\t"); }
                   else
                    { Console.Write("*\t");  }
                   } 
                

            }            
        }
    }
}
