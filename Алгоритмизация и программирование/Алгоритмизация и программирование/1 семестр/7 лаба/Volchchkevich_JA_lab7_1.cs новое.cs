using System;

namespace ConsoleApp84
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Введите число в двоичной системе (используйте только 1 и 0) ");
            string str = Console.ReadLine();

            for (int i = 0; i < str.Length; i++)
            {
                while (true)
                {
                    if ((str[i] == '1') || (str[i] == '0'))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Исключение не обработано , повторите ввод ");
                        str = Console.ReadLine();

                    }
                }

            }

            int _int = Convert.ToInt32(str, 2);
            string st = Convert.ToString(_int, 10);
            Console.WriteLine($"Число в десятичной системе : {st} ");


            Console.ReadLine();
        }
}}

        
    

