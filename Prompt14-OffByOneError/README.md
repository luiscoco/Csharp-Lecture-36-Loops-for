# Prompt 14: Off-by-One Error

## Project Goal

This project shows a loop boundary mistake and then fixes it.

## Buggy Snippet

```csharp
for (int number = 0; number <= 5; number++)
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

- The buggy condition `number <= 5` includes the value `5`.
- That causes the loop to print one value too many.
- The corrected condition `number < 5` stops before `5`.
- This is called an off-by-one error because the boundary is wrong by one step.

## Project Files

- `Program.cs`: buggy example, fixed example, and explanation.
- `Prompt14-OffByOneError.csproj`: `.NET 10` console app file.
