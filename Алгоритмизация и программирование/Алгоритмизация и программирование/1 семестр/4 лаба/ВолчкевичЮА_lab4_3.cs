using System;

namespace ConsoleApp11
{
    class Program
    {
        static void Main(string[] args)
        {

            Double money;
            ushort kod;
            Console.WriteLine("Введите код города:");
            kod = Convert.ToUInt32(Console.ReadLine());
            ushort time;
            Console.WriteLine("Введите время переговоров  в минутах");
            time = Convert.ToUInt32(Console.ReadLine());
            if (kod == 172)
            {
                money = ((time * 15) / 100);

                

                if (kod == 152)
                {
                    money = ((time * 18) / 100);

                    
                    if (kod == 4885)
                    {
                        money = ((time * 103) / 100);

                        
                    }
                }
            }Console.WriteLine("{0} рублей стоимость переговоров  ", money);
            else
            {
                Console.WriteLine(" такого оперататора нет  ");
            }
            Console.ReadKey();

        }
    }
}

