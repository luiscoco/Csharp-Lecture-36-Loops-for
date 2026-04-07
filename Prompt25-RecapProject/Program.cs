Console.WriteLine("Recap lesson: for loops");
Console.WriteLine();

Console.WriteLine("1. Basic loop");
// Counts from 0 to 4.
for (int number = 0; number < 5; number++)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("2. Custom increment");
// Moves in steps of 2, so only even numbers are printed.
for (int number = 0; number <= 10; number += 2)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("3. Backward loop");
// Counts down instead of up.
for (int number = 5; number >= 0; number--)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("4. Break example");
// Stops early when the value reaches 3.
for (int number = 0; number < 6; number++)
{
    if (number == 3)
    {
        break;
    }

    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("5. Continue example");
// Skips printing the value 2.
for (int number = 0; number < 5; number++)
{
    if (number == 2)
    {
        continue;
    }

    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("6. Nested loops");
// Combines rows and columns.
for (int row = 1; row <= 2; row++)
{
    for (int column = 1; column <= 3; column++)
    {
        Console.WriteLine($"row={row}, column={column}");
    }
}
