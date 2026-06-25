using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace ConsoleApp151
{
  
    class Program
    {
        struct hokkey
        {
            public string surname;
            public int age;
            public int games;
            public int pr_shayba;
        }
       
        static void Main(string[] args)
        {

            // Создаем массив структур
            /*hokkey[] hokkey1 = new hokkey[] { new hokkey() { surname = "Гоголь", age = 26, games = 30 , pr_shayba = 44 },
                                             new hokkey() { surname = "Пушкин", age = 23, games = 3 , pr_shayba = 3 },
                                             new hokkey() { surname = "Лермонтов", age = 19, games = 12 , pr_shayba = 51 },};*/          
            hokkey[] hokkey1 = new hokkey[4];
            ReadFile(ref hokkey1);
            Menu(hokkey1);
           
        }

        private static void Menu(hokkey[] hokkey1)
        {
            try
            {
                Console.WriteLine(hokkey1.Length);
                Console.WriteLine("Введите:\n1 - хотите добавить нового хоккеиста,\n2 - изменить данные у уже существующего хоккеиста,\n3 - не хочу ничего менять ");
                int a = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < hokkey1.Length; i++)
                {
                    do
                    {
                        switch (a)
                        {
                            case 1:
                                Console.WriteLine("Введите фамилию хоккеиста ");
                                SaveToFile(hokkey1[hokkey1.Length-1].surname = Console.ReadLine());
                                Console.WriteLine("Введите возраст хоккеиста ");
                                SaveToFile(hokkey1[hokkey1.Length-1].age = Convert.ToByte(Console.ReadLine()));
                                Console.WriteLine("Введите количество игр хоккеиста ");
                                SaveToFile(hokkey1[hokkey1.Length-1].games = Convert.ToInt32(Console.ReadLine()));
                                Console.WriteLine("Введите количество пропущенных шайб хоккеиста ");
                                SaveToFile(hokkey1[hokkey1.Length-1].pr_shayba = Convert.ToInt32(Console.ReadLine()));
                                break;
                            case 2:
                                Console.WriteLine("Введите номер хоккеиста данные о котором хотите изменить. От 1 до "+ hokkey1.Length);
                                int number = Convert.ToInt32(Console.ReadLine());                                
                                Console.WriteLine("Введите:\n1 - изменить возраст. \n2 - изменить количество игр. \n3 - изменить количество пропущенных шайб");
                                int n = Convert.ToInt32(Console.ReadLine()); 
                                switch (n)
                                {
                                    case 1:
                                        Console.WriteLine("Введите новый возраст хоккеиста ");
                                        hokkey1[number].age = Convert.ToInt32(Console.ReadLine());                                       
                                        break;
                                    case 2:
                                        Console.WriteLine("Введите новое количество игр ");
                                        hokkey1[number].games = Convert.ToInt32(Console.ReadLine());
                                        break;
                                    case 3:
                                        Console.WriteLine("Введите новое количество пропущенных шайб ");
                                        hokkey1[number].pr_shayba = Convert.ToInt32(Console.ReadLine());
                                        break;
                                    case 4:
                                        break;
                                }
                                break;
                            case 3:
                                
                                break;
                            default:
                                Console.WriteLine("default");
                                break;
                      
                        }
                        Console.WriteLine("Введите:\n1 - хотите добавить нового хоккеиста,\n2 - изменить данные у уже существующего хоккеиста,\n3 - не хочу ничего менять ");
                        a = Convert.ToInt32(Console.ReadLine());

                    }
                    while (a != 3);
                }


                Console.WriteLine("Если хотите изменить что-то еще то введите фамилию еще раз");
                //Console.WriteLine(hokkey[i].surname, hokkey[i].age, hokkey[i].birth.day, hokkey[i].birth.month, hokkey[i].birth.year, hokkey[i].games, hokkey[i].pr_shayba);

            }


            catch (System.FormatException) { Console.WriteLine("error"); }
        }

      

        private static void SaveToFile(string surname)
        {
            string path =@"C:\Users\User\source\repos\TextFile5.txt";           
            File.AppendAllTextAsync(path, surname+"\n");                      
            Console.WriteLine("Сохранено");
        }
        private static void SaveToFile(int s)
        {
            string path = @"C:\Users\User\source\repos\TextFile5.txt";
            File.AppendAllTextAsync(path, s + "\n");
            Console.WriteLine("Сохранено");
        }

        private static void ReadFile(ref hokkey[] array)
        {
            List<string> h = new List<string>();
            string path = @"C:\Users\User\source\repos\TextFile5.txt";
            FileStream file1 = new FileStream(path, FileMode.Open); //создаем файловый поток
            StreamReader reader = new StreamReader(file1); // создаем «потоковый читатель» и связываем его с файловым потоком
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    array[i].surname = reader.ReadLine();
                    array[i].age = Convert.ToByte(reader.ReadLine());
                    array[i].games = Convert.ToInt32(reader.ReadLine());
                    array[i].pr_shayba = Convert.ToInt32(reader.ReadLine());

                }
            }
            catch (System.FormatException) { Console.WriteLine("Error"); }
            catch (System.OverflowException) { Console.WriteLine("Error"); }
            
            reader.Close(); //закрываем поток
            foreach (hokkey s in array)
            {
                Console.WriteLine("Фамилия: {0}, Возраст : {1}, Количество игр:{2}, Количество пропцщенных шайб: {3}", s.surname, s.age, s.games, s.pr_shayba);
            }

            Console.ReadLine();
        }   
    }
}
