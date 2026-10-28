namespace BankApi.Models
{
    public class BankAccount
    {

        public int Id { get; private set; }

        public string Owner { get; private set; } = string.Empty;

        public decimal Balance { get; private set; }
       
        private BankAccount()
        {
           
        }
       

        public BankAccount(string owner, decimal balance)
        {
            if (string.IsNullOrWhiteSpace(owner))
                throw new ArgumentException("Owner cannot be empty.", nameof(owner));

            if (balance < 0)
                throw new ArgumentOutOfRangeException(nameof(balance));

            Owner = owner;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    "Deposit amount must be positive.");
            }

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    "Withdrawal amount must be positive.");
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException(
                    "Insufficient funds.");
            }

            Balance -= amount;
        }

    }
}
