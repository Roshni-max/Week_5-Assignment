// Program.cs
using System;
using BankApp;

class Program
{
    static void Main()
    {
        // Create a new bank account with an account number and initial balance.
        // Note: initial balance must be greater than 0 — otherwise constructor throws.
        BankAccount acc = new BankAccount("ACC-2025-001", 500.00);

        // Display the account number (read-only) and the starting balance.
        Console.WriteLine("Account number: " + acc.AccountNumber);
        Console.WriteLine("Starting balance: " + acc.Balance.ToString("C"));
        Console.WriteLine();

        // Try depositing money
        acc.Deposit(150.00);   // valid deposit
        acc.Deposit(-20.00);   // invalid deposit — will be rejected (example)

        Console.WriteLine();

        // Try withdrawing money
        acc.Withdraw(100.00);  // valid withdrawal
        acc.Withdraw(600.00);  // invalid: insufficient funds
        acc.Withdraw(550.00);  // invalid: would reduce balance to <= 0

        Console.WriteLine();

        // Final balance after operations
        Console.WriteLine("Final balance: " + acc.Balance.ToString("C"));

        // Keep console open (handy when running from Visual Studio)
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
