# Prompt 25: Recap Project

## Project Goal

This project combines several `for` loop concepts into one console app:

- basic loop
- custom increment
- backward loop
- `break`
- `continue`
- nested loops

## Main Code Snippets

### Basic Loop

```csharp
for (int number = 0; number < 5; number++)
{
    Console.WriteLine(number);
}
```

### Custom Increment

```csharp
for (int number = 0; number <= 10; number += 2)
{
    Console.WriteLine(number);
}
```

### Backward Loop

```csharp
for (int number = 5; number >= 0; number--)
{
    Console.WriteLine(number);
}
```

### Break and Continue

```csharp
for (int number = 0; number < 6; number++)
{
    if (number == 3)
    {
        break;
    }
}

for (int number = 0; number < 5; number++)
{
    if (number == 2)
    {
        continue;
    }
}
```

### Nested Loops

```csharp
for (int row = 1; row <= 2; row++)
{
    for (int column = 1; column <= 3; column++)
    {
        Console.WriteLine($"row={row}, column={column}");
    }
}
```

## Code Explanation

- The project is structured as a recap lesson, with one section per concept.
- Each section uses a small example to show one loop behavior clearly.
- Together, the examples show how loop headers, conditions, updates, and control-flow statements work.
- The comments in `Program.cs` make the file suitable for review or classroom-style study.

## Project Files

- `Program.cs`: all recap examples in one runnable lesson.
- `Prompt25-RecapProject.csproj`: `.NET 10` console project file.
