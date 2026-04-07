# Prompt 09: Array Iteration

## Project Goal

This project uses a `for` loop to print every item in a `string[]` array.

## Main Code Snippet

```csharp
string[] names = { "Alice", "Bob", "Charlie" };

for (int index = 0; index < names.Length; index++)
{
    Console.WriteLine(names[index]);
}
```

## Code Explanation

- `names.Length` gives the number of elements in the array.
- `index < names.Length` keeps the loop inside valid indexes.
- `names[index]` reads the current item by position.
- If the condition is too large, the program can try to access a position that does not exist.

## Project Files

- `Program.cs`: array iteration example and explanation.
- `Prompt09-ArrayIteration.csproj`: `.NET 10` project file.
