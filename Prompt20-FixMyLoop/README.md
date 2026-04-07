# Prompt 20: Fix My Loop

## Exercise

The goal is to print the numbers `1` to `5`.

The code below has 4 mistakes:

- incorrect condition
- missing increment
- wrong output logic
- off-by-one error

```csharp
for (int number = 0; number >= 5;)
{
    Console.WriteLine(number + 1);
}
```

Try to fix it before looking at the corrected version.

## Corrected Version

```csharp
for (int number = 1; number <= 5; number++)
{
    Console.WriteLine(number);
}
```

## What Was Wrong

- `number = 0` starts one value too early for a `1` to `5` exercise.
- `number >= 5` is the wrong condition for counting upward.
- There is no increment, so the variable would never change.
- `Console.WriteLine(number + 1)` prints the wrong expression instead of the loop variable itself.
