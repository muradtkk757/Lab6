namespace CalculatorApp
{ 
        public partial class Calculator
        {
            public double Multiply(double a, double b)
            {
                return a * b;
            }

            public double Divide(double a, double b)
            {
                if (b == 0)
                {
                    System.Console.WriteLine("Error: Division by zero!");
                    return 0;
                }
                return a / b;
            }
        }
}