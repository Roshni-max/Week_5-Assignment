// BankAccount.cs
using System;

namespace BankApp
{
    // Represents a simple bank account with basic safety checks.
    // Encapsulation is used: fields are private and access is controlled by properties/methods.
    public class BankAccount
    {
        // private fields — only this class can touch them directly
        private string accountNumber;
        private double balance;

        // AccountNumber: public read-only property.
        // Value must be provided through constructor and cannot be changed afterwards.
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Balance: public getter, private setter so only class methods can modify it.
        // Enforces that balance cannot be set to 0 or negative.
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value <= 0)
                {
                    // If someone tries to set balance to 0 or negative, throw an exception.
                    // This ensures the invariant "balance must be > 0" is always true.
                    throw new ArgumentException("Balance must be greater than 0.");
                }
                balance = value;
            }
        }

        // Constructor requires an account number and an initial balance (> 0).
        public BankAccount(string acctNumber, double initialBalance)
        {
            if (string.IsNullOrWhiteSpace(acctNumber))
                throw new ArgumentException("Account number cannot be empty.");

            accountNumber = acctNumber;

            // Use the property so the validation in the setter is applied
            Balance = initialBalance;
        }

        // Deposit: add money to the account. Amount must be positive.
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit failed: amount must be greater than 0.");
                return;
            }

            // safe to add since Balance's setter only rejects <= 0 and current balance is > 0
            balance += amount;
            Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
        }

        // Withdraw: remove money from the account if enough balance.
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal failed: amount must be greater than 0.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Withdrawal failed: insufficient funds.");
                return;
            }

            // subtract the amount; result will still be > 0 or = 0.
            // Since the class policy forbids balance being 0 or negative, prevent withdrawals that make balance <= 0.
            if (balance - amount <= 0)
            {
                Console.WriteLine("Withdrawal failed: cannot reduce balance to 0 or below.");
                return;
            }

            balance -= amount;
            Console.WriteLine($"Withdrew {amount:C}. New balance: {balance:C}");
        }
    }
}
