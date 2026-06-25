using System;
namespace ConsoleApp106
{
    class Program
    {
        static int middle_age(int k, int age)
        {
            return age / k;
        }
        static void output(int k,  string surname,  byte age,  int games,  int pr_shayba) 
        {
            Console.WriteLine($"Фамилия: {surname},\nвозраст: {age},\nколичесва игр {games},\nпропущенные шайбы {pr_shayba}, "); 
        }
        static void Hokkey(int arr) {                                         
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
                }

            for (int i = 0; i < hokkey_array.Length; i++) { 
                output(arr, hokkey_array[i].surname, hokkey_array[i].age, hokkey_array[i].games, hokkey_array[i].pr_shayba);}        
            int all_age = 0;
            for (int j = 0; j<hokkey_array.Length; j++)
            {                  
                all_age += hokkey_array[j].age;
            }
            double middleAge = middle_age(arr, all_age);
            Console.WriteLine("Cредний возраст:" + middleAge);
            Console.WriteLine("Список хоккеистов с возрастом больше 25:");
            for (int j = 0; j < hokkey_array.Length; j++)
            { 
                if (hokkey_array[j].age> 25) 
                {
                    Console.WriteLine(hokkey_array[j].surname);
                }}}        
        struct hokkey
        {
            public string surname;
            public byte age;
            public data birth;
            public int games;
            public int pr_shayba;
        }
        struct data
        {
            public byte day;
            public byte month;
            public byte year;
        }
        static void research(hokkey[] hokkey, int k)
        {
            for (int j = 1; j <= k; j++)
            {
                Console.WriteLine("Введите фамилию хоккеиста данные о котором вы хотите поменять вы хотите поменять: ");
                string player = Console.ReadLine();
                Console.WriteLine("Введите:\n1 - введение даты рождения,\n2 - изменение количествo сыграных игр,\n3 - изменение количества пропущенных шайб");
                int a = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < k; i++)
                {
                    if (hokkey[i].surname == player)
                    {
                        switch (a)
                        {
                            case 1:
                                Console.WriteLine("Введите новую дату рождения(dd mm yy): ");
                                hokkey[i].birth.day = Convert.ToByte(Console.ReadLine());
                                hokkey[i].birth.month = Convert.ToByte(Console.ReadLine());
                                hokkey[i].birth.year = Convert.ToByte(Console.ReadLine());
                                break;
                            case 2:
                                Console.WriteLine("Введите новое количество сыграных игр: ");
                                hokkey[i].games = Convert.ToInt32(Console.ReadLine());
                                break;
                            case 3:
                                Console.WriteLine("Введите новое количество пропущенных шайб: ");
                                hokkey[i].pr_shayba = Convert.ToInt32(Console.ReadLine());
                                break;
                            
                        }


                        Console.WriteLine(hokkey[i].surname, hokkey[i].age, hokkey[i].birth.day, hokkey[i].birth.month, hokkey[i].birth.year, hokkey[i].games, hokkey[i].pr_shayba);
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            try
            {
              Console.WriteLine("Введите количество хоккеистов");
              byte kol_vo = byte.Parse(Console.ReadLine());
                hokkey[] hokkey_array = new hokkey[kol_vo];
                Hokkey(kol_vo);
              for (int i = 0; i <= kol_vo; i++)
                {
                    Console.WriteLine();
                }
              research(hokkey_array, kol_vo);
            }
            catch (System.FormatException) { Console.WriteLine("Error"); }
        }
    }
}
