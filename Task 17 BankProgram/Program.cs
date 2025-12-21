using Task_17_BankProgram;
class Program
{
    static void Main()
    {

        BankAccount account = new BankAccount();

        account.Deposit(600); //Balans
        account.Withdraw(200); //Cixan Pull

        Console.WriteLine(account.Balance);

    }
}