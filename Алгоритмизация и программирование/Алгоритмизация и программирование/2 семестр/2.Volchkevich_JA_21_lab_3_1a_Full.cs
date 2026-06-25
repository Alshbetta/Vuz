using System;
using System.Threading.Tasks;

namespace ConsoleApp86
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

          private static void Saveness(int[,] a, int str, int slb)//работающее сохранение в видк матрицы
          {
            System.IO.StreamWriter textFile = new System.IO.StreamWriter(@"C:\Users\User\AppData\Local\Temp\~vs8128.txt");
            for (int i = 0; i < str; i++) { 
                for (int j = 0; j < slb; j++)
            {               
                textFile.Write(a[i, j]+"\t");
            }
            textFile.Write("\n");
            }
            textFile.Close();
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
