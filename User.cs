// User.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectOFBank
{
    /// <summary>
    /// განსაზღვრავს ტრანზაქციის ტიპებს. (მოთხოვნა 2.1.1)
    /// </summary>
    public enum TransactionType { Deposit, Withdraw, Loan, Register }

    /// <summary>
    /// მონაცემთა სტრუქტურა ტრანზაქციის შესანახად.
    /// </summary>
    public class Transaction
    {
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public decimal NewBalance { get; set; }

        public override string ToString()
        {
            return $"[{Date:yyyy-MM-dd HH:mm}] {Type}: {Amount:C}. New Balance: {NewBalance:C}";
        }
    }

    /// <summary>
    /// საბაზისო კლასი მომხმარებლისთვის. (მოთხოვნა 2.1.6 - ინკაფსულაცია)
    /// </summary>
    public class User
    {
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string CardNumber { get; private set; }
        public string PinCode { get; private set; }
        public decimal Balance { get; protected set; }

        // 2.1.3 - კოლექცია (მასივის ექვივალენტი)
        public List<Transaction> Transactions { get; set; }

        public User(string username, string password, string cardNumber, string pinCode, decimal initialBalance = 0.0m)
        {
            Username = username;
            Password = password;
            CardNumber = cardNumber;
            PinCode = pinCode;
            Balance = initialBalance;
            Transactions = new List<Transaction>();
        }

        /// <summary>
        /// 2.1.4 - დეპოზიტის ფუნქცია
        /// </summary>
        public virtual bool Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Transactions.Add(new Transaction { Amount = amount, Date = DateTime.Now, Type = TransactionType.Deposit, NewBalance = Balance });
                return true;
            }
            return false;
        }

        /// <summary>
        /// 2.1.4 - თანხის გატანის ფუნქცია
        /// </summary>
        public virtual bool Withdraw(decimal amount)
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                Transactions.Add(new Transaction { Amount = amount, Date = DateTime.Now, Type = TransactionType.Withdraw, NewBalance = Balance });
                return true;
            }
            return false;
        }

        /// <summary>
        /// 2.1.4 - ბალანსის შემოწმების ფუნქცია
        /// </summary>
        public void CheckBalance()
        {
            Console.WriteLine($"Current Balance: {Balance:C}");
        }
    }
}