namespace Task_24_CalculatorPro
{
    class Calculator
    {
        public Func<double, double, double> Add = (a, b) => a + b;
        public Func<double, double, double> Subtract = (a, b) => a - b;
        public Func<double, double, double> Multiply = (a, b) => a * b;
        public Func<double, double, double> Divide = (a, b) => b != 0 ? a / b : double.NaN;

        public Action<double> PrintResult = result => Console.WriteLine($"Nəticə: {result}");

        public Predicate<double> IsPositive = number => number > 0;
    }

}
