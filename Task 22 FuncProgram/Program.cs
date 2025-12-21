class Program
{
    static void Main()
    {
        // Lambda ifadəsi ilə hasil hesablayan delegate
        Func<int, int, int> multiply = (x, y) => x * y;

        int a = 5;
        int b = 6;

        int result = multiply(a, b);

        Console.WriteLine($"Sum: {result}");
    }
}
