using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    public class Bankk
    {
        public string OwnerName { get; set; }
        public int AccountNumber { get; set; }
        public double Balance { get; private set; }

        public Bankk(string ow, int an, double b)
        {
            this.OwnerName = ow;
            this.AccountNumber = an;
            this.Balance = b;
        }

        public double Deposit(double amount)
        {
            if (Balance < 0)
            {
                Console.WriteLine("Amount must be greater than zero");
                return Balance;
            }
            return Balance += amount;
        }
        public double Withdraw(double amount)
        {
            if (Balance < 0)
            {
                Console.WriteLine("Amount must be greater than zero.");
                return Balance;
            }
            if (Balance < amount)
            {
                Console.WriteLine("Balnce is insufficient");
                return Balance;
            }
            return Balance -= amount;
        }
        public void ShowBalance()
        {
            if (Balance < 0)
            {
                Console.WriteLine("Amount must be greater than zero.");
            }
            if (Balance > 0)
            {
                Console.WriteLine($"[{OwnerName}] - Account {AccountNumber} : Balance = {Balance:C}");
            }
        }
    }
}
