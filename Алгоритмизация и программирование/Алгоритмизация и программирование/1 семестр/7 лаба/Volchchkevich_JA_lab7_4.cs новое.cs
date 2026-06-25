using System;

namespace ConsoleApp58
{
    class Program
    {
        static void Main(string[] args)
        {

            string stroka = Console.ReadLine();
            while (stroka.IndexOf("  ") != -1)
            { stroka = stroka.Replace("  ", " "); }                        
            stroka = stroka.Replace(" ", ", ");
            Console.WriteLine(stroka);
        }
    }
}