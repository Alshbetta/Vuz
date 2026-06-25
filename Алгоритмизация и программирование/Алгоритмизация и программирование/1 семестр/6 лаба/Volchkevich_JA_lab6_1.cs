using System;

namespace ConsoleApp37
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Введите а ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите б ");
            double b = Convert.ToDouble(Console.ReadLine());
            double i = a + b;

            while (i > 0)
            {
                Console.WriteLine("Сумма {0}", i);
                Console.WriteLine("Введите число ");
                c = Convert.ToDouble(Console.ReadLine());
                i += c;
                if (c < 0)
                
                    break;
                

                Console.WriteLine("Новая сумма {0}", i);
             
            }
        }
    }
}
