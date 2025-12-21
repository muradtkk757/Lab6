using Task_19_CalculateArea;
namespace Task_19_CalculateArea
{
    abstract class Shape
    {
        public abstract double CalculateArea();
        public abstract double CalculatePerimeter();

        public void DisplayInfo()
        {
            Console.WriteLine(
                $"Area: {CalculateArea()}, Perimeter: {CalculatePerimeter()}"
            );
        }
    }

}