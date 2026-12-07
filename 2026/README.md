# Advent of Code 2026

Run these commands from this directory with the .NET 10 SDK.

```sh
dotnet run --project AdventOfCode.2026 -- 1
dotnet test
dotnet test --filter FullyQualifiedName~Day01Tests
```

Omit the day number to run the latest day, or pass `all` to run every implemented day.
Keep two files per day in `inputs/`. Put the puzzle example in `NN.example.txt`
and your actual input in `NN.txt`. The runner reads the actual input.

Each part has two test cases, one per file. Set the expected answer next to its
filename in `InlineData` and remove that row's `Skip` when ready.

To start another day, copy `AdventOfCode.2026/Day01.cs` and
`AdventOfCode.2026.Tests/Day01Tests.cs`, rename the files and day references,
and create both input files.
