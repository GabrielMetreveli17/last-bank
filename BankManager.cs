#nullable disable 
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ProjectOFBank
{
    /// <summary>
    /// ბიზნეს ლოგიკის მმართველი კლასი. (მოთხოვნა 2.1.7)
    /// </summary>
    public class BankManager : IBankService
    {
        private List<User> AllUsers;

        // 2.1.5 - ფაილების გზები (იქმნება UserData ფოლდერი)
        private const string DataFolder = "UserData";
        private readonly string UserDataPath;
        private readonly string LogPath;

        private Random random = new Random();

        public BankManager()
        {
            Directory.CreateDirectory(DataFolder);
            UserDataPath = Path.Combine(DataFolder, "users.json");
            LogPath = Path.Combine(DataFolder, "transaction_log.txt");

            AllUsers = LoadUsers();

            // ვქმნით ნაგულისხმევ მომხმარებელს, თუ ფაილი არ არსებობს
            if (!File.Exists(UserDataPath) && AllUsers.Count == 0)
            {
                var defaultUser = new User("admin", "admin123", "9999000011112222", "1234", 1000.0m);
                defaultUser.Transactions.Add(new Transaction { Amount = 1000.0m, Date = DateTime.Now, Type = TransactionType.Register, NewBalance = 1000.0m });
                AllUsers.Add(defaultUser);
                SaveUsers();
            }
        }

        private string GenerateCardNumber()
        {
            string number = "";
            for (int i = 0; i < 16; i++) // 2.1.2 - ციკლი
            {
                number += random.Next(0, 10);
            }
            return number;
        }

        private string GeneratePinCode()
        {
            return random.Next(1000, 10000).ToString();
        }

        /// <summary>
        /// 2.1.5 - მონაცემების შენახვა (Persistence)
        /// </summary>
        public void SaveUsers()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(AllUsers, options);
                File.WriteAllText(UserDataPath, jsonString);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}");
            }
        }

        /// <summary>
        /// 2.1.5 - მონაცემების ჩატვირთვა (Persistence)
        /// </summary>
        private List<User> LoadUsers()
        {
            if (!File.Exists(UserDataPath)) // 2.1.2 - პირობითი ოპერატორი
            {
                return new List<User>();
            }

            try
            {
                string jsonString = File.ReadAllText(UserDataPath);
                var loadedUsers = JsonSerializer.Deserialize<List<User>>(jsonString);
                return loadedUsers ?? new List<User>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data. Details: {ex.Message}. Starting fresh.");
                return new List<User>();
            }
        }

        /// <summary>
        /// 2.1.5 - ტრანზაქციების ლოგირება
        /// </summary>
        public void LogTransaction(Transaction transaction, string userCard)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(LogPath, true))
                {
                    writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | CARD:{userCard} | TYPE:{transaction.Type} | AMOUNT:{transaction.Amount:C} | NEW_BALANCE:{transaction.NewBalance:C}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to log file: {ex.Message}");
            }
        }

        public User Login(string cardNumber, string pin)
        {
            User user = AllUsers.FirstOrDefault(u => u.CardNumber == cardNumber && u.PinCode == pin);

            if (user != null)
            {
                Console.WriteLine("Login successful.");
            }
            else
            {
                Console.WriteLine("Invalid Card Number or PIN.");
            }
            return user;
        }

        public (bool Success, string Card, string Pin) Register(string uname, string pass)
        {
            if (AllUsers.Any(u => u.Username.Equals(uname, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"Error: Username '{uname}' is already taken.");
                return (false, null, null);
            }

            string newCard = GenerateCardNumber();
            string newPin = GeneratePinCode();

            var newUser = new User(uname, pass, newCard, newPin, 0.0m);
            newUser.Transactions.Add(new Transaction { Amount = 0.0m, Date = DateTime.Now, Type = TransactionType.Register, NewBalance = 0.0m });
            AllUsers.Add(newUser);
            SaveUsers();
            Console.WriteLine($"User {uname} registered successfully!");
            return (true, newCard, newPin);
        }

        public void PerformDeposit(User user, decimal amount)
        {
            if (user.Deposit(amount))
            {
                LogTransaction(user.Transactions.Last(), user.CardNumber);
                SaveUsers();
            }
        }

        public void PerformWithdraw(User user, decimal amount)
        {
            if (user.Withdraw(amount))
            {
                LogTransaction(user.Transactions.Last(), user.CardNumber);
                SaveUsers();
            }
        }

        /// <summary>
        /// სესხის მოთხოვნა (ავტომატური დამტკიცებით/უარყოფით).
        /// </summary>
        public void RequestLoan(User user, decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Loan amount must be positive.");
                return;
            }

            // ლოგიკა: მაქს. სესხი = მიმდინარე ბალანსი * 5 + 100
            decimal maxLoanLimit = user.Balance * 5 + 100;

            if (amount > maxLoanLimit)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Loan request for {amount:C} REJECTED.");
                Console.WriteLine($"Reason: Requested amount exceeds your maximum allowed loan of {maxLoanLimit:C}.");
                Console.ResetColor();
            }
            else
            {
                // დამტკიცება და თანხის დამატება
                if (user.Deposit(amount))
                {
                    user.Transactions.Last().Type = TransactionType.Loan;
                    LogTransaction(user.Transactions.Last(), user.CardNumber);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Loan for {amount:C} APPROVED and applied.");
                    Console.WriteLine($"New Balance: {user.Balance:C}");
                    Console.ResetColor();
                }
            }
            SaveUsers();
        }

        public List<Transaction> GetTransactionHistory(User user)
        {
            return user.Transactions;
        }

        /// <summary>
        /// 2.1.5 - ლოგ ფაილის წაშლა (File.Delete)
        /// </summary>
        public void ClearLogFile()
        {
            try
            {
                if (File.Exists(LogPath))
                {
                    File.Delete(LogPath);
                    Console.WriteLine("Transaction log file deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Transaction log file not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting file: {ex.Message}");
            }
        }
    }
}