# Prompt 12: Grid Generation

## Project Goal

This project prints a `3 x 3` grid using nested loops.

## Main Code Snippet

```csharp
for (int row = 1; row <= 3; row++)
{
    for (int column = 1; column <= 3; column++)
    {
        Console.Write("* ");
    }

    Console.WriteLine();
}
```

## Code Explanation

- The outer loop represents rows.
- The inner loop represents columns inside each row.
- After printing one row, `Console.WriteLine()` moves to the next line.
- This pattern is useful for tables, boards, maps, and grid-style data.

## Project Files

- `Program.cs`: nested loop grid example and explanation.
- `Prompt12-GridGeneration.csproj`: `.NET 10` console app file.
