# Prompt 11: Nested Loop Basics

## Project Goal

This project uses nested `for` loops with an outer loop from `1` to `3` and an inner loop from `1` to `2`.

## Main Code Snippet

```csharp
for (int i = 1; i <= 3; i++)
{
    for (int j = 1; j <= 2; j++)
    {
        Console.WriteLine($"i={i}, j={j}");
    }
}
```

## Code Explanation

- The outer loop controls the larger repetition.
- For each value of `i`, the inner loop runs completely.
- That is why `j` runs multiple times for each single value of `i`.
- The output shows every combination of the two counters.

## Project Files

- `Program.cs`: nested loop example and explanation.
- `Prompt11-NestedLoopBasics.csproj`: `.NET 10` project file.
