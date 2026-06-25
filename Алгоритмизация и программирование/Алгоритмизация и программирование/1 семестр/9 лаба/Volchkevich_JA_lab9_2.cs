using System;

namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] A;
            int n = 12; int m = 10, element = 1;
            A = new int[n, m];
            for (int str = 0; str < 12; str++)
                for (int stlb = 0; stlb < 10; stlb++) { A[str, stlb] = element; element++; ; };
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 10; j++)
                    Console.Write(String.Format("{0,3}\t", A[i, j]));
                Console.WriteLine();
            }


        }
    }
}
