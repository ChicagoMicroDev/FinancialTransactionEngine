using FinancialTransactionEngine;
using System;

Account accountTest = new Account(3434343, "John Doe", Account.AccountType.Checking, 1000, new Currency());

accountTest.AddTransaction("Initial deposit of $1000");
Console.WriteLine($"Account Number: {accountTest}");




