# Prompt 13: Infinite Loop Problem

## Project Goal

This project analyzes an infinite loop example, explains the bug, and shows the corrected version.

## Problem Snippet

```csharp
for (int i = 0; i < 5;)
{
    Console.WriteLine(i);
}
```

## Fixed Snippet

```csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i);
}
```

## Code Explanation

- In the buggy version, `i` starts at `0` and the condition `i < 5` is true.
- The problem is that `i` never changes because the increment is missing.
- Since `i` stays `0`, the condition never becomes false.
- Adding `i++` fixes the loop by updating the counter each time.

## Project Files

- `Program.cs`: prints the buggy code, the explanation, and the corrected output.
- `Prompt13-InfiniteLoopProblem.csproj`: `.NET 10` project definition.
