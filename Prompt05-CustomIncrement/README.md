# Prompt 05: Custom Increment

## Project Goal

This project prints even numbers from `0` to `10` using `i += 2`.

## Main Code Snippet

```csharp
for (int number = 0; number <= 10; number += 2)
{
    Console.WriteLine(number);
}
```

## Code Explanation

- The loop starts at `0`, which is even.
- `number += 2` skips directly to the next even number.
- Odd numbers are skipped because the counter never takes values like `1`, `3`, or `5`.
- Changing the increment changes how fast and how far the loop moves each time.

## Project Files

- `Program.cs`: even-number example and explanation output.
- `Prompt05-CustomIncrement.csproj`: `.NET 10` console project.
