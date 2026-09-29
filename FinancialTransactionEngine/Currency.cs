using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialTransactionEngine
{
    public readonly record struct Currency
    {

        public string Code { get; init; }
        public string Symbol { get; init; }
        public string Country { get; init; }

        public Currency(string code, string symbol, string country)
        {
            Code = code;
            Symbol = symbol;
            Country = country;
        }

        // Custom Deconstruct method
        public void Deconstruct(out string code, out string symbol)
        {
            code = Code;
            symbol = Symbol;
        }

        public void Deconstruct(out string code, out string symbol, out string country)
        {
            code = Code;
            symbol = Symbol;
            country = Country;
        }

    }
}
