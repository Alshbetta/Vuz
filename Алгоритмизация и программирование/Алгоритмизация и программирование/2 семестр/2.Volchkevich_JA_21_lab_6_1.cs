using System;

namespace lab_6_num_1
{
    class Program
    {
        class Student
        {
            private string name;// поля
            private DateTime birthdate;
            private string middlename;
            private string lastname;
            private static int number;
            private int numberofzach;

            public string Name
            {
                get { return name; }// свойства
                set
                {
                    if (value.Length < 3)
                        throw new Exception("Имя не может быть кроче пяти символов");
                    else name = value;
                }
            }
            public DateTime BirthDate
            {
                get { return birthdate; }
                set { birthdate = value; }
            }
            public string MiddleName
            {
                get { return middlename; }// свойства
                set
                {
                    if (value.Length < 5)
                        throw new Exception("Фамилия не может быть кроче пяти символов");
                    else middlename = value;
                }
            }
            public string LastName
            {
                get { return lastname; }// свойства
                set
                {
                    if (value.Length < 5)
                        throw new Exception("Отчество не может быть кроче пяти символов");
                    else lastname = value;
                }
            }
            public int Number
            {
                get { return number; }
                set { number = value; }
            }
            public int NumberOfZach
            {
                get { return numberofzach; }
                set { numberofzach = value; }
            }
            public static int CalculateAge(DateTime birthDate)//метод подсчета возраста 
            {
                DateTime now = DateTime.Now;
                int age = now.Year - birthDate.Year;
                if (birthDate.AddYears(age) > now)
                {
                    age--;
                }
                return age;
            }
            public int Age(DateTime birthDate)
            {
                DateTime now = DateTime.Now;
                int age = now.Year - birthDate.Year;
                if (birthDate.AddYears(age) > now)
                {
                    age--;
                }
                return age;
            }

            public Student(string name, string middlename, string lastname, DateTime birthdate, int number)
            {// конструткор 
                this.Name = name;
                this.MiddleName = middlename;
                this.LastName = lastname;
                this.BirthDate = birthdate;
                this.Number = number;
            }
            public Student(Student student, int number)
            {// конструткор 
                this.Name = student.name;
                this.MiddleName = middlename;
                this.LastName = lastname;
                this.BirthDate = student.birthdate;
                this.Number = number;
            }

            static public void Output(Student student)
            {
                Console.WriteLine($"Студент: \nИмя:{student.Name}\nДата рождения: {student.BirthDate}\nФамилия: {student.MiddleName} \nОтчество: {student.LastName}\nНомер зачетки: {student.NumberOfZach}");
            }
            public static int Find_Number(int number)//студент с номером 12345 был первым на потоке, отняв от номера 12344 мы получим порядкой номер студента
            {
                return number - 12344;
            }
            public int NumberofZach(int number)//номер зачетки
            {

                return DateTime.Now.Year - number;

            }


        }
        static void Main(string[] args)
        {
            Student student1 = new Student("Арина", "Юзвович", "Васильевна", DateTime.Parse("2003.07.31"), 12345);
            Student student2 = new Student("Анна", "Мозоль", "Александровна", DateTime.Parse("2004.07.31"), 12346);
            Student.Output(student1);
            Student.Output(student2);
        }


    }
}