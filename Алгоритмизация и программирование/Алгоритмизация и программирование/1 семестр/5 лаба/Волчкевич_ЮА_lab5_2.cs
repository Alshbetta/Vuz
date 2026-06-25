using System;

namespace ConsoleApp26
{
    class Program
    {
        static void Main(string[] args)
        {
            string bykva, bykva1;

            Console.WriteLine("введите одну из следующих 5 букв латинского алфавита: М S N L B ");
            bykva = Console.ReadLine();
            bykva1 = bykva.ToLower();
            switch (bykva1)
            {
                case "m":
                    Console.WriteLine("Minsk");
                    break;
                case "s":
                    Console.WriteLine("Slutsk");
                    break;
                case "n":
                    Console.WriteLine("Nesvizh");
                    break;
                case "l":
                    Console.WriteLine("Lida");
                    break;
                case "b":
                    Console.WriteLine("Brest");
                    break;
                default:
                    Console.WriteLine("вы ввели неверную букву");
                    break;
            }
        }
    }
}
