using System;
namespace ConsoleApp106
{
    class Program
    {
        static double From_table(int k, hokkey[] hokkey_arr, ref string[] surname, ref double middle_age)//метод для определения среднего возраста хоккеистов и выведения фамилий хоккеистов с возрастом более 25
        {
            int all_age = 0;
            for (int j = 0; j < hokkey_arr.Length; j++)
            {
                all_age += hokkey_arr[j].age;
            }
            middle_age = all_age / k;                    
            for (int j = 0; j < hokkey_arr.Length; j++)
            {
                if (hokkey_arr[j].age < 25)
                {
                     surname[j] = hokkey_arr[j].surname;
                }
            }

            return middle_age;

        }
        
        static void Hokkey(hokkey[] hokkey_arr, int arr)
        {
             
            
            try {
            for (int i = 0; i < hokkey_arr.Length; i++)
            {
                Console.WriteLine("Введите фамилию хоккеиста 1." + i);
                hokkey_arr[i].surname = Console.ReadLine();
                Console.WriteLine("Введите возраст хоккеиста 1." + i);
                hokkey_arr[i].age = Convert.ToByte(Console.ReadLine());
                Console.WriteLine("Введите количество игр хоккеиста 1." + i);
                hokkey_arr[i].games = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите количество пропущенных шайб хоккеиста 1." + i);
                hokkey_arr[i].pr_shayba = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Возможно вы ошиблись в вводе повторите ввод возраста 1." + i);
                hokkey_arr[i].age = Convert.ToByte(Console.ReadLine());
                }
            }
            catch (System.FormatException) { Console.WriteLine("Error"); }
            catch(System.OverflowException) { Console.WriteLine("Error"); }



        }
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
            try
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
            catch (System.FormatException) { Console.WriteLine("error"); }
        }
        static void Main(string[] args)
        {           
                Console.WriteLine("Введите количество хоккеистов");
                byte kol_vo = byte.Parse(Console.ReadLine());
                hokkey[] hokkey_array = new hokkey[kol_vo];
                Hokkey(hokkey_array, kol_vo);// метод для заполнения массива данными 
                Hokkey_Output(hokkey_array, kol_vo);// метод для вывода данных
                string [] age_outof = new string[kol_vo];
                double middle_age = 0;
                From_table(kol_vo, hokkey_array, ref age_outof, ref middle_age);
                Console.WriteLine("Средний возраст хоккеистов:" + middle_age);
            for (int i = 0; i < age_outof.Length; i++)
            {
                Console.Write("Хоккеисты с возрастом меньше 25:" + age_outof[i]);
                Console.Write(", ");
            }
                research(hokkey_array, kol_vo);
        }

        private static void Hokkey_Output(hokkey[] hokkey_array, byte kol_vo)
        {
            for (int i = 0; i < kol_vo; i++)
            {
                output(kol_vo, hokkey_array[i].surname, hokkey_array[i].age, hokkey_array[i].games, hokkey_array[i].pr_shayba);
            }
            
        }
        static void output(int k, string surname, byte age, int games, int pr_shayba)
        {
            Console.WriteLine($"Фамилия: {surname},\nвозраст: {age},\nколичесва игр {games},\nпропущенные шайбы {pr_shayba} ");
        }
    }
}
