using BankAccount;
internal class Program
{
    private static void Main(string[] args)
    {
        Bankk Saderat = new Bankk("Jack", 1234, 12000.5000D);
        Bankk Refah = new Bankk("Jim", 8598, 18000000D);
        Bankk Sepah = new Bankk("Alis", 1454, 17700000D);

        Saderat.Deposit(11220000);
        Saderat.ShowBalance();
        Console.WriteLine();
        Saderat.ShowBalance();
        Console.WriteLine();
        Refah.ShowBalance();
        Console.WriteLine();
        Sepah.ShowBalance();
        Console.WriteLine();

        Saderat.Withdraw(12000000);
        Saderat.ShowBalance();
        Console.WriteLine();
        Sepah.Deposit(10000000);
        Sepah.ShowBalance();
        Console.WriteLine();
        Refah.Withdraw(10000000);
        Refah.ShowBalance();
        Console.WriteLine();
        Saderat.Withdraw(12000000);
        Saderat.ShowBalance();
    }
}