namespace Company
{
    class Program
    {
        static void Main()
        {
            Employee employee = new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Salary = 1000
            };

            employee.DisplayInfo();

            employee.IncreaseSalary(250);

            Console.WriteLine("\nAfter salary increase:");
            employee.DisplayInfo();
        }
    }
}