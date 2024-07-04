namespace SolidPrinciplesDemoFixed.OpenClosed
{
    abstract class Shape
    {
        public abstract double CalculateArea();
    }

    class Circle : Shape
    {
        public double Radius { get; set; }
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    class Square : Shape
    {
        public double Side { get; set; }
        public override double CalculateArea()
        {
            return Side * Side;
        }
    }
}