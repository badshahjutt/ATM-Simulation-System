using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_Stimulation_System
{
    namespace ATM_Simulation_System
    {
        public interface IBankOperations
        {
            void Deposit(double amount);
            void Withdraw(double amount);
            void CheckBalance();
        }
    }
}
