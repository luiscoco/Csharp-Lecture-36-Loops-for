# Prompt 19: Multiplication Table

## Project Goal

This project prints the multiplication table of `3` from `1` to `10`.

## Main Code Snippet

```csharp
for (int multiplier = 1; multiplier <= 10; multiplier++)
{
    int result = 3 * multiplier;
    Console.WriteLine($"3 x {multiplier} = {result}");
}
```

## Code Explanation

- The loop controls the repetition from `1` through `10`.
- `multiplier` changes every iteration.
- `3 * multiplier` recalculates the next row of the table each time.
- This shows how loops combine repetition with changing values.

## Project Files

- `Program.cs`: multiplication table example and explanation.
- `Prompt19-MultiplicationTable.csproj`: `.NET 10` console app file.
