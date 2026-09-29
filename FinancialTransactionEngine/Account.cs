using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTransactionEngine
{
    // Represents record class as financial account with an account holder's name, balance, and currency.
    public record class Account(string AccountHolderName, decimal Balance, Currency Currency);
    
       
}
