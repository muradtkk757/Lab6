using System;

namespace Task_24_CalculatorPro
{
    class Program
    {
        static void Main()
        {
            Calculator calc = new Calculator();

            while (true)
            {
                Console.WriteLine("--Calculator Menu -- ||  --Kalkulyator Menyusu --");
                Console.WriteLine("1. Addition          ||    Toplama");
                Console.WriteLine("2. Subtraction       ||    Çixma");
                Console.WriteLine("3. Multiplication    ||    Vurma");
                Console.WriteLine("4. Division          ||    Bölme");
                Console.WriteLine("5. Check if number is positive || Müsbet olub olmadığını yoxla");
                Console.WriteLine("6. Exit              ||    Çixiş");
                Console.Write("Your choice:");
                string choice = Console.ReadLine();

                if (choice == "6") break;

                if (choice == "5")
                {
                    Console.Write("Enter a number: ");
                    double number = Convert.ToDouble(Console.ReadLine());
                    bool positive = calc.IsPositive(number);
                    Console.WriteLine(positive ? "The number is positive" : "The number is not positive");
                    continue;
                }


                Console.Write("First number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                double result = 0;

                switch (choice)
                {
                    case "1":
                        result = calc.Add(num1, num2);
                        break;
                    case "2":
                        result = calc.Subtract(num1, num2);
                        break;
                    case "3":
                        result = calc.Multiply(num1, num2);
                        break;
                    case "4":
                        result = calc.Divide(num1, num2);
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        continue;
                }

                calc.PrintResult(result);
            }
        }
    }
}
