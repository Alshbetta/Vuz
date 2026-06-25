using System;

/*Задан треугольник ABC длинами своих сторон a, b, c. 
 * Найти его медианы, написав пользовательский метод вычисления медианы  
 * (для стороны a). стороны a,b,c вводятся пользователем с клавиатуры.*/
namespace ConsoleApp96
{
    class Program
    {
        static double Median(double st1, double st2, double st3)
        {
            return 0.5 * Math.Sqrt((2 * Math.Pow(st2, 2)) + (2 * Math.Pow(st3, 2)) - Math.Pow(st1, 2));
        }
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите стороны треугольника");
                double a = Convert.ToDouble(Console.ReadLine());
                double b = Convert.ToDouble(Console.ReadLine());
                double c = Convert.ToDouble(Console.ReadLine());
                if (a + b > c && a + c > b && b + c > a)
                {
                    double med1 = Median(a, b, c);
                    double med2 = Median(b, c, a);
                    double med3 = Median(c, a, b);
                    Console.WriteLine($"Медианы треугольника:{med1}, {med2}, {med3}");
                }
                else
                { Console.WriteLine("Такого треугольника не существует"); }


            }
            catch (System.FormatException)
            { Console.WriteLine("System.FormatException"); }
        }
    }
}
for (int f = 0; f < hokkey_array.Length; f++)
{
    output(arr, hokkey_array[f].surname, hokkey_array[f].age, hokkey_array[f].games, hokkey_array[f].pr_shayba);
}
int all_age = 0;
for (int j = 0; j < hokkey_array.Length; j++)
{
    all_age += hokkey_array[j].age;
}
double middleAge = middle_age(arr, all_age);
Console.WriteLine(middleAge);
catch (System.IndexOutOfRangeException) { Console.WriteLine("Error"); }
catch (System.FormatException) { Console.WriteLine("Error"); }
using System;
namespace ConsoleApp106
{
    class Program
    {
        static int middle_age(int k, int age)
        {
            return age / k;
        }
        static void output(int k, string surname, byte age, int games, int pr_shayba)
        {
            Console.WriteLine($"Фамилия: {surname},\nвозраст: { age},\nколичесва игр { games},\nпропущенные шайбы {pr_shayba}, ");
        }
        static void Hokkey(int arr)
        {
            hokkey[] hokkey_array = new hokkey[arr];

            for (int i = 0; i < hokkey_array.Length; i++)
            {
                Console.WriteLine("Введите фамилию хоккеиста 1." + i);
                hokkey_array[i].surname = Console.ReadLine();
                Console.WriteLine("Введите возраст хоккеиста 1." + i);
                hokkey_array[i].age = Convert.ToByte(Console.ReadLine());
                Console.WriteLine("Введите количество игр хоккеиста 1." + i);
                hokkey_array[i].games = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите количество пропущенных шайб хоккеиста 1." + i);
                hokkey_array[i].pr_shayba = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Возможно вы ошиблись в вводе повторите ввод возраста 1." + i);
                hokkey_array[i].age = Convert.ToByte(Console.ReadLine());


                for (int f = 0; f < hokkey_array.Length; f++)
                {
                    output(arr, hokkey_array[f].surname, hokkey_array[f].age, hokkey_array[f].games, hokkey_array[f].pr_shayba);
                }
                int all_age = 0;
                for (int j = 0; j < hokkey_array.Length; j++)
                {
                    all_age += hokkey_array[j].age;
                }
                double middleAge = middle_age(arr, all_age);
                Console.WriteLine(middleAge);
            }
        }

        struct hokkey
        {
            public string surname;
            public byte age;
            public int games;
            public int pr_shayba;
        }


        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите количество хоккеистов");
                byte kol_vo = byte.Parse(Console.ReadLine());
                Hokkey(kol_vo);
                for (int i = 0; i <= kol_vo; i++)
                {
                    Console.WriteLine();
                }


            }

            catch (System.IndexOutOfRangeException) { Console.WriteLine("Error"); }
            catch (System.FormatException) { Console.WriteLine("Error"); }
        }
    }
}
