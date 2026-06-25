using System;
namespace ConsoleApp106
{
    class Program
    {
        static hokkey[] From_table(int k, hokkey[] hokkey_arr)//метод для определения данных хоккеистов с возрастом более 25
        {
            for (int i = 0; i < hokkey_arr.Length; i++)
            {
                if (hokkey_arr[i].age > 25)
                {
                     output(k, hokkey_arr[i].surname, hokkey_arr[i].age, hokkey_arr[i].games, hokkey_arr[i].pr_shayba);
                }
            }
            return hokkey_arr;

        }

        static void Hokkey(hokkey[] hokkey_arr, int arr)
        {


            try
            {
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
            catch (System.OverflowException) { Console.WriteLine("Error"); }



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
        static void research(hokkey[] hokkey, byte k)
        {
            try
            {
                Console.WriteLine("Введите фамилию хоккеиста данные о котором вы хотите поменять: ");
                
                                   
                    string player = Console.ReadLine();
                    Console.WriteLine("Введите:\n1 - введение дня рождения,\n2 - изменение количествa сыграных игр,\n3 - изменение количества пропущенных шайб,\n4 - не хочу ничего менять");
                    int a = Convert.ToInt32(Console.ReadLine());
                    for (int i = 0; i < k; i++)
                    {
                        if (hokkey[i].surname == player)
                        {
                            do {
                            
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
                                    
                                case 4:
                                    break;
                                default:
                                    Console.WriteLine("default");
                                    break;}
                            Console.WriteLine("Введите:\n1 - введение дня рождения,\n2 - изменение количествa сыграных игр,\n3 - изменение количества пропущенных шайб,\n4 - не хочу ничего менять");
                            a = Convert.ToInt32(Console.ReadLine());
                        }
                        while (a != 4) ;
                        }
                            

                                Console.WriteLine("Если хотите изменить что-то еще то введите фамилию еще раз");
                            //Console.WriteLine(hokkey[i].surname, hokkey[i].age, hokkey[i].birth.day, hokkey[i].birth.month, hokkey[i].birth.year, hokkey[i].games, hokkey[i].pr_shayba);
                        }
                    
                
            }
            catch (System.FormatException) { Console.WriteLine("error"); }
        }
        static void Main(string[] args)
        {
            try{
            Console.WriteLine("Введите количество хоккеистов");
            byte kol_vo = byte.Parse(Console.ReadLine());
            hokkey[] hokkey_array = new hokkey[kol_vo];
            Hokkey(hokkey_array, kol_vo);// метод для заполнения массива данными 
                Hokkey_Output(hokkey_array, kol_vo);// метод для вывода данных
                hokkey[] age_outof = new hokkey[kol_vo];
                double middle_age = 0;
                Middle_Age(hokkey_array, ref middle_age, kol_vo);//метод нахождения среднего возраста
                Console.WriteLine("Средний возраст хоккеистов:" + middle_age);// выводим возраст
                Console.WriteLine("Данные о хоккеистах cтарше 25");
                From_table(kol_vo, hokkey_array);//нахождение данных о хоккеистах с возрастом меньше 25   
                search_one(hokkey_array, kol_vo);//метод для выполнения поиска данных по одному из полей
                search_two(hokkey_array, kol_vo);
                research(hokkey_array, kol_vo);// таск 3 + метод для изменения данных неограниченное количество раз в пределах одного хоккеиста
            }
                catch (System.FormatException) { Console.WriteLine("Ой, кажется вы ввели что-то не то ..."); }
        }

        private static void search_two(hokkey[] hokkey_arr, byte k)
        {
            try
            {

                Console.WriteLine("если хотите получить количество игр хоккеиста и его количество пропущенных шайб просто введите его фамилию ");
                string player = Console.ReadLine();
                for (int i = 0; i < k; i++)
                {
                    if (hokkey_arr[i].surname == player)
                    {
                        Console.WriteLine("Количество игр "+ hokkey_arr[i].games + "\nКоличество пропущенных шайб " + hokkey_arr[i].pr_shayba);
                    }
                }
            }
            catch (IndexOutOfRangeException) { Console.WriteLine("Хоккеист с таким номером не определен"); }

        }
    

        private static void search_one(hokkey[] hokkey_array, byte kol_vo)
        {
            try {
                kol_vo -= 1;
                Console.WriteLine("если хотите получить количество игр хоккеиста просто введите его номер от 1 до "+ kol_vo);
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(hokkey_array[a-1].games);}
            catch (IndexOutOfRangeException) { Console.WriteLine("Хоккеист с таким номером не определен"); }

        }

        private static void Middle_Age(hokkey[] hokkey_arr, ref double age, int k)
        {
            
            age = 0;
            for (int j = 0; j < hokkey_arr.Length; j++)
            {
                age += hokkey_arr[j].age;
            }
            age = age / k;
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
