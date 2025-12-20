#region T1 Nullable Types
//class Program
//{
//    static void Main()
//    {
//        int? number = null;


//        if (number.HasValue)
//        {
//            Console.WriteLine("Deyer mövcuddur");
//            Console.WriteLine("Deyer: " + number.Value);
//        }
//        else
//        {
//            Console.WriteLine("Deyer movcud deyil (null)");
//        }
//    }
//}
#endregion

#region T2 Nullable Types
//class Program
//{
//    static void Main()
//    {
//        int? a = null;
//        int? b = 5;

//        int result = Sum(a, b);
//        Console.WriteLine(result);
//    }

//    static int Sum(int? x, int? y)
//    {
//        return (x ?? 0) + (y ?? 0);
//    }
//}
#endregion

#region T3 Nullable Types
//Console.WriteLine("Imtahan Ballini Yaz");
//double? a = null;
//try
//{
//    a = double.Parse(Console.ReadLine());
//}
//catch
//{
//    Console.WriteLine("Imtahan Verilmeyib");
//}
//if (a == null)
//{
//    Console.WriteLine("Imtahan verilmeyib");
//}
//else if (a < 51)
//{
//    Console.WriteLine("Kesildi");
//}
//else if (a > 51 && a < 70)
//{
//    Console.WriteLine("Kafi");
//}
//else if (a > 71 && a < 90)
//{
//    Console.WriteLine("Yaxsi");
//}
//else if (a > 91 && a < 100)
//{
//    Console.WriteLine("Ela");
//}
#endregion

#region T4 Nullable Types
//internal class Customer
//{
//    public string Name { get; set; }
//    public int? Age { get; set; }

//    private static void Main(string[] args)
//    {
//        List<Customer> customers = new List<Customer>
//        {
//            new Customer { Name = "Alice", Age =  null},
//            new Customer { Name = "Bob", Age = 25 },
//            new Customer { Name = "Charlie", Age = 35 },
//            new Customer { Name = "Alssice", Age =  null},
//            new Customer { Name = "Diana", Age = 28 }

//        };

//        var knownAgeCustomers = customers.Where(c => c.Age.HasValue);
//        Console.WriteLine("Yasi melum olanlar");

//        foreach (var c in knownAgeCustomers)
//        {
//            Console.WriteLine($"{c.Name} - {c.Age}");
//        }

//        int nullAgeCount = customers.Count(c => c.Age == null);
//        Console.WriteLine($"Yaşı null olanların sayı: {nullAgeCount}");

//        double averageAge = customers
//            .Where(c => c.Age.HasValue)
//            .Average(c => c.Age.Value);

//        Console.WriteLine($"Orta yaş: {averageAge}");
//    }
//}
#endregion

#region T5 Exception Handling
//try
//{
//    int a = int.Parse(Console.ReadLine());
//    int b = int.Parse(Console.ReadLine());
//    int c = a / b;
//    Console.WriteLine(c);

//}
//catch
//{
//    throw new DivideByZeroException();

//}
#endregion

#region T6 Exception Handling
//try
//{
//    Console.WriteLine("Enter age:");
//    int a = int.Parse(Console.ReadLine());
//    Console.WriteLine(a);

//}
//catch
//{
//    throw new FormatException();

//}
//finally
//{
//    Console.WriteLine("Emelliyat basa catdi");
//}
#endregion

#region T7 Exception Handling
//internal class Program
//{
//    static void Main()
//    {
//        BankAccount account = new BankAccount("AZ99999", 500);

//        try
//        {
//            account.WithdrawMoney(700);
//        }
//        catch (InsufficientFundsException ex)
//        {
//            Console.WriteLine(ex.Message);
//            Console.WriteLine($"Requested amount: {ex.RequestedAmount}");
//            Console.WriteLine($"Current balance: {ex.CurrentBalance}");
//        }
//    }
//}

//public class BankAccount
//{
//    public string AccountNumber { get; set; }
//    public decimal Balance { get; private set; }

//    public BankAccount(string accountNumber, decimal balance)
//    {
//        AccountNumber = accountNumber;
//        Balance = balance;
//    }

//    public void WithdrawMoney(decimal amount)
//    {
//        if (amount > Balance)
//        {
//            throw new InsufficientFundsException(amount, Balance);
//        }

//        Balance -= amount;
//        Console.WriteLine($"WithdrawMoney - New balance: {Balance}");
//    }
//}

//public class InsufficientFundsException : Exception
//{
//    public decimal RequestedAmount { get; }
//    public decimal CurrentBalance { get; }

//    public InsufficientFundsException(decimal requested, decimal balance)
//        : base($"Requested amount: {requested}, Current balance: {balance}")
//    {
//        RequestedAmount = requested;
//        CurrentBalance = balance;
//    }
//}
#endregion

#region T8 Exception Handling yazmamisam
//evde yazacam


#endregion

#region T9 Interfaces
//namespace Lab6
//{
//    class Program
//    {
//        static void Main()
//        {
//            IShape circle = new Circle(5);
//            IShape rectangle = new Rectangle(4, 6);

//            Console.WriteLine("Circle area: " + circle.CalculateArea());
//            Console.WriteLine("Rectangle area: " + rectangle.CalculateArea());
//        }
//    }

//    public interface IShape
//    {
//        double CalculateArea();
//    }

//    public class Circle : IShape
//    {
//        public double Radius { get; set; }

//        public Circle(double radius)
//        {
//            Radius = radius;
//        }

//        public double CalculateArea()
//        {
//            return Math.PI * Radius * Radius;
//        }
//    }

//    public class Rectangle : IShape
//    {
//        public double Width { get; set; }
//        public double Height { get; set; }

//        public Rectangle(double width, double height)
//        {
//            Width = width;
//            Height = height;
//        }

//        public double CalculateArea()
//        {
//            return Width * Height;
//        }
//    }
//}
#endregion

#region T10 Interfaces
//namespace Lab6
//{
//    class Program
//    {
//        static void Main()
//        {
//            IVehicle car1 = new Car("Bmw F10", 2012);
//            IVehicle motor1 = new Motorcycle("Yamaha R1", 2020);

//            car1.Start();
//            motor1.Start();
//        }
//    }

//    public interface IVehicle
//    {
//        string Model { get; set; }
//        int Year { get; set; }
//        void Start();
//    }

//    class Car : IVehicle
//    {
//        public string Model { get; set; }
//        public int Year { get; set; }

//        public Car(string model, int year)
//        {
//            Model = model;
//            Year = year;
//        }

//        public void Start()
//        {
//            Console.WriteLine($"Car {Model} ({Year}) engine started.");
//        }
//    }

//    class Motorcycle : IVehicle
//    {
//        public string Model { get; set; }
//        public int Year { get; set; }

//        public Motorcycle(string model, int year)
//        {
//            Model = model;
//            Year = year;
//        }

//        public void Start()
//        {
//            Console.WriteLine($"Motorcycle {Model} ({Year}) engine started.");
//        }
//    }
//}
#endregion

#region T11 Interfaces
//class Program
//{
//    static void Main()
//    {
//        List<Student> students = new List<Student>();

//        students.Add(new Student("Murat", "Aliyev", 85));
//        students.Add(new Student("Elvin", "Memmedov", 92));
//        students.Add(new Student("Aysel", "Quliyeva", 78));
//        students.Add(new Student("Kamran", "Hesenov", 90));
//        students.Add(new Student("Emhed", "Hesenov", 90));
//        students.Add(new Student("Kamil", "Bayramov", 90));
//        students.Sort();

//        foreach (var s in students)
//        {
//            Console.WriteLine($"{s.Name} {s.Surname} - Bal: {s.Point}");
//        }
//    }
//}

//class Student : IComparable<Student>
//{
//    public int Point { get; set; }
//    public string Name { get; set; }
//    public string Surname { get; set; }

//    public Student(string name, string surname, int point)
//    {
//        Name = name;
//        Surname = surname;
//        Point = point;
//    }

//    public int CompareTo(Student other)
//    {
//        return this.Point.CompareTo(other.Point);
//    }
//}
#endregion

#region T12 Interfaces yazmamisam
//yazacam
#endregion