using System;

namespace ConsoleApp25
{
    class Program
    {
        static void Main(string[] args)
        {
            string predmet, predmet1;

            Console.WriteLine("Введите название предмета");
            predmet = Console.ReadLine();
            predmet1 = predmet.ToLower();
            switch (predmet1)
            {
                case "культурология":
                    Console.WriteLine("зачет");
                    break;
                case "история":
                   
                case "философия":
                   
                case "иностранный язык":
                    Console.WriteLine("зачет, экзамен");
                    break;
                case "экономика":
                    Console.WriteLine("экзамен");
                    break;
                default:
                    Console.WriteLine("нет в базе, проверьте написание и попробуйте снова");
                    break;

            }
        }
    }
}
