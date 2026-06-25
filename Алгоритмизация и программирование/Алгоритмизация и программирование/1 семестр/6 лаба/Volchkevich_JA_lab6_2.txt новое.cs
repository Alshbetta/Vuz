using System;

namespace ConsoleApp82
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Введите а ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите б ");
            int b = Convert.ToInt32(Console.ReadLine());
            if (b % 2 != 0 && a % 2 != 0)
            {
                Console.WriteLine("error");
            }
            else
            {
                int i = a + b;
                Console.WriteLine("Сумма {0}", i);
                while (i > 0)
                {

                    Console.WriteLine("Введите число ");
                    int c = Convert.ToInt32(Console.ReadLine());
                    i += c;
                    if (c % 2 != 0)
                    {
                        break;
                    }

                    Console.WriteLine("Новая сумма {0}", i);

                }
            }
        }
    }
}
