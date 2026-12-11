using System;
using System.Collections.Generic;
using System.Text;

namespace ATM_Stimulation_System
{
    namespace ATM_Simulation_System
    {
        public class User
        {
            public string Name { get; private set; }

            private int pin;

            // Parameterized Constructor
            public User(string name, int pin)
            {
                Name = name;
                this.pin = pin;
            }

            // Validate PIN
            public bool ValidatePin(int enteredPin)
            {
                return pin == enteredPin;
            }

            // Update PIN
            public void UpdatePin(int newPin)
            {
                this.pin = newPin;
            }
        }
    }
}
