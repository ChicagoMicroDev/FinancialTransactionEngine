using BenchmarkDotNet.Running;
using FinancialTransactionEngine;

// 1. Setup Currencies (readonly record struct)
var usd1 = new Currency("USD", "$", "United States");
var usd2 = new Currency("USD", "$", "United States");
var eur = new Currency("EUR", "€", "Eurozone");

// 2. Test Value Equality
Console.WriteLine("=== Value Equality Tests ===");
Console.WriteLine($"usd1 == usd2: {usd1 == usd2}");
Console.WriteLine($"usd1 == eur:  {usd1 == eur}");

// 3. Test Deconstruct
Console.WriteLine("\n=== Deconstruct Test ===");
var (code, symbol) = usd1;
Console.WriteLine($"Deconstructed: {code} ({symbol})");

// 4. Test Record Class & With Expression
Console.WriteLine("\n=== Record Class & With Expression Tests ===");
var initialAccount = new Account("John Doe", 1000m, usd1);
var updatedAccount = initialAccount with { Balance = 1500m };

Console.WriteLine($"Original Account: {initialAccount}");
Console.WriteLine($"Updated Account:  {updatedAccount}");
Console.WriteLine($"Reference Equality: {ReferenceEquals(initialAccount, updatedAccount)}");

// 5. Run the Benchmark Harness
Console.WriteLine("\n=== Running Benchmarks ===");
BenchmarkRunner.Run<AllocationBenchmark>();