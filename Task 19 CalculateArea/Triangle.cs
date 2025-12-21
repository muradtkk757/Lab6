using Task_19_CalculateArea;
namespace Task_19_CalculateArea
{
    class Triangle : Shape
    {
        public double Side { get; set; }

        public Triangle(double side)
        {
            Side = side;
        }

        public override double CalculateArea()
        {
            return (Math.Sqrt(3) / 4) * Side * Side;
        }

        public override double CalculatePerimeter()
        {
            return 3 * Side;
        }
    }

}
