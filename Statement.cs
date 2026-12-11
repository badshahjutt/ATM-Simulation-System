using ATM_Stimulation_System.ATM_Simulation_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_Simulation_System
{
    public class Statement : Account
    {
        private double interestRate = 0.05;

        // Constructor
        public Statement(
            int number,
            User owner,
            double initialDeposit
        ) : base(number, owner, initialDeposit)
        {
        }

        // Polymorphism: Method Overriding
        public override void DisplayAccountInfo()
        {
            Console.WriteLine("---- Account Statement ----");

            base.DisplayAccountInfo();

            Console.WriteLine(
                "Annual Interest Rate: "
                + interestRate * 100 + "%"
            );
        }
    }
}
