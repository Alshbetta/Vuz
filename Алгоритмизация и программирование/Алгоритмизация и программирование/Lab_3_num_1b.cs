using System;
using System.IO;
//определить сколько учеников в пятой паралели 
namespace Lab_3_num_1b
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] students;
            int kol_voOfClasses, kol_voOfClassesInOneParalel;
            string path = @"C:\Users\User\source\repos\TextFile2.txt";
            NumberOfClasses(out kol_voOfClasses, out kol_voOfClassesInOneParalel);                      
            NumberOfClasses(out kol_voOfClasses, out kol_voOfClassesInOneParalel, path);        
            /* students = new int[kol_voOfClasses, kol_voOfClassesInOneParalel];
             Matrix_form(students);
             Output(students);
             Console.WriteLine($"Количество учеников в пятых классах:" + Summary(students));
                 {/*students = new int[11, 4];
             int n = students.GetLength(0);
             int m = students.GetLength(1);
             Random gena = new Random();
             for (int str = 0; str < n; str++)
                 for (int stlb = 0; stlb < m; stlb++)
                 {
                     students[str, stlb] = gena.Next(20, 40);
                 }
             for (int str = 0; str < n; str++)
             {
                 for (int stlb = 0; stlb < m; stlb++)
                 {
                     Console.Write("{0}\t", students[str, stlb]);
                 }
                 Console.WriteLine();
             }
                 }*/


        }

        private static void NumberOfClasses(out int n, out int m , string path)//чтение с файла
        {           
            FileStream file1 = new FileStream(path, FileMode.Open); //создаем файловый поток
            StreamReader reader = new StreamReader(file1); // создаем «потоковый читатель» и связываем его с файловым потоком
            n = Convert.ToInt32(reader.ReadLine()); //считываем 
            m = Convert.ToInt32(reader.ReadLine());
            reader.Close(); //закрываем поток
        }

         private static void NumberOfClasses(out int kol_vo1, out int kol_vo2)// c клавиатуры 
          {
              Console.WriteLine("Сколько классов обучается в школе?");
              kol_vo1 = Convert.ToInt32(Console.ReadLine());
              while(kol_vo1>11|| kol_vo1 < 1) {
                  Console.WriteLine("Введите количество классов еще раз");
                  kol_vo1 = Convert.ToInt32(Console.ReadLine());
              }
              Console.WriteLine("Сколько классов обучаетсяна параллели?");
              kol_vo2 = Convert.ToInt32(Console.ReadLine());
              while (kol_vo2 > 3 || kol_vo2 < 35)
              {
                  Console.WriteLine("Введите количество классов еще раз");
                  kol_vo2 = Convert.ToInt32(Console.ReadLine());
              }

          }//считываем информацию с клавиатуры

          private static int Summary(int[,] studentsб , int x )// поставленная задача 
          {
              int sum = 0;
         //     for (int i = x; i == x; i++)
              {
                  for (int j = 0; j < x; j++)
                  {
                      sum += students[x, j];
                  }
              }
               return sum;
          }

          private static void Output(int[,] students)
          {
              for (int str = 0; str < 11; str++)
              {
                  for (int stlb = 0; stlb < 4; stlb++)
                  {
                      Console.Write("{0}\t", students[str, stlb]);
                  }
                  Console.WriteLine();
              }
          }

          private static void Matrix_form(int[,] students)
          {

              int n = students.GetLength(0);
              int m = students.GetLength(1);
              Random gena = new Random();
              for (int str = 0; str < students.GetUpperBound(0) + 1; str++)
                  for (int stlb = 0; stlb < students.Length / students.GetUpperBound(0) + 1; stlb++)
                  {
                      students[str, stlb] = gena.Next(20, 40);
                  }

          }
    }
}
