using System;

namespace ConsoleApp30
{
    class Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("Введите номер дня недели ");
            int day = Convert.ToInt32(Console.ReadLine());

            switch (day)
            {
                case 1:
                    Console.WriteLine("воскресенье");
                    break;
                case 2:
                    Console.WriteLine("понедельник");
                    break;
                case 3:
                    Console.WriteLine("вторник");
                    break;
                case 4:
                    Console.WriteLine("среда");
                    break;
                case 5:
                    Console.WriteLine("четверг");
                    break;
                case 6:
                    Console.WriteLine("пятница");
                    break;
                case 7:
                    Console.WriteLine("суббота");
                    break;
                default:
                    Console.WriteLine("введите нормальный номер");
                    break;
            }
        }
    }
}
