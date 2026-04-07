Console.WriteLine("Loop with break:");
Console.WriteLine();

for (int number = 0; number < 10; number++)
{
    if (number == 5)
    {
        break;
    }

    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- break stops the loop immediately.");
Console.WriteLine("- The loop exits early when number becomes 5.");
Console.WriteLine("- Because the break happens before printing 5, the output is 0, 1, 2, 3, and 4.");
