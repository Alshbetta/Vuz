using System;
using System.IO;
using System.Text;
namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            File.Create("D:\\input.txt");
            
            int n =  4;
            int[,] array2 = new int[n, n];
            MatrixForm(array2, n);
            {/*Random rnd = new Random();
            for (int str = 0; str < n; str++)
            {
                for (int stlb = 0; stlb < n; stlb++)
                {
                    array2[str, stlb] = rnd.Next(100);
                    Console.Write("{0}\t", array2[str, stlb]);
                }
                Console.WriteLine();
            }*/
            }
            
            
            
            string read = File.ReadAllText("input.txt"); // Метод считывания с файла
            Console.WriteLine(read); // вывод того, что было скопировано в файл
            {/*Console.WriteLine("Одномерный массив: ");
            int[] array1 = new int[n - 1];
            int count = 0;
            for (int str = 0; str < n; str++)
            {
                for (int stlb = str + 1; stlb < n; stlb++)
                {
                    array1[count] = array2[str, stlb];
                    Console.Write("{0}\t", array1[count]);
                }

            }*/
            }
            Result(array2, n);
        }
        private static int Result(int[,] array2, int size )
        {
            DateTime name = DateTime.Now;
            File.Create("D:\\ " + name);
            int[] array1 = new int[size - 1];
            int count = 0;
            for (int str = 0; str < size; str++)
            {
                for (int stlb = str + 1; stlb < size; stlb++)
                {
                    StreamWriter print2 = new StreamWriter("" + name, true); 
                    array1[count] = array2[str, stlb];
                    
                }
                return array1[6];
            }
        }

        private static void SaveToFile(int[,] array2, int size)
        {
            FileStream f = new FileStream("input.txt", FileMode.OpenOrCreate);
            StreamWriter writer = new StreamWriter(f, Encoding.Default);//Класс StreamWriter — поток для записи данных в файл.
            for (int i = 0; i < size; i++)
            {
                int step = i;
                for (int j = 0; j < size; j++)
                {
                    array2[i, j] = step + 1;
                    step += size;
                }

            }

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    writer.Write(array2[i, j] + " ");
                }
                writer.WriteLine();
            }
            writer.Flush();
            f.Close();
            Console.WriteLine("Successfully saved!");
        }

        private static void MatrixForm(int[,] array2, int n)//1
        {
            Random rnd = new Random();
            for (int str = 0; str < n; str++)
            {
                for (int stlb = 0; stlb < n; stlb++)
                {
                    array2[str, stlb] = rnd.Next(100);
                    Console.Write("{0}\t", array2[str, stlb]);
                }
                Console.WriteLine();
            }
        }
    }
}
