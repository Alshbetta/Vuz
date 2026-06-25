using System;
public class Program
{
    public static void Main()
    {
        int a, b, i, c;
        Console.WriteLine("Введите а ");
        a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите б ");
        b = Convert.ToInt32(Console.ReadLine());
        if (a % 2 != 0 || b % 2 != 0)
        {
            Console.WriteLine("error");
        }
        else
        {
            i = a + b;
            Console.WriteLine("Сумма {0}", i);
            while (i > 0)
            {

                Console.WriteLine("Введите число ");
                c = Convert.ToInt32(Console.ReadLine());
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