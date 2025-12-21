using System;
namespace Task_21_ActionProgram
{
    class Program
    {
        static void Main()
        {
            Action<string> printUpper = text =>
            {
                Console.WriteLine(text.ToUpper());
            };

            printUpper("The Best Game Skyrim");
        }
    }
}