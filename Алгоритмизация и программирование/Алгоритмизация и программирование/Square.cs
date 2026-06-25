using System;

namespace lab_6_num_2
{
    class Square : Shape, IDiagonal
    {
        static int kol_vo;
        internal string color;   
        
        public double Side
        {
            get { return side; }
            set { side = value; }
        }
        public static double Kol_vo
        {
            get { return kol_vo; }
        }
        

        public double X
        {
            get { return x; }
            set { x = value; }
        }
        public double Y
        {
            get { return y; }
            set { y = value; }
        }
        public string Color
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

        public double Diagonale()
        {
            {
                return Side * Math.Sqrt(2);
            }
        }
        public override double Area()
        {
            {
                return Side * Side;
            }
        }
        public override double Perimetr()
        {
            return Side*4;

        }
        public Square(double Side, double X, double Y, string Color)
        {
            this.Side = side;
            this.X = x;
            this.Y  = y;
            this.Color = color;
            
        }
        public Square(Square square, string Color)
        {
            this.Side = square.Side;
            this.X = square.X;
            this.Y = square.Y;
            this.Color = color;
        }
        

        public double inscribed_circle_radius(double Side)
        {
            return Side / 2;
        }

        internal double circumscribed_circle_radius(double Side)
        {
            return (Side * Math.Sqrt(2)) / 2;
        }

        public double ToString()
        {
            {
               
            }
        }
    }
    
}
