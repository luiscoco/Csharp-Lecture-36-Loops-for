# Prompt 17: Meaningful Naming

## Project Goal

This project uses a meaningful loop variable name instead of a generic `i`.

## Main Code Snippet

```csharp
for (int minuteRemaining = 5; minuteRemaining >= 1; minuteRemaining--)
{
    Console.WriteLine($"{minuteRemaining} minute(s) remaining");
}
```

## Code Explanation

- `minuteRemaining` tells the reader what the value represents.
- This is better than a short name when the loop variable has real meaning.
- Short names like `i` are still acceptable for simple counters in short loops.
- Naming becomes more important as examples become more realistic.

## Project Files

- `Program.cs`: countdown example with naming explanation.
- `Prompt17-MeaningfulNaming.csproj`: `.NET 10` project file.
