using System;

namespace ConsoleApp81
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Введите а ");
            ushort a = Convert.(Console.ReadLine());
            /* Console.WriteLine("Введите б ");
             double b = Convert.ToDouble(Console.ReadLine());
            // double i = a + b;
            */
             
            double sum = 0;
            Console.WriteLine("Сумма {0}", a);
            while (a > 0)
            {
                sum+=a;
                Console.WriteLine("Введите число ");
                a = Convert.ToDouble(Console.ReadLine());
                /*
                if (c < 0)
                {
                    break;
                }
                a += c;
                Console.WriteLine("Новая сумма {0}", a);*/

            }
            Console.WriteLine("Новая сумма {0}", sum);
        }
    }
}