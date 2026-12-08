namespace OOPPrinciples
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;
            this.balance = openingBalance >= 0 ? openingBalance : throw new ArgumentException("Opening balance cannot be negative");
        }

        public string AccountNumber => accountNumber;

        public double Balance => balance;

         public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit successful.");
        }
        else
        {
            Console.WriteLine("Deposit amount must be positive.");
        }
        }
        public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
        }
        else
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful.");
        }
    }
        
    }
}
