using Serilog;
using System;
using System.Collections.Generic;

class Program
{
    // Simulated User Data
    static List<User> users = new List<User>
    {
        new User("user1", "pass123", 1000),
        new User("user2", "mypassword", 500)
    };

    static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Information()
        .WriteTo.Console()
        .WriteTo.File("logs/atm-log.txt", rollingInterval: RollingInterval.Day)
        .CreateLogger();

        Log.Information("ATM Application Started");
        Console.WriteLine("Welcome to the ATM Console Application!");
        User loggedInUser = Login(); // Call the login method

        if (loggedInUser != null)
        {
            MainMenu(loggedInUser);
        }
        Log.Information("ATM Application Ended");
        Console.WriteLine("Thank you for using our ATM!");
    }

    // Login Functionality
    static User Login()
    {
        int attempts = 5;

        while (attempts > 0)
        {
            Console.Write("Enter UserID: ");
            string inputUserID = Console.ReadLine();

            Console.Write("Enter Password: ");
            string inputPassword = Console.ReadLine();

            var user = users.FirstOrDefault(u => u.UserID == inputUserID && u.Password == inputPassword);

            if (user != null)
            {
                Log.Information("User {UserID} logged in successfully", inputUserID);

                Console.WriteLine("Login Success!\n");
                return user;
            }


            attempts--;
            Log.Warning("Failed login attempt for UserID {UserID}. Attempts left: {Attempts}");
            Console.WriteLine($"Invalid credentials. You have {attempts} attempt(s) left.\n");
        }
        Log.Error("User locked out due to too many failed login attempts");
        Console.WriteLine("Too many failed attempts. Exiting...");
        return null;
    }

    // Main Menu Functionality
    static void MainMenu(User user)
    {
        while (true)
        {
            Console.WriteLine("Select an option:");
            Console.WriteLine("1. Withdraw");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Logout");
            Console.WriteLine("5. End Program");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Withdraw(user);
                    break;
                case "2":
                    Deposit(user);
                    break;
                case "3":
                    CheckBalance(user);
                    break;
                case "4":
                    Log.Information("User {UserID} logged out", user.UserID);
                    Console.WriteLine("Logging out...\n");
                    return;
                case "5":
                    Log.Information("Application exited by User {UserID}", user.UserID);
                    Console.WriteLine("Exiting program...\n");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.\n");
                    break;
            }
        }
    }

    // Withdraw Functionality
    static void Withdraw(User user)
    {
        Console.Write("Enter amount to withdraw: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            if (user.Balance >= amount)
            {
                user.Balance -= amount;
                Log.Information("User {UserID} withdrew {Amount}. Balance now {Balance}",
                           user.UserID, amount, user.Balance);

                Console.WriteLine($"Withdrawal successful. Remaining Balance: {user.Balance:C}\n");
            }
            else
            {
                Log.Warning("User {UserID} attempted to withdraw {Amount} with insufficient balance",
                        user.UserID, amount);
                Console.WriteLine("Insufficient balance.\n");
            }
        }
        else
        {
            Log.Warning("Invalid withdrawal amount entered by User {UserID}", user.UserID);
            Console.WriteLine("Invalid amount. Please enter a positive number.\n");
        }
    }

    // Deposit Functionality
    static void Deposit(User user)
    {
        Console.Write("Enter amount to deposit: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            user.Balance += amount;
            Log.Information("User {UserID} deposited {Amount}. Balance now {Balance}",
                       user.UserID, amount, user.Balance);

            Console.WriteLine($"Deposit successful. Updated Balance: {user.Balance:C}\n");
        }
        else
        {
            Log.Warning("Invalid deposit amount entered by User {UserID}", user.UserID);
            Console.WriteLine("Invalid amount. Please enter a positive number.\n");
        }
    }

    // Check Balance Functionality
    static void CheckBalance(User user)
    {
        Console.WriteLine($"Your current balance is: {user.Balance:C}\n");
    }
}
public class User
{
    public string UserID { get; set; }
    public string Password { get; set; }
    public decimal Balance { get; set; }

    public User(string userID, string password, decimal balance)
    {
        UserID = userID;
        Password = password;
        Balance = balance;
    }
}