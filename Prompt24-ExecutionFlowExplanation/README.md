# Prompt 24: Execution Flow Explanation

Use this example:

```csharp
for (int i = 0; i < 3; i++)
{
    Console.WriteLine(i);
}
```

## Step-by-Step Execution Model

1. Initialization
   `i` is created and set to `0`.
2. Condition check
   The program checks `i < 3`.
3. Loop body
   If the condition is true, the body runs.
4. Update
   `i++` adds `1`.
5. Repeat
   The condition is checked again.

## Simulation of 3 Iterations

### Iteration 1

```text
Start: i = 0
Check: 0 < 3 -> true
Run body: prints 0
Update: i becomes 1
```

### Iteration 2

```text
Start: i = 1
Check: 1 < 3 -> true
Run body: prints 1
Update: i becomes 2
```

### Iteration 3

```text
Start: i = 2
Check: 2 < 3 -> true
Run body: prints 2
Update: i becomes 3
```

## Final Check

```text
Start: i = 3
Check: 3 < 3 -> false
Stop: loop ends
```

## Plain-Text Diagram

```text
Initialize i = 0
      |
      v
Check i < 3?
  | true
  v
Run body
  |
  v
Update i++
  |
  v
Go back to condition

When condition becomes false:
Stop
```
