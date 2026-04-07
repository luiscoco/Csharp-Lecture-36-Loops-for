# Prompt 23: Teach Me Like a Tutor

## 1. Basic Syntax

Simple idea: a `for` loop repeats code while a condition stays true.

```csharp
for (int number = 0; number < 5; number++)
{
    Console.WriteLine(number);
}
```

Output:

```text
0
1
2
3
4
```

Why it works: the loop starts at `0`, checks `number < 5`, prints the value, then adds `1`.

Small exercise: write a loop that prints `1` to `3`.

## 2. Execution Flow

Simple idea: every `for` loop follows the same order.

```csharp
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine(i);
}
```

Output:

```text
1
2
3
```

Flow:

1. Initialize `i` to `1`.
2. Check `i <= 3`.
3. Run the loop body.
4. Update `i` with `i++`.
5. Repeat until the condition is false.

Small exercise: explain what happens when `i` becomes `4`.

## 3. Custom Increments

Simple idea: the update section can move by more than `1`.

```csharp
for (int evenNumber = 0; evenNumber <= 10; evenNumber += 2)
{
    Console.WriteLine(evenNumber);
}
```

Output:

```text
0
2
4
6
8
10
```

Why it works: `+= 2` jumps to the next even number each time.

Small exercise: change the loop so it prints `5, 10, 15, 20`.

## 4. Break and Continue

Simple idea: `break` ends the loop, while `continue` skips the current iteration.

```csharp
for (int number = 0; number < 5; number++)
{
    if (number == 2)
    {
        continue;
    }

    if (number == 4)
    {
        break;
    }

    Console.WriteLine(number);
}
```

Output:

```text
0
1
3
```

Why it works:

- `2` is skipped because of `continue`.
- The loop stops before printing `4` because of `break`.

Small exercise: what would the output be if the `break` check came before the `continue` check?

## 5. Nested Loops

Simple idea: one loop can run inside another loop.

```csharp
for (int row = 1; row <= 2; row++)
{
    for (int column = 1; column <= 3; column++)
    {
        Console.WriteLine($"row={row}, column={column}");
    }
}
```

Output:

```text
row=1, column=1
row=1, column=2
row=1, column=3
row=2, column=1
row=2, column=2
row=2, column=3
```

Why it works: the inner loop completes all its work for each outer loop value.

Small exercise: change it so it prints a `3 x 2` set of coordinates instead.
