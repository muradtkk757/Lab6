using Task_19_CalculateArea;
namespace Task_19_CalculateArea
{


    class Program
    {
        static void Main()
        {
            List<Shape> shapes = new List<Shape>
        {
            new Rectangle(4, 5),
            new Circle(3),
            new Triangle(6)
        };

            foreach (Shape shape in shapes)
            {
                shape.DisplayInfo();
            }
        }
    }
}