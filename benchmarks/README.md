# Benchmarks

The benchmark project measures representative operations from the custom collection and graph implementations. It is intentionally excluded from the automated test run because BenchmarkDotNet launches isolated measurement processes and can take several minutes.

Run every benchmark locally from the repository root:

```powershell
dotnet run --configuration Release --project benchmarks/CSharpDataStructuresAlgorithms.Benchmarks/CSharpDataStructuresAlgorithms.Benchmarks.csproj
```

Run a focused benchmark filter:

```powershell
dotnet run --configuration Release --project benchmarks/CSharpDataStructuresAlgorithms.Benchmarks/CSharpDataStructuresAlgorithms.Benchmarks.csproj -- --filter *Dijkstra*
```

BenchmarkDotNet writes local results to `BenchmarkDotNet.Artifacts/`; that generated directory is ignored by version control.
