# Financial Transaction Engine

A C# / .NET 10 demonstration and benchmarking project modeling a financial domain to compare **`readonly record struct`** value objects against **`record class`** aggregates, including custom deconstruction, value equality, non-destructive mutation (`with`), and stack-vs-heap memory allocation benchmarks using **BenchmarkDotNet**.

## Highlights

- **Value Objects (`readonly record struct`)**: `Currency` models immutable value semantics (`Code`, `Symbol`, `Country`) with zero heap allocation per instance and overloaded `Deconstruct` methods (2-tuple and 3-tuple).
- **Entity / Aggregate Modeling (`record class`)**: `Account` demonstrates reference-type records with non-destructive state transitions using `with` expressions while preserving reference distinctness.
- **Allocation Benchmarking (`BenchmarkDotNet`)**: `AllocationBenchmark` compares 10,000 iterations of `Currency` (`readonly record struct`) vs. `CurrencyClass` (`record class`) with `[MemoryDiagnoser]` to quantify GC and heap allocation overhead.

## Project Structure

```text
FinancialTransactionEngine/
├── FinancialTransactionEngine.slnx
└── FinancialTransactionEngine/
    ├── Currency.cs             # Immutable readonly record struct with custom Deconstruct overloads
    ├── Account.cs              # Account record class aggregate
    ├── AllocationBenchmark.cs  # BenchmarkDotNet stack vs. heap allocation suite
    └── Program.cs              # Equality, deconstruction, with-expression demos & benchmark runner
```

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run Locally

BenchmarkDotNet requires a `Release` build:

```bash
dotnet run -c Release --project FinancialTransactionEngine
```

## License

This project is licensed under the [MIT License](LICENSE).
