using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTransactionEngine
{
   public record class Account
    {
        // Account class implementation goes here
        // Account Number
        public int AccountNumber { get; set; }

        // Account Holder Name
        public  string AccountHolderName { get; set; }

     
        // Account Type (e.g., Savings, Checking)
        public enum AccountType
        {
            Checking = 001,
            Savings = 002,
            Investment = 003,
            Loan = 004
        }
        public AccountType type { get; set; }
        // Account Type (e.g., Savings, Checking)

        // Balance
        public decimal Balance { get; set; }

        // Currency
        public Currency Currency { get; set; }

        // Transaction History
        public List<string> DepositHistory;




        public Account(int accountNumber, string accountHolderName, AccountType accountType, int balance, Currency currency)
        {
            this.accountNumber = accountNumber;
            this.accountHolderName = accountHolderName;
            this.type = accountType;
            this.balance = balance;
            this.currency = currency;
            // Initialize the list so you can start adding history items
            transactionHistory = new List<string>();
        }

        // Method to add to the history
        public void AddTransaction(string description)
        {
            transactionHistory.Add($"{DateTime.Now}: {description}");
        }

        // Property to view the history safely from outside the class
        public IReadOnlyList<string> TransactionHistory => transactionHistory.AsReadOnly();




       
    }   
}
