class Program
{
    static void Main()
    {
       
        List<int> numbers = new List<int>();
        for (int i = 1; i <= 20; i++)
        {
            numbers.Add(i);
        }

        //Cut ededleri secmek
        Predicate<int> isEven = x => x % 2 == 0;

        List<int> evenNumbers = numbers.FindAll(isEven);

        // Tək 
        List<int> oddNumbers = numbers.FindAll(x => x % 2 != 0);


        Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));
        Console.WriteLine("Odd numbers: " + string.Join(", ", oddNumbers));
    }
}
