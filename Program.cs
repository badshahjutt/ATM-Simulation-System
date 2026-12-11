using ATM_Stimulation_System.ATM_Simulation_System;
using System;

namespace ATM_Simulation_System
{
    class Program
    {
        static void Main(string[] args)
        {
            Bank mybank = new Bank();

            User u1 = new User("Abdul Wahid", 1234);

            mybank.AddAccount(
                new Statement(101, u1, 5000)
            );

            // Main ATM Loop
            while (true)
            {
                Console.Clear();

                Console.WriteLine("--- Welcome to ATM ---");

                Console.Write("Enter Account Number: ");
                int accNum = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter PIN: ");
                int pin = Convert.ToInt32(Console.ReadLine());

                // Login Validation
                Account activeAccount = mybank.Login(accNum, pin);

                if (activeAccount != null)
                {
                    bool userSession = true;

                    while (userSession)
                    {
                        Console.WriteLine("\n1. Check Balance");
                        Console.WriteLine("2. Deposit");
                        Console.WriteLine("3. Withdraw");
                        Console.WriteLine("4. View Statement");
                        Console.WriteLine("5. Change PIN");
                        Console.WriteLine("6. Logout");

                        Console.Write("Select an option: ");

                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":

                                activeAccount.CheckBalance();

                                break;

                            case "2":

                                Console.Write("Enter Deposit Amount: ");

                                double depAmount =
                                    Convert.ToDouble(Console.ReadLine());

                                activeAccount.Deposit(depAmount);

                                break;

                            case "3":

                                Console.Write("Enter Withdrawal Amount: ");

                                double withAmount =
                                    Convert.ToDouble(Console.ReadLine());

                                activeAccount.Withdraw(withAmount);

                                break;

                            case "4":

                                activeAccount.DisplayAccountInfo();

                                break;

                            case "5":

                                Console.Write("Enter Current PIN: ");

                                int currentPin =
                                    Convert.ToInt32(Console.ReadLine());

                                if (activeAccount.Owner.ValidatePin(currentPin))
                                {
                                    Console.Write("Enter New 4-Digit PIN: ");

                                    int newPin =
                                        Convert.ToInt32(Console.ReadLine());

                                    if (newPin >= 1000 && newPin <= 9999)
                                    {
                                        activeAccount.Owner.UpdatePin(newPin);

                                        Console.WriteLine(
                                            "PIN successfully changed."
                                        );
                                    }
                                    else
                                    {
                                        Console.WriteLine(
                                            "PIN must contain exactly 4 digits."
                                        );
                                    }
                                }
                                else
                                {
                                    Console.WriteLine(
                                        "Incorrect current PIN. Access denied."
                                    );
                                }

                                break;

                            case "6":

                                userSession = false;

                                Console.WriteLine(
                                    "Logged out successfully."
                                );

                                break;

                            default:

                                Console.WriteLine("Invalid choice.");

                                break;
                        }

                        if (userSession)
                        {
                            Console.WriteLine(
                                "\nPress any key to continue..."
                            );

                            Console.ReadKey();
                        }
                    }
                }
                else
                {
                    Console.WriteLine(
                        "Invalid PIN OR Account Number."
                    );
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }
}