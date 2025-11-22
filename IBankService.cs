// IBankService.cs
using System.Collections.Generic;

namespace ProjectOFBank
{
    /// <summary>
    /// განსაზღვრავს კონტრაქტს ბანკის ძირითადი სერვისებისთვის.
    /// </summary>
    public interface IBankService
    {
        User Login(string cardNumber, string pin);
        (bool Success, string Card, string Pin) Register(string uname, string pass);
        void PerformDeposit(User user, decimal amount);
        void PerformWithdraw(User user, decimal amount);

        /// <summary>
        /// სესხის მოთხოვნა და ავტომატური დამტკიცება/უარყოფა.
        /// </summary>
        void RequestLoan(User user, decimal amount);

        List<Transaction> GetTransactionHistory(User user);

        /// <summary>
        /// 2.1.5 - მონაცემების შენახვა
        /// </summary>
        void SaveUsers();

        /// <summary>
        /// 2.1.5 - ლოგ ფაილის წაშლა
        /// </summary>
        void ClearLogFile();
    }
}