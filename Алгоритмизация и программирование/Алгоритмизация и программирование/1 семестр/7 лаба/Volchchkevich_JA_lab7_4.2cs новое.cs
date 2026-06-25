using System;

namespace System.Text.RegularExpressions
{
    class Program
    {
        static void Main(string[] args)
        {
            string str = Console.ReadLine();
            string rep = Regex.Replace(str, @"\s+", ", ");
            Console.WriteLine(rep);

        }
    }
}
