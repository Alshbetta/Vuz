using System;
using System.IO;
using System.Linq;
using System.Text;

namespace lab_3_num_1c
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длину массива");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] matrix = new int[n, n];
            int[,] matrix1 = new int[n, n];

            Matrix_form(ref matrix1, n);
            Output(matrix1, n);
            SaveToFile(matrix1, n);
            Matrix_form();
            string path = @"C:\Users\User\source\repos\ConsoleApp147\TextFile1.txt";
            string newfilename = string.Format("{0}_{1}_{2}_{3}_{4}", DateTime.Now.Day, DateTime.Now.Month, DateTime.Now.Year, DateTime.Now.Hour, DateTime.Now.Minute);
            SaveToFile(matrix1, n, path, newfilename);
            //Output(matrix);
        }
        private static void SaveToFile(int[,] array, int size, string path, string name)// сохранение матрицы в файл с названием 
        {
            FileStream f = new FileStream(path + $"{name}.txt", FileMode.OpenOrCreate);
            StreamWriter writer = new StreamWriter(f, Encoding.Default);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    writer.Write(array[i, j] + "\t");
                }
                writer.Write("\n");
            }
            writer.Close();
            Console.WriteLine("Сохранено в новый файл");
        }

        private static void SaveToFile(int[,] array, int size)// сохранение матрицы в файл
        {
            string path = @"C:\Users\User\source\repos\TextFile1.txt";
            FileStream f = new FileStream(path, FileMode.OpenOrCreate);
            StreamWriter textFile = new StreamWriter(f, Encoding.Default);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    textFile.Write(array[i, j] + "\t");
                }
                textFile.Write("\n");
            }
            textFile.Close();
            Console.WriteLine("Сохранено");
        }
        private static void Matrix_form()// считывание матрицы с файла 
        {
            string path = @"C:\Users\User\source\repos\TextFile1.txt";
            Console.WriteLine("Массив с файла");
            string[] readText = File.ReadAllLines(path);
            foreach (string s in readText)
            {
                Console.WriteLine(s);
            }

        }
        private static void Matrix_form(ref int[,] arr, int size)//метод который генерирует значения матрицы случайным образом
        {

            Random r = new Random();
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    arr[i, j] = r.Next(0, 100);
                }
            }

        }
        private static void Output(int[,] arr, int size)
        {
            for (int str = 0; str < size; str++)
            {
                for (int stlb = 0; stlb < size; stlb++)
                {
                    Console.Write("{0}\t", arr[str, stlb]);
                }
                Console.WriteLine();
            }
        }
    }
}
