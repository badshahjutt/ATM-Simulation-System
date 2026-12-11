ATM Simulation System

Project Overview

The ATM Simulation System is a console-based application developed in C# using Object-Oriented Programming (OOP) concepts.

The purpose of this project is to simulate the basic operations of an ATM machine, allowing users to access their accounts securely using an account number and PIN.

Users can check their balance, deposit money, withdraw money, view their account statement, and change their PIN.

Group Members

1. Muhammad Awais
2. Abdul Wahid
3. Raheel Najam

Submitted To

Sir Shahzaib

Technologies Used

- Programming Language: C#
- Framework: .NET
- Application Type: Console Application
- IDE: Visual Studio

Project Features

- User Login with Account Number and PIN
- PIN Validation
- Check Account Balance
- Deposit Money
- Withdraw Money
- Withdrawal Limit of 50,000 PKR per transaction
- View Account Statement
- Transaction History
- Change PIN
- Logout

Object-Oriented Programming Concepts

This project uses the following OOP concepts:

1. Encapsulation

Private data members and public methods are used to protect account information and user PINs.

2. Inheritance

The Statement class inherits from the Account class.

3. Polymorphism

The DisplayAccountInfo() method is overridden in the Statement class.

4. Abstraction

The IBankOperations interface defines the basic banking operations.

5. Constructors

Parameterized constructors are used to initialize users, accounts, and transactions.

Data Structures Used

Arrays

Arrays are used to store:

- Bank accounts
- Transaction history

The account array can store up to 5 accounts, while each account can store up to 10 transactions.

Project Structure

ATM-Stimulation-System/
│
├── IBankOperations.cs
├── User.cs
├── Transaction.cs
├── Account.cs
├── Statement.cs
├── Bank.cs
├── Program.cs
│
├── PROJECT REPORT.pdf
└── README.md

Default Login Details

Field| Value
Account Number| 101
PIN| 1234
Initial Balance| 5000 PKR
Withdrawal Limit| 50000 PKR

How to Run the Project

1. Install Visual Studio.
2. Create or open a C# Console Application.
3. Add all the project source files.
4. Copy the provided code into the respective files.
5. Build the project.
6. Run the application using Ctrl + F5.
7. Enter the default account number and PIN.

Sample ATM Menu

--- Welcome to ATM ---

1. Check Balance
2. Deposit
3. Withdraw
4. View Statement
5. Change PIN
6. Logout

Select an option:

Testing

The project was tested using different scenarios, including:

- Invalid account number
- Incorrect PIN
- Successful login
- Balance checking
- Successful deposit
- Successful withdrawal
- Insufficient balance
- Withdrawal limit validation
- Viewing account statement
- Changing PIN
- Logout

Limitations

- The project uses arrays with fixed sizes.
- Account information and transactions are stored in memory.
- Data is not permanently saved after the application closes.
- This project is an educational ATM simulation, not a real banking system.

Future Improvements

- Add permanent file storage or a database.
- Add multiple user accounts.
- Improve input validation.
- Add a graphical user interface.
- Add more banking features.

Conclusion

The ATM Simulation System demonstrates the practical implementation of Object-Oriented Programming concepts in C#. It provides basic ATM operations and helps students understand how classes, objects, interfaces, inheritance, polymorphism, and arrays work together in a real-world-style application.

---

Academic Project

Institute of Computing
Muhammad Nawaz Shareef University of Agriculture, Multan
