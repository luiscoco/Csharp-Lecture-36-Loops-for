Console.WriteLine("Multiplication table of 3:");
Console.WriteLine();

for (int multiplier = 1; multiplier <= 10; multiplier++)
{
    int result = 3 * multiplier;
    Console.WriteLine($"3 x {multiplier} = {result}");
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- The loop repeats the same pattern from 1 to 10.");
Console.WriteLine("- The multiplier changes each iteration, so the calculation result changes too.");
