# Prompt 07: Break Example

## Project Goal

This project loops from `0` to `9` but stops early when the value reaches `5`.

## Main Code Snippet

```csharp
for (int number = 0; number < 10; number++)
{
    if (number == 5)
    {
        break;
    }

    Console.WriteLine(number);
}
```

## Code Explanation

- The loop would normally count from `0` to `9`.
- The `if` statement checks for the value `5`.
- `break` exits the loop immediately.
- Because the loop stops before printing `5`, the output is `0` to `4`.

## Project Files

- `Program.cs`: break example and printed explanation.
- `Prompt07-BreakExample.csproj`: `.NET 10` console app file.
