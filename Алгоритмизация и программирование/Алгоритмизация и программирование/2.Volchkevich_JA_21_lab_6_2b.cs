using System;

namespace lab_6_num_2
{
    class Square
    {
        static int kol_vo;
        public double side;
        public double X;
        public double Y;
        public byte color;
        public double Side
        {
            get { return side; }
            set { side = value; }
        }
        public double Kol_vo
        {
            get { return kol_vo; }
            set { kol_vo += 1; }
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
        public static double Area(double Side)
        {
            return Side * Side;
        }
        public Square(double side, double X, double Y, byte color)
        { 
            this.Side = side;
            this.X_ = X;
            this.Y_ = Y;
            this.Color = color;
        }
        public Square(Square square, byte color)
        { 
            this.Side = square.Side;
            this.X_ = square.X_;
            this.Y_ = square.Y_;
            this.Color = color;
        }
        public static double Diagonal(double Side)
        {
            return Side * Math.Sqrt(2);
        }

        public static double inscribed_circle_radius(double Side)
        {
            return Side / 2;
        }

        internal static double circumscribed_circle_radius(double Side)
        {
            return (Side * Math.Sqrt(2)) / 2;
        }
    }
    class Program
    {

        static void Main(string[] args)
        {
            Square square1 = new Square(4, 4, 4, 240);           
            Console.WriteLine(Square.Area(square1.Side));
            Console.WriteLine(Square.Diagonal(square1.Side));
            Console.WriteLine(Square.inscribed_circle_radius(square1.Side));
            Console.WriteLine(Square.circumscribed_circle_radius(square1.Side));

        }

    }
}
