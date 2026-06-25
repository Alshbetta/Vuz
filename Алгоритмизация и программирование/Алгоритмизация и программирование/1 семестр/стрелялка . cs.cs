using System;

namespace ConsoleApp41
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.BackgroundColor = ConsoleColor.DarkMagenta; 

            Console.ForegroundColor = ConsoleColor.White;
            string a = "Вы не попали в цель";
            string b = "Вы попали в цель";
            Double x, y, da, net;
            da = 0;
            net = 0;
            Console.WriteLine("Введите координату x:");
            x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите координату y:");
            y = Convert.ToDouble(Console.ReadLine());
            if ((Math.Pow(x, 2) + Math.Pow(y, 2) <= 1) && (y >= -1) && (y <= 1) && (x >= -1) && (y >= -x))
            { Console.WriteLine(b);
                da += 1;
            }
            else { Console.WriteLine(a);
                net += 1;
            }
           

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Введите координату x:");
            x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите координату y:");
            y = Convert.ToDouble(Console.ReadLine());
            if ((Math.Pow(x, 2) + Math.Pow(y, 2) <= 1) && (y >= -1) && (y <= 1) && (x >= -1) && (y >= -x))
            {
                Console.WriteLine(b);
                da += 1;
            }
            else
            {
                Console.WriteLine(a);
                net += 1;
            }
            Console.ReadKey();
            Console.Clear();
            

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Введите координату x:");
            x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите координату y:");
            y = Convert.ToDouble(Console.ReadLine());
            if ((Math.Pow(x, 2) + Math.Pow(y, 2) <= 1) && (y >= -1) && (y <= 1) && (x >= -1) && (y >= -x))
            {
                Console.WriteLine(b);
                da += 1;
            }
            else
            {
                Console.WriteLine(a);
                net += 1;
            }
            Console.ReadKey();
            Console.Clear();
            if (da >0)
            {
                
                if (da > 0 && da < 2)
                { Console.WriteLine("Вы попали один раз. Может стоит еще потренироваться ?"); }
                if (da> 1 && da < 3 )
                { Console.WriteLine("Вы попали два раза. У вас неплохо получается. Так держать "); }
                if (da > 2  )
                { Console.WriteLine("Вы попали три раза. Вы прирожденный стрелок !!!!"); }
            }
            else
            { Console.WriteLine("Вы не попали ни разу. Попробуйте еще раз"); }

        }
    }
}
