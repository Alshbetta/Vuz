using System;

namespace lab_6_num_2
{
    class Square
    {
        static 
            public double side;// поля
        public double X;// нижний левый угол
        public double Y;
        public byte color;
        public double Side
        {
            get { return side; }// свойства
            set { side = value; }
        }
        public double X_
        {
            get { return X; }
            set { X = value; }
        }
        public double Y_
        {
            get { return Y; }
            set { Y = value; }
        }
        public byte Color
        {
            get { return color; }
            set { color = value; }
        }
        public static double Area(double side)//площадь
        {
            return side * side;
        }
        public Square(double side, double X, double Y, byte color)
        { //конструктор 1 
            this.Side = side;
            this.X_ = X;
            this.Y_ = Y;
            this.Color = color;
        }
        public Square(Square square, byte color)
        { //конструктор 2 
            this.Side = square.Side;
            this.X_ = square.X_;
            this.Y_ = square.Y_;
            this.Color = color;
        }
        public static double Diagonal()
        {
            return side * Math.Sqrt(2);
        }

        public static double inscribed_circle_radius(double side)
        {
            return side / 2;
        }

        internal static double circumscribed_circle_radius(double side)
        {
            return (side * Math.Sqrt(2)) / 2;
        }
    }
    class Program
    {


        static void Main(string[] args)
        {
            Square square1 = new Square(4, 4, 4, 240);
            Square.inscribed_circle_radius(Square.side);
            Square.circumscribed_circle_radius(Square.side);
            Console.WriteLine($"Квадрат. Площадь: " + Square.Area(Square.side));
        }


    }
}