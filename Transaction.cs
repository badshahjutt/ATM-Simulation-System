using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace ATM_Simulation_System
{
    public class Transaction
    {
        public string Type { get; private set; }
        public double Amount { get; private set; }
        public DateTime Timestamp { get; private set; }

        // Parameterized Constructor
        public Transaction(string type, double amount)
        {
            Type = type;
            Amount = amount;
            Timestamp = DateTime.Now;
        }

        // Show Transaction
        public void ShowTransaction()
        {
            Console.WriteLine(
                $"{Timestamp} : {Type} - {Amount} PKR"
            );
        }
    }
}
