# Prompt 16: Improve Readability

## Project Goal

This project rewrites a compact loop into a cleaner, more readable version.

## Original Snippet

```csharp
for(int i=0;i<10;i++){Console.WriteLine(i);}
```

## Improved Snippet

```csharp
for (int number = 0; number < 10; number++)
{
    Console.WriteLine(number);
}
```

## Code Explanation

- Spacing makes the loop header easier to scan.
- Line breaks make the structure of the loop obvious.
- Indentation shows which lines are inside the loop body.
- Clear formatting matters because readable code is easier to review, debug, and maintain.

## Project Files

- `Program.cs`: original one-line loop, improved version, and explanation.
- `Prompt16-ImproveReadability.csproj`: `.NET 10` console app file.
