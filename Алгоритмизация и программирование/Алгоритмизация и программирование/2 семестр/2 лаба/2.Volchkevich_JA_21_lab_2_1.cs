using System;

namespace ConsoleApp106
{
    class Program
    {
        struct hokkey
        {
            public string sername;
            public byte age;
            public uint games;
            public uint pr_shayba;
        }
        static void Main(string[] args)
        {
        try  
            {
            hokkey st1 = new hokkey();
            Console.WriteLine("Введите фамилию хоккеиста");
            st1.sername = Console.ReadLine();
            Console.WriteLine("Введите его возраст");
            st1.age = Convert.ToByte(Console.ReadLine());
            Console.WriteLine("Введите количество игр");
            st1.games = Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine("Введите количество пропущенных шайб");
            st1.pr_shayba = Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine($"Количество пропущенных шайб: {st1.pr_shayba}\n Количество сыграных игр: {st1.games}\n Его возраст: {st1.age} \n Его фамилия: {st1.sername}");
            Console.WriteLine("Возможно вы ошиблись в его возрасте, введите возраст заново или повторите ввод если уверены");
            st1.age = Convert.ToByte(Console.ReadLine());
            Console.WriteLine($"Измененные данные\nКоличество пропущенных шайб: {st1.pr_shayba}\n Количество сыграных игр: {st1.games}\n Его возраст: {st1.age} \n Его фамилия: {st1.sername}");}
        catch (System.FormatException) { Console.WriteLine("Error"); }
            }
    }
}
