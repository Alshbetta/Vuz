using System;

namespace ConsoleApp39
{
    class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;

            for (int i = 0; i <= 90; i += 2)
            {
                sum += i;
            }
            Console.WriteLine(sum);
            Console.ReadKey();

        }
    }
}
