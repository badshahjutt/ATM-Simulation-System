using ATM_Stimulation_System.ATM_Simulation_System;
using System;
using System.Collections.Generic;
using System.Text;
namespace ATM_Simulation_System
{
    public class Account : IBankOperations
    {
        private double balance;

        public double withdrawalLimit = 50000;

        public User Owner { get; private set; }

        public int accountNumber { get; private set; }

        // Array Implementation
        private Transaction[] history = new Transaction[10];

        private int transactionCount = 0;

        // Record Transactions
        private void RecordTransaction(string type, double amount)
        {
            if (transactionCount < history.Length)
            {
                history[transactionCount] =
                    new Transaction(type, amount);

                transactionCount++;
            }
        }

        // Constructor
        public Account(int number, User owner, double initialDeposit)
        {
            accountNumber = number;
            Owner = owner;
            balance = initialDeposit;
        }

        // Deposit Method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;

                RecordTransaction("Deposit", amount);

                Console.WriteLine(
                    "Amount Deposited Successfully! Your new balance is "
                    + balance + " PKR"
                );
            }
            else
            {
                Console.WriteLine("Invalid Deposit Amount!");
            }
        }

        // Withdraw Method
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid withdrawal amount.");
            }
            else if (amount > withdrawalLimit)
            {
                Console.WriteLine(
                    "Withdrawal Failed: Limit per transaction is "
                    + withdrawalLimit + " PKR."
                );
            }
            else if (amount > balance)
            {
                Console.WriteLine(
                    "Withdraw Failed: Insufficient balance."
                );
            }
            else
            {
                balance -= amount;

                RecordTransaction("Withdraw", amount);

                Console.WriteLine(
                    "Withdraw Successful! Your new balance is "
                    + balance + " PKR"
                );
            }
        }

        // Check Balance
        public void CheckBalance()
        {
            Console.WriteLine("Balance: " + balance + " PKR");
        }

        // Display Account Information
        public virtual void DisplayAccountInfo()
        {
            Console.WriteLine(
                "Account: " + accountNumber +
                " | Holder: " + Owner.Name
            );

            for (int i = 0; i < transactionCount; i++)
            {
                history[i].ShowTransaction();
            }
        }
    }
}
