using System;

namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число строк:");
            int stroka = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите число столбцов:");
            int stolbik = Convert.ToInt32(Console.ReadLine());
            int[,] array;
            array = new int[stroka, stolbik];

            Random gena = new Random();
            for (int str = 0; str < stroka; str++)
                for (int stlb = 0; stlb < stolbik; stlb++)
                {
                    array[str, stlb] = gena.Next(-100, 100);
                }
            for (int str = 0; str < stroka; str++)
            {
                for (int stlb = 0; stlb < stolbik; stlb++)
                {
                    Console.Write("{0}\t", array[str, stlb]);
                }
                Console.WriteLine();
            }
            var n = array[0, stolbik - 1];
            Console.WriteLine($"Верхний правый угол: {n}");
            n = array[stroka - 1, 0];
            Console.WriteLine($"Нижний левый угол: {n}");

        }
    }
}
