using System;

namespace lab_6_num_2
{
    class Square
    {
        static int kol_vo;
        private double side;
        private double x;
        private double y;
        private string color;
        private double Side
        {
            get { return side; }
            set { side = value; }
        }
        internal double Kol_vo
        {
            get { return kol_vo; }
        }

        internal double X
        {
            get { return x; }
            set { x = value; }
        }
        internal double Y
        {
            get { return y; }
            set { y = value; }
        }
        internal string Color
        {
            get { return color; }
            set
            {
                if (value == "blue" || value == "red" || value == "cyan" || value == "orange" || value == "pink" || value == "yellow" || value == "lime" || value == "greeen")
                    color = value;
                else
                    throw new Exception("нет такого цвета");
            }
        }
        internal static double Area(double Side)
        {
            return Side * Side;
        }
        internal double NotStaticArea(Square square)
        {
            return Side * Side;
        }
        internal Square(double side, double X, double Y, string color)
        {
            this.Side = side;
            this.X = x;
            this.Y = y;
            this.Color = color;
        }
        internal Square(Square square, string color)
        {
            this.Side = square.Side;
            this.X = square.X;
            this.Y = square.Y;
            this.Color = color;
        }
        internal static double Diagonal(double Side)
        {
            return Side * Math.Sqrt(2);
        }
        internal double NotStaticDiagonal(Square square)
        {
            return Side * Math.Sqrt(2);
        }


        internal double inscribed_circle_radius(Square square)
        {
            return Side / 2;
        }

        internal double circumscribed_circle_radius(Square square)
        {
            return (Side * Math.Sqrt(2)) / 2;
        }
        static public void Output(Square square)
        {
            Console.WriteLine($"Квадрат: \nСторона:{square.Side}\nКоординаты (: {square.X}, {square.Y}0 \nЦвет: {square.Color}");
        }

    }
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Сhoose color: blue, red, cyan, orang, pink, yellow, lime, greeen");
            string c = Console.ReadLine();
            Square square1 = new Square(4, 4, 4, c);
            Square.Output(square1);
        }
    }
}
