
namespace StoreProgram
    {
        class Program
        {
            static void Main()
            {
                Product p = new Product();

                p.Name = "Laptop HP";
                p.Price = 1000;
                p.Stock = 2;

                p.DisplayInfo();  ////elave ekledim mence ekrana cixmaaqi daha maraqlidi

                Console.WriteLine(p.TotalValue());

                p.ApplyDiscount(10);

                Console.WriteLine(p.ValidatePrice());
                Console.WriteLine(p.ValidateQuantity());
            }
        }
    }
