using System;
using System.IO;
using System.Text;
//определить сколько учеников в пятой паралели 
namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] students;
            students = new int[11, 4];
            int str = 0;
            int slb = 0;
            Size(ref str, ref slb);
            Matrix_form(students, str, slb);
            SaveToFile( students, str, slb);
            Summary(students);
            StreamReader reader = new StreamReader("info.txt"); // создаем «потоковый читатель» и связываем его с файловым потоком
            Console.WriteLine(reader.ReadToEnd()); //считываем все данные с потока и выводим на экран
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
            }*/
            }

        }

        private static void Size(ref int str, ref int slb)//1
        {
            Console.WriteLine("введите число строк");
            str = Convert.ToInt32(Console.ReadLine());
            StreamWriter print = new StreamWriter("out.txt", false); // перезапись в файл
            print.Write(str);
            Console.WriteLine("введите число столбцов");
            str = Convert.ToInt32(Console.ReadLine());
            print.Write(slb);
            print.Close();
        }

        private static void Summary(int[,] students)//3
        {
            int sum = 0;
            for (int i = 4; i == 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    sum += students[i, j];
                }
            }
            Console.WriteLine($"Количество учеников в пятых классах:" + sum);
        }

        private static void SaveToFile(int[,] students, int rows, int cols)
        {
            FileStream f = new FileStream("info.txt", FileMode.OpenOrCreate);
            StreamWriter writer = new StreamWriter(f, Encoding.Default);//Класс StreamWriter — поток для записи данных в файл.
            for (int i = 0; i < rows; i++)
            {
                int step = i;
                for (int j = 0; j < cols; j++)
                {
                    students[i, j] = step + 1;
                    step += rows;
                }

            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    writer.Write(students[i, j] + " ");
                }
                writer.WriteLine();
            }
            writer.Flush();
            f.Close();

        }

        private static void Matrix_form(int[,] students, int str, int slb)
        {

            int n = students.GetLength(0);
            int m = students.GetLength(1);
            Random gena = new Random();
            for (int str_num = 0; str < n; str++)
                for (int stlb = 0; stlb < m; stlb++)
                {
                    students[str, stlb] = gena.Next(20, 40);
                }

        }
    }
}
