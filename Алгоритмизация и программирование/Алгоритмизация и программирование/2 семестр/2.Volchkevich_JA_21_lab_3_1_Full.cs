using System;
using System.IO;
using System.Text;
namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 12; int m = 10;
            int[,] a = new int[n, m];
            Matrix(a);
            {/*A = new int[n, m];
            for (int str = 0; str < 12; str++)
                for (int stlb = 0; stlb < 10; stlb++) { A[str, stlb] = element; element++; ; };*/
            }
            {/*for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 10; j++)
                    Console.Write(String.Format("{0,3}\t", a[i, j]));
                Console.WriteLine();
            }*/
            }
            output(a);
            int[,] array = new int[12, 10];
            int k = 120;            
            Console.WriteLine("Введите имя файла, в который хотите сохранить матрицу: ");
            string name = Console.ReadLine();
            saveToFile(array, name);
        }

        private static void output(int[,] a)
        {
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 10; j++)
                    Console.Write(String.Format("{0,3}\t", a[i, j]));
                Console.WriteLine();
            }
        }
        private static void Matrix(int[,] a)
        {
            int element = 1;
            for (int str = 0; str < 12; str++)
                for (int stlb = 0; stlb < 10; stlb++) { a[str, stlb] = element; element++; ; };
        }
        private static void saveToFile(int[,] array, string name)
        {
            FileStream arr = new FileStream(name, FileMode.OpenOrCreate);
            StreamWriter writer = new StreamWriter(arr, Encoding.Default);
            writer.WriteLine(array);
            writer.Flush();
            arr.Close();
            Console.WriteLine("Ваша матрица сохранена!");

        }
    }
}
