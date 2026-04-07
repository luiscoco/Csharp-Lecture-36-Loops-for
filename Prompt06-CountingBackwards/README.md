# Prompt 06: Counting Backwards

## Project Goal

This project counts from `5` down to `0` with a decrementing `for` loop.

## Main Code Snippet

```csharp
for (int number = 5; number >= 0; number--)
{
    Console.WriteLine(number);
}
```

## Code Explanation

- The loop starts at the top value, `5`.
- The condition `number >= 0` keeps the loop going until the counter drops below `0`.
- `number--` subtracts `1` after each iteration.
- This is the reverse of a normal increment loop, which usually counts upward with `++`.

## Project Files

- `Program.cs`: backward counting example and comparison notes.
- `Prompt06-CountingBackwards.csproj`: `.NET 10` project configuration.
