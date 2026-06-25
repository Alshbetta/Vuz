using System;
using System.Collections;
using System.IO;
using System.Text;

namespace ConsoleApp125
{
    class Program
    {

        static void Main(string[] args)
        {
            int[] array = new int[20];
            Console.WriteLine("Введите имя файла");
            string fileName = Console.ReadLine();
            ArrayList list = new ArrayList();
            Arrayforming(array);
            FileAdding(fileName, array);
            LocalMin(array, list);
            Print(list);
        }

        private static void Print(ArrayList nums)
        {
            foreach (object i in nums)
            {
                Console.WriteLine(i);
            }
            throw new NotImplementedException();
        }

        private static ArrayList LocalMin(int[] nums, ArrayList collection)
        {

            for (int x = 0; x < nums.Length; x++)
            {
                if ((nums[x] < nums[x - 1]) && (nums[x] < nums[x + 1]))
                { collection.Add(nums[x]); }
            }
            return collection;
            throw new NotImplementedException();
        }
        private static int[] Arrayforming(int[] randNums)
        {

            Random rand = new Random();
            for (int x = 0; x < randNums.Length; x++)
            {
                randNums[x] = rand.Next(20);
            }
            return randNums;
            throw new NotImplementedException();
        }
        private static void FileAdding(string name, int[] nums)
        {
            foreach (int num in nums)
            {
                WriteToFile(num, name);
            }
        }
        private static void WriteToFile(int num, string name)
        {//пример 3.2
            FileStream f = new FileStream(name, FileMode.OpenOrCreate);
            StreamWriter writer = new StreamWriter(f, Encoding.Default);
            writer.WriteLine(num);
            writer.Flush();
            f.Close();
            throw new NotImplementedException();
        }

    }
}
