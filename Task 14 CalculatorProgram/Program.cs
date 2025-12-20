namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator myCalc = new Calculator();

            Console.WriteLine("Testing Partial Class Calculator");

     
            Console.WriteLine($"Addition (20 + 10): {myCalc.Add(20, 10)}");
            Console.WriteLine($"Subtraction (20 - 10): {myCalc.Subtract(20, 10)}");

            Console.WriteLine($"Multiplication (20 * 10): {myCalc.Multiply(20, 10)}");
            Console.WriteLine($"Division (20 / 10): {myCalc.Divide(20, 10)}");

            Console.WriteLine("exit");
            Console.ReadKey();
        }
    }
}