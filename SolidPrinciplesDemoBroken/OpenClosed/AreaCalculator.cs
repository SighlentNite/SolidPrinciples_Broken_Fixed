namespace SolidPrinciplesDemoBroken.OpenClosed
{
    class AreaCalculator
    {
        public double CalculateArea(object shape)
        {
            if (shape is Circle)
            {
                var circle = (Circle)shape;
                return Math.PI * circle.Radius * circle.Radius;
            }
            else if (shape is Square)
            {
                var square = (Square)shape;
                return square.Side * square.Side;
            }

            return 0;
        }
    }

    class Circle
    {
        public double Radius { get; set; }
    }

    class Square
    {
        public double Side { get; set; }
    }
}