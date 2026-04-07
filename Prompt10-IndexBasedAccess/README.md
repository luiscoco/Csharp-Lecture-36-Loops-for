# Prompt 10: Index-Based Access

## Project Goal

This project prints both the index and the value of each array element.

## Main Code Snippet

```csharp
string[] names = { "Alice", "Bob", "Charlie" };

for (int index = 0; index < names.Length; index++)
{
    Console.WriteLine($"Index {index}: {names[index]}");
}
```

## Code Explanation

- Arrays store values by position.
- `index` starts at `0`, so the first value is `names[0]`.
- Zero-based indexing means the second item is `names[1]`, not `names[2]`.
- This style is useful when you need both the position and the value.

## Project Files

- `Program.cs`: index and value example with explanation text.
- `Prompt10-IndexBasedAccess.csproj`: `.NET 10` console project.
