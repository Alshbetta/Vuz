using System;

namespace ConsoleApp92
{
    class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            int count = 1;
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsNumber(s[i]))
                {

                    count *= Convert.ToInt32(s[i].ToString());

                }
            }
            Console.WriteLine(count);
        }
    }
}
