using System;
using System.IO;
namespace lab_3_num_1a
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 12; int m = 10;
            int[,] a = new int[n, m];
            Matrix(a, n, m);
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
            output(a, n, m);
            Saveness(a, n, m);

        }

          

        private static void Saveness(int[,] a, int str, int slb)// сохранение в виде матрицы
        {
            Console.WriteLine("Введите имя для файла");
            string name = Console.ReadLine();
            StreamWriter textFile = new StreamWriter(@"C:\Users\User\source\repos\еее.txt");
            string baseFolder = AppDomain.CurrentDomain.BaseDirectory;
            Path.Combine(Path.Combine(), name);            
            for (int i = 0; i < str; i++)
            {
                for (int j = 0; j < slb; j++)
                {
                    textFile.Write(a[i, j] + "\t");
                }
                textFile.Write("\n");
            }
            textFile.Close();
            Console.WriteLine("Cохранение выполнено");
            
        }

        private static void output(int[,] a, int str, int slb)//выводим матрицу
        {
            for (int i = 0; i < str; i++)
            {
                for (int j = 0; j < slb; j++)
                    Console.Write(String.Format("{0,3}\t", a[i, j]));
                Console.WriteLine();
            }
        }
        private static void Matrix(int[,] a, int str, int slb)//формируем матрицу
        {

            int element = 1;
            for (int i = 0; i < str; i++)
                for (int j = 0; j < slb; j++) { a[i, j] = element; element++; ; };

        }
    }
}
