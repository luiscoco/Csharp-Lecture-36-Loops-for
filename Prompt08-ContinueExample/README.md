# Prompt 08: Continue Example

## Project Goal

This project prints the numbers `0` to `4` while skipping the value `2`.

## Main Code Snippet

```csharp
for (int number = 0; number < 5; number++)
{
    if (number == 2)
    {
        continue;
    }

    Console.WriteLine(number);
}
```

## Code Explanation

- The loop checks each value from `0` to `4`.
- When `number == 2`, `continue` skips the rest of that iteration.
- The loop does not end; it moves on to the next value.
- This differs from `break`, which would stop the entire loop.

## Project Files

- `Program.cs`: continue example and difference from `break`.
- `Prompt08-ContinueExample.csproj`: `.NET 10` console project file.
