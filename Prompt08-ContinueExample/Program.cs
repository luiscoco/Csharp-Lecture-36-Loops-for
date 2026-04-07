Console.WriteLine("Loop with continue:");
Console.WriteLine();

for (int number = 0; number < 5; number++)
{
    if (number == 2)
    {
        continue;
    }

    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- continue skips the rest of the current iteration.");
Console.WriteLine("- When number is 2, that value is not printed.");
Console.WriteLine("- Unlike break, continue does not end the whole loop.");
Console.WriteLine("- The loop keeps going with the next value after the skipped iteration.");
