using System;

namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] students;
            students = new int[11, 4];
            int n = students.GetLength(0);
            int m = students.GetLength(1);
            Random gena = new Random();
            for (int str = 0; str < n; str++)
                for (int stlb = 0; stlb < m; stlb++)
                {
                    students[str, stlb] = gena.Next(20, 40);
                }
            for (int str = 0; str < n; str++)
            {
                for (int stlb = 0; stlb < m; stlb++)
                {
                    Console.Write("{0}\t", students[str, stlb]);
                }
                Console.WriteLine();
            }
            int sum = 0;
            for (int i = 4; i == 4; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    sum += students[i, j];
                }
            }
            Console.WriteLine(sum);



        }
    }
}
