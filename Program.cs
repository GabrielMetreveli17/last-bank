#nullable disable 
using System;
using System.Linq;
using System.Text;

namespace ProjectOFBank
{
    class Program
    {
        static IBankService manager = new BankManager();
        static User currentUser = null;

        static void Main(string[] args)
        {
            // ქართული სიმბოლოების მხარდაჭერა
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool isRunning = true;
            while (isRunning) // 2.1.2 - ციკლი
            {
                if (currentUser == null) // 2.1.2 - პირობითი ოპერატორი
                {
                    ShowLoginMenu();
                }
                else
                {
                    ShowUserMenu();
                }

                if (!isRunning) break;
                Console.WriteLine("\n----------------------------------------");
            }
            Console.WriteLine("Application finished.");
        }

        static void ShowLoginMenu()
        {
            Console.WriteLine("\n*** ATM - Card Login ***");
            Console.WriteLine("1. Insert Card (Login)");
            Console.WriteLine("2. Get New Card (Register)");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Login();
                    break;
                case "2":
                    Register();
                    break;
                case "3":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }

        static void ShowUserMenu()
        {
            if (currentUser == null) return;

            Console.WriteLine($"\n*** Welcome, {currentUser.Username} - Card: {currentUser.CardNumber.MaskCardNumber()} ***");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. View Transaction History");
            Console.WriteLine("5. Request Loan (Automatic Check)");
            Console.WriteLine("6. Clear Transaction Log");
            Console.WriteLine("7. Logout (Eject Card)");
            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    currentUser.CheckBalance();
                    break;
                case "2":
                    DepositOperation();
                    break;
                case "3":
                    WithdrawOperation();
                    break;
                case "4":
                    ViewTransactionHistory();
                    break;
                case "5":
                    RequestLoan();
                    break;
                case "6":
                    manager.ClearLogFile();
                    break;
                case "7":
                    currentUser = null;
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }

        static void Login()
        {
            Console.Write("Enter Card Number (e.g., 9999000011112222): ");
            string cardNumber = Console.ReadLine();
            Console.Write("Enter PIN (e.g., 1234): ");
            string pin = Console.ReadLine();

            if (cardNumber != null && pin != null)
            {
                currentUser = manager.Login(cardNumber, pin);
            }
        }

        static void Register()
        {
            Console.Write("Enter desired Username: ");
            string uname = Console.ReadLine();
            Console.Write("Enter desired Password: ");
            string pass = Console.ReadLine();

            if (uname != null && pass != null)
            {
                var result = manager.Register(uname, pass);
                if (result.Success)
                {
                    Console.WriteLine($"\n*** Your new card is ready! ***");
                    Console.WriteLine($"Card Number: {result.Card}");
                    Console.WriteLine($"PIN Code: {result.Pin}");
                    Console.WriteLine("Please remember these details for login.");
                }
            }
        }

        static void ViewTransactionHistory()
        {
            Console.WriteLine("\n--- Transaction History ---");
            var history = manager.GetTransactionHistory(currentUser);

            if (history != null && history.Count > 0)
            {
                foreach (var t in history.OrderByDescending(t => t.Date).Take(10))
                {
                    Console.WriteLine(t.ToString());
                }
            }
            else
            {
                Console.WriteLine("No transactions found.");
            }
        }

        static void DepositOperation()
        {
            Console.Write("Amount to deposit: ");
            try
            {
                if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
                {
                    manager.PerformDeposit(currentUser, amount);
                    Console.WriteLine($"Deposited {amount:C}. New Balance: {currentUser.Balance:C}");
                }
                else
                {
                    throw new ArgumentException("Deposit amount must be a positive number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Deposit Failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        static void WithdrawOperation()
        {
            Console.Write("Amount to withdraw: ");
            try
            {
                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    manager.PerformWithdraw(currentUser, amount);
                    Console.WriteLine($"Withdrew {amount:C}. New Balance: {currentUser.Balance:C}");
                }
                else
                {
                    throw new ArgumentException("Withdrawal amount must be a number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Withdrawal Failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        static void RequestLoan()
        {
            Console.Write("Enter loan amount you want to request: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal loanAmount) && loanAmount > 0)
            {
                manager.RequestLoan(currentUser, loanAmount);
            }
            else
            {
                Console.WriteLine("Invalid amount entered.");
            }
        }
    }
}