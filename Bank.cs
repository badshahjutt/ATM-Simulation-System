using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_Simulation_System
{
    public class Bank
    {
        // Array to store accounts
        private Account[] accounts = new Account[5];

        private int accountCount = 0;

        // Add Account
        public void AddAccount(Account acc)
        {
            if (accountCount < accounts.Length)
            {
                accounts[accountCount] = acc;
                accountCount++;
            }
            else
            {
                Console.WriteLine("Bank account limit reached.");
            }
        }

        // Login Method
        public Account Login(int accNum, int pin)
        {
            for (int i = 0; i < accountCount; i++)
            {
                if (
                    accounts[i].accountNumber == accNum &&
                    accounts[i].Owner.ValidatePin(pin)
                )
                {
                    return accounts[i];
                }
            }

            return null;
        }
    }
}
