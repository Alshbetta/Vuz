using System;

namespace ConsoleApp11
{
    class Program
    {
        static void Main(string[] args)
        {
            int year;
            String era;
            Console.WriteLine("Введите год:");
            year = Convert.ToInt32(Console.ReadLine());
            if ((year < 0)||(year>=2000))
                return;
            Console.WriteLine("До нашей эры или после? ( ввести слово после или до) ");
            era = Console.ReadLine();
            if (year % 4 == 0)
            {
                Console.WriteLine("{0} {1} нашей эры - високосный ", year, era);

            }
            else
            {
                Console.WriteLine("{0} {1} нашей эры - невисокосный ", year, era);
            }
            Console.ReadKey();

        }
    }
}

