using BenchmarkDotNet.Attributes;

namespace FinancialTransactionEngine;

public record class CurrencyClass(string Code, string Symbol, string Country);

[MemoryDiagnoser]
public class AllocationBenchmark
{
    private const int Iterations = 10_000;

    [Benchmark(Baseline = true)]
    public decimal BenchmarkStructStack()
    {
        decimal count = 0;
        for (int i = 0; i < Iterations; i++)
        {
            var c = new Currency("USD", "$", "United States");
            count += c.Code.Length;
        }
        return count;
    }

    [Benchmark]
    public decimal BenchmarkClassHeap()
    {
        decimal count = 0;
        for (int i = 0; i < Iterations; i++)
        {
            var c = new CurrencyClass("USD", "$", "United States");
            count += c.Code.Length;
        }
        return count;
    }
}