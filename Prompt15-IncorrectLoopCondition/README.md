# Prompt 15: Incorrect Loop Condition

## Project Goal

This project shows a loop with a wrong condition, explains the unexpected behavior, and then fixes it.

## Buggy Snippet

```csharp
for (int number = 0; number > 5; number++)
{
    Console.WriteLine(number);
}
```

## Fixed Snippet

```csharp
for (int number = 0; number < 5; number++)
{
    Console.WriteLine(number);
}
```

## Code Explanation

- The buggy condition `number > 5` is false at the start because `number` begins at `0`.
- That means the loop body never runs.
- The fixed version uses `number < 5`, which matches the starting value and the upward increment.
- A good way to avoid this mistake is to check that the start, condition, and update all move in the same direction.

## Project Files

- `Program.cs`: wrong-condition demo and corrected loop.
- `Prompt15-IncorrectLoopCondition.csproj`: `.NET 10` project configuration.
