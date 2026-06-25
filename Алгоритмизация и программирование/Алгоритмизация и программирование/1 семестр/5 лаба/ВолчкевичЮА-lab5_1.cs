using System;

namespace ConsoleApp24
{
    class Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("Введите название предмета");
            string predmet = Console.ReadLine();
            string predmet1 = predmet.ToLower();
            switch (predmet1)
            {
                case "культурология ":
                    Console.WriteLine("зачет");
                    break;
                case "история":
                    Console.WriteLine("зачет, экзамен");
                    break;
                case "философия":
                    Console.WriteLine("зачет, экзамен");
                    break;
                case "иностранный язык":
                    Console.WriteLine("зачет, экзамен");
                    break;
                case "экономика":
                    Console.WriteLine("экзамен");
                    break;
                default:
                    Console.WriteLine("нет в базе");
                    break;

            }
        }
    }
}
