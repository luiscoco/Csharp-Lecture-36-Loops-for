Console.WriteLine("Buggy loop output:");
Console.WriteLine();

for (int number = 0; number <= 5; number++)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("Fixed loop output:");
Console.WriteLine();

for (int number = 0; number < 5; number++)
{
    Console.WriteLine(number);
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- The bug is the condition number <= 5.");
Console.WriteLine("- That allows the loop to include 5, even though only 0 to 4 were expected.");
Console.WriteLine("- An off-by-one error happens when a loop boundary is one step too high or one step too low.");
