using System;//определить сколько учеников в пятой паралели 
using System.IO;// даны данные об 11 паралелях по 4 класса в каждой, следовательно размерность массива [11,4]
namespace ConsoleApp86
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] students;
            int str, slb = 0;
            Size(out str, out slb);
            students = new int[str, slb];
            Matrix_form(students, str, slb);
            Output(students);
            Summary(students);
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
            Saveness(students);
            OutputAfterSaveness(students);
            
        }

        private static void Size(out int str, out int slb)//  метод 1 
        {
            Console.WriteLine("Введите количество строк");
            str = Convert.ToInt32(Console.ReadLine());
            FileStream strnum = new FileStream("info.txt", FileMode.OpenOrCreate);
            Console.WriteLine("Введите количество столбцов");
            slb = Convert.ToInt32(Console.ReadLine());
            FileStream slbnum = new FileStream("info.txt", FileMode.OpenOrCreate);
        }

        private static void OutputAfterSaveness(int[,] students)
        {
            Console.WriteLine("Output array after reading file:");
            string read = File.ReadAllText("info.txt");
            Console.WriteLine(read); // вывод того, что было скопировано в файл
            Console.ReadKey(); // задержка экрана до нажатия любой клавиши
        }

        private static void Saveness(int[,] students)// метод 2
        {
            FileStream print = new FileStream("info.txt", FileMode.OpenOrCreate); // перезапись в файл            
            for (int str = 0; str < 11; str++)
            {
                for (int stlb = 0; stlb < 4; stlb++)
                {
                    print = new FileStream("info.txt", FileMode.Open);
                }
                Console.WriteLine();
            }
            print.Close();
        }

        private static void Summary(int[,] students)// метод 3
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

        private static void Matrix_form(int[,] students, int n, int m)
        {

            
            Random gena = new Random();
            for (int str = 0; str < n; str++)
                for (int stlb = 0; stlb < m; stlb++)
                {
                    students[str, stlb] = gena.Next(20, 40);
                }
            
            
            
        }
    }
}
