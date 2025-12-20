namespace Company
{
        public partial class Employee
        {
            public void DisplayInfo()
            {
                Console.WriteLine($"First Name: {FirstName}");
                Console.WriteLine($"Last Name: {LastName}");
                Console.WriteLine($"Salary: {Salary}");
            }

            public void IncreaseSalary(double amount)
            {
                Salary += amount;
            }
        }
}
