Console.WriteLine("Nested loop output:");
Console.WriteLine();

for (int i = 1; i <= 3; i++)
{
    for (int j = 1; j <= 2; j++)
    {
        Console.WriteLine($"i={i}, j={j}");
    }
}

Console.WriteLine();
Console.WriteLine("Explanation:");
Console.WriteLine("- The outer loop controls how many groups are created.");
Console.WriteLine("- For each outer loop iteration, the inner loop runs from start to finish.");
Console.WriteLine("- That is why the inner loop runs multiple times: once for every value of i.");
