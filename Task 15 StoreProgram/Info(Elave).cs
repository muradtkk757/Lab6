namespace StoreProgram
    {
        public partial class Product
        {
            public void DisplayInfo()
            {
            Console.WriteLine("Info Stock");
                 Console.WriteLine(Name);
                Console.WriteLine(Price);
                Console.WriteLine(Stock);
                Console.WriteLine("=============");
        }
        }
    }