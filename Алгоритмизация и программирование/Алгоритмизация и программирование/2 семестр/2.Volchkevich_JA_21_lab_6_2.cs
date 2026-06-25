using System;

namespace lab_6_num_2
{
    class Square
    {
        static public double side;// поля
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
        public static double Area()//площадь
        {
            return  side * side;
        }
        public Square(double side, double X, double Y, byte color)
        {
            this.Side = side;
            this.X_ = X;
            this.Y_ = Y;
            this.Color = color;
        }

        public static double Diagonal()
        {
            return side * Math.Sqrt(2);
        }

        public static double inscribed_circle_radius()
        {
            return side/2;
        }

        internal static double circumscribed_circle_radius()
        {
            return (side * Math.Sqrt(2)) / 2;
        }

       
    }
    class Program
    {
        
        
        static void Main(string[] args)
        {
            Square square1 = new Square(4, 4, 4, 240);
            
            Console.WriteLine($"Квадрат. Площадь: " + Square.Area());
            Square.Draw();
        }

        
    }
}